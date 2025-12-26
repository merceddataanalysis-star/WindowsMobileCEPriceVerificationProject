using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Win32;


namespace PriceInspectionDraft4
{
    public partial class Form1 : Form
    {
        // =========================
        // Constants / configuration
        // =========================
        private const string PrinterPortName = "COM6";   // DO NOT CHANGE (we auto-try COM6 and COM6:)
        private const int PrinterBaudRate = 38400;

        private DataTable _table;
        private BluetoothPrinterService _printer;
        private bool _isPrinting = false;

        private ProgressBar finishSpinner;
        private Timer finishSpinnerTimer;

        private int _currentInspectionId = -1;   // -1 = new inspection
        public int CurrentInspectionId { get { return _currentInspectionId; } }

        private FinishInspection _finishForm;



        public Form1()
        {
            InitializeComponent();

            this.Load += new EventHandler(Form1_Load);
            this.Closing += new System.ComponentModel.CancelEventHandler(Form1_Closing);

            BuildTableAndBind();

            this.itemGrid.MouseDown += new MouseEventHandler(this.itemGrid_MouseDown);
            this.itemGrid.KeyDown += new KeyEventHandler(this.itemGrid_KeyDown);
            this.btnAddRow.Click += new EventHandler(this.btnAddRow_Click);
            this.KeyPreview = true;

            finishSpinner = new ProgressBar();
            finishSpinner.Visible = false;
            finishSpinner.Minimum = 0;
            finishSpinner.Maximum = 100;
            finishSpinner.Value = 0;
            finishSpinner.Width = 120;
            finishSpinner.Height = 16;
            finishSpinner.Left = btnFinish.Left;
            finishSpinner.Top = btnFinish.Bottom + 4;
            this.Controls.Add(finishSpinner);

            // Timer to animate spinner
            finishSpinnerTimer = new Timer();
            finishSpinnerTimer.Interval = 100; // ms
            finishSpinnerTimer.Tick += new EventHandler(finishSpinnerTimer_Tick);

        }

        // =========================
        // Lifecycle
        // =========================
        private void Form1_Load(object sender, EventArgs e)
        {
            // Create the service, but DO NOT connect here.
            // On WM6, opening a BT COM port can block the UI for a long time.
            _printer = new BluetoothPrinterService(PrinterPortName, PrinterBaudRate);
        }

        private void Form1_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (_printer != null)
            {
                try { _printer.Close(); }
                catch { }
                _printer = null;
            }
        }

        // =========================
        // Table / grid setup
        // =========================
        private void BuildTableAndBind() { 
            _table = new DataTable("Items"); 
            _table.Columns.Add("Index", typeof(int)); 
            _table.Columns.Add("Price Advertised", typeof(string)); 
            _table.Columns.Add("Item Description", typeof(string)); 
            _table.Columns.Add("UPC Code", typeof(string)); 
            
            itemGrid.DataSource = _table; AddRow(); 
        }


        private void btnAddRow_Click(object sender, EventArgs e)
        {
            AddRow();
        }

        private void AddRow()
        {
            if (_table == null)
                return;

            DataRow r = _table.NewRow();
            r["Index"] = _table.Rows.Count + 1;
            r["Price Advertised"] = "";
            r["Item Description"] = "";
            r["UPC Code"] = "";
            _table.Rows.Add(r);

            // Force the grid to scroll to the new row
            int newRowIndex = _table.Rows.Count - 1;

            // Keep column safe (default to first editable column)
            int col = itemGrid.CurrentCell.ColumnNumber;
            if (col < 0 || col >= _table.Columns.Count)
                col = 1; // skip Index column

            itemGrid.CurrentCell = new DataGridCell(newRowIndex, col);
            itemGrid.Focus();
        }


        // =========================
        // Grid navigation / editing
        // =========================
        private void itemGrid_MouseDown(object sender, MouseEventArgs e)
        {
            DataGrid.HitTestInfo hti = itemGrid.HitTest(e.X, e.Y);
            if (hti.Type != DataGrid.HitTestType.Cell) return;

            SetCurrentCellSafe(hti.Row, hti.Column);
            OpenPopupForCurrentCell();
        }

        private void itemGrid_KeyDown(object sender, KeyEventArgs e)
        {
            int r = itemGrid.CurrentCell.RowNumber;
            int c = itemGrid.CurrentCell.ColumnNumber;

            if (e.KeyCode == Keys.Left)
            {
                e.Handled = true;
                SetCurrentCellSafe(r, c - 1);
            }
            else if (e.KeyCode == Keys.Right)
            {
                e.Handled = true;
                SetCurrentCellSafe(r, c + 1);
            }
            else if (e.KeyCode == Keys.Up)
            {
                e.Handled = true;
                SetCurrentCellSafe(r - 1, c);
            }
            else if (e.KeyCode == Keys.Down)
            {
                e.Handled = true;
                if (_table != null && r + 1 >= _table.Rows.Count) AddRow();
                SetCurrentCellSafe(r + 1, c);
            }
            else if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                OpenPopupForCurrentCell();
            }
        }

        private void SetCurrentCellSafe(int row, int col)
        {
            if (_table == null) return;
            if (_table.Rows.Count == 0) AddRow();

            if (row < 0) row = 0;
            if (col < 0) col = 0;
            if (row >= _table.Rows.Count) row = _table.Rows.Count - 1;
            if (col >= _table.Columns.Count) col = _table.Columns.Count - 1;

            itemGrid.CurrentCell = new DataGridCell(row, col);
        }

        private void OpenPopupForCurrentCell()
        {
            if (_table == null) return;
            if (_table.Rows.Count == 0) AddRow();

            int rowIndex = itemGrid.CurrentCell.RowNumber;
            int colIndex = itemGrid.CurrentCell.ColumnNumber;

            if (rowIndex < 0 || colIndex < 0) return;
            if (rowIndex >= _table.Rows.Count || colIndex >= _table.Columns.Count) return;
            if (colIndex == 0) return;

            string colName = _table.Columns[colIndex].ColumnName;
            string curVal = Convert.ToString(_table.Rows[rowIndex][colIndex]);

            if (colName == "UPC Code")
            {
                using (UpcPopupForm dlg = new UpcPopupForm(curVal))
                {
                    if (dlg.ShowDialog() == DialogResult.OK)
                        _table.Rows[rowIndex][colIndex] = dlg.ResultValue;
                }
            }
            else
            {
                using (PopupForm dlg = new PopupForm(colName, colIndex, rowIndex, curVal))
                {
                    if (dlg.ShowDialog() == DialogResult.OK)
                        _table.Rows[rowIndex][colIndex] = dlg.ResultValue;
                }
            }

            itemGrid.Focus();
        }

        // =========================
        // Printing (delegated)
        // =========================
        private void btnPrint_Click(object sender, EventArgs e)
        {
            // Hard guard: ignore if already printing
            if (_isPrinting) return;

            _isPrinting = true;

            // Lock the UI so user can't trigger another print
            btnPrint.Enabled = false;
            btnAddRow.Enabled = false;
            itemGrid.Enabled = false;
            btnRemoveRow.Enabled = false;
            btnFinish.Enabled = false;
            Cursor.Current = Cursors.WaitCursor;

            try
            {
                // Always create service if needed
                if (_printer == null)
                    _printer = new BluetoothPrinterService(PrinterPortName, PrinterBaudRate);

                // Always try to open on each Print click.
                // This may block/freeze UI while WM6 tries to connect to the BT COM port.
                _printer.Open();

                // Now print
                _printer.PrintItems(_table);
                MessageBox.Show("Print succeeded.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Printer error: " + ex.Message + "\r\n\r\n" +
                    "Make sure the Bluetooth printer is ON and paired, then try again.",
                    "Printer Error");
            }
            finally
            {
                // Always restore UI state
                Cursor.Current = Cursors.Default;

                itemGrid.Enabled = true;
                btnAddRow.Enabled = true;
                btnPrint.Enabled = true;
                btnRemoveRow.Enabled = true;
                btnFinish.Enabled = true;

                _isPrinting = false;
            }
        }


        private void btnFinish_Click(object sender, EventArgs e)
        {
            if (_table == null) return;

            // Show spinner + lock UI
            finishSpinner.Value = 0;
            finishSpinner.Visible = true;
            finishSpinnerTimer.Enabled = true;

            btnFinish.Enabled = false;
            btnAddRow.Enabled = false;
            itemGrid.Enabled = false;
            Cursor.Current = Cursors.WaitCursor;

            try
            {
                DataTable reviewTable = _table.Copy();

                using (InspectionDb db = new InspectionDb())
                {
                    db.SaveTempInspection(reviewTable);
                }

                _table.Rows.Clear();
                AddRow();

                _finishForm = new FinishInspection(reviewTable, this, _currentInspectionId);
                this.Hide();
                _finishForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Finish failed: " + ex.Message);
            }
            finally
            {
                // Stop spinner
                finishSpinnerTimer.Enabled = false;
                finishSpinner.Visible = false;
                Cursor.Current = Cursors.Default;

                itemGrid.Enabled = true;
                btnAddRow.Enabled = true;
                btnFinish.Enabled = true;
            }
        }


        private void exitForm1_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void btnRemoveRow_Click(object sender, EventArgs e)
        {
            if (_table == null || _table.Rows.Count == 0)
                return;

            int rowIndex = itemGrid.CurrentCell.RowNumber;

            // Safety check
            if (rowIndex < 0 || rowIndex >= _table.Rows.Count)
                return;

            DialogResult dr = MessageBox.Show(
                "Delete the selected row?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (dr != DialogResult.Yes)
                return; // user canceled

            // Remove the row
            _table.Rows.RemoveAt(rowIndex);

            // Ensure at least one row exists
            if (_table.Rows.Count == 0)
            {
                AddRow();
            }
            else
            {
                // Re-number Index column
                for (int i = 0; i < _table.Rows.Count; i++)
                {
                    _table.Rows[i]["Index"] = i + 1;
                }

                // Move selection to a valid row
                if (rowIndex >= _table.Rows.Count)
                    rowIndex = _table.Rows.Count - 1;

                itemGrid.CurrentCell = new DataGridCell(rowIndex, itemGrid.CurrentCell.ColumnNumber);
            }

            itemGrid.Focus();
        }


        public void LoadTable(DataTable t, int inspectionId)
        {
            _currentInspectionId = inspectionId;
            _table = t;
            itemGrid.DataSource = _table;
        }

        // keep your old signature too (for temp/back)
        public void LoadTable(DataTable t)
        {
            _currentInspectionId = -1;
            _table = t;
            itemGrid.DataSource = _table;
        }


        private void finishSpinnerTimer_Tick(object sender, EventArgs e)
        {
            if (!finishSpinner.Visible)
                return;

            finishSpinner.Value += 10;
            if (finishSpinner.Value >= finishSpinner.Maximum)
                finishSpinner.Value = 0;
        }
        

        private bool IsComPortPresent(string portName)
        {
            // Accept "COM6" or "COM6:"
            string p = portName.ToUpper();
            if (p.EndsWith(":")) p = p.Substring(0, p.Length - 1);

            // WM6 registry stores serial ports under:
            // HKLM\Drivers\Active  and HKLM\Drivers\BuiltIn
            // We'll look for any entry whose "Name" value matches "COM6"
            try
            {
                if (Registry.LocalMachine != null)
                {
                    if (RegistryKeyContainsComPort(@"Drivers\Active", p)) return true;
                    if (RegistryKeyContainsComPort(@"Drivers\BuiltIn", p)) return true;
                }
            }
            catch
            {
                // If registry access fails, assume not present (safe behavior)
            }

            return false;
        }

        private bool RegistryKeyContainsComPort(string keyPath, string comName)
        {
            using (RegistryKey root = Registry.LocalMachine.OpenSubKey(keyPath, false))
            {
                if (root == null) return false;

                foreach (string sub in root.GetSubKeyNames())
                {
                    using (RegistryKey sk = root.OpenSubKey(sub, false))
                    {
                        if (sk == null) continue;

                        object val = sk.GetValue("Name");
                        if (val != null)
                        {
                            string name = Convert.ToString(val).ToUpper();
                            if (name == comName) return true;
                        }
                    }
                }
            }
            return false;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainMenu menu = new MainMenu();
            menu.Show();

            this.Close();
        }

    }
}
