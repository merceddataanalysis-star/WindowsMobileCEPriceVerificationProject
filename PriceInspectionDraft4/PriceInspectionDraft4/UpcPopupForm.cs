using System;
using System.Text;
using System.Windows.Forms;
using Symbol.Barcode;   // Reference Symbol.Barcode.dll

namespace PriceInspectionDraft4
{
    public partial class UpcPopupForm : Form
    {
        private Reader _reader;
        private ReaderData _readerData;

        public string ResultValue { get; private set; }

        public UpcPopupForm(string currentValue)
        {
            InitializeComponent();

            txtUpc.Text = currentValue;

            // Enter = OK, Esc = Cancel
            txtUpc.KeyDown += new KeyEventHandler(txtUpc_KeyDown);

            // Buttons
            btnOK.Click += new EventHandler(btnOK_Click);
            btnCancel.Click += new EventHandler(btnCancel_Click);
            btnClear.Click += new EventHandler(btnClear_Click);

            // Scanner lifecycle
            this.Load += new EventHandler(UpcPopupForm_Load);
            this.Closed += new EventHandler(UpcPopupForm_Closed);
        }

        private void UpcPopupForm_Load(object sender, EventArgs e)
        {
            StartScanner();
            txtUpc.Focus();
        }

        private void UpcPopupForm_Closed(object sender, EventArgs e)
        {
            StopScanner();
        }

        private void txtUpc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                DoOk();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                DoCancel();
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DoOk();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DoCancel();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUpc.Text = "";
            txtUpc.Focus();
        }

        /// <summary>
        /// OK button / Enter key:
        /// Normalize UPC so the grid does NOT lose leading zeros.
        ///
        /// Output stored to the grid:
        /// - 12 digits => UPC-A, stored as-is
        /// - 8 digits  => UPC-E full (NS + 6 + check), stored as-is
        /// - 7 digits  => treated as (6 + check), stored as 0 + (6+check)
        /// - 6 digits  => treated as UPC-E body; stored as 0 + body + computed check digit
        ///
        /// IMPORTANT: This code does NOT touch COM ports at all.
        /// It will not affect your printer port.
        /// </summary>
        private void DoOk()
        {
            try
            {
                string raw = (txtUpc.Text == null) ? "" : txtUpc.Text.Trim();
                ResultValue = NormalizeUpcForStorage(raw);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                txtUpc.Focus();
            }
        }

        private void DoCancel()
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void StartScanner()
        {
            try
            {
                _reader = new Reader();

                // Old Symbol.Barcode requires ReaderData passed into Read(...)
                _readerData = new ReaderData(ReaderDataTypes.Text, ReaderDataLengths.MaximumLabel);

                _reader.ReadNotify += new EventHandler(Reader_ReadNotify);
                _reader.Actions.Enable();

                // IMPORTANT: queue the first read so the trigger delivers data
                BeginRead();
            }
            catch
            {
                MessageBox.Show("Scanner could not be started.");
            }
        }

        private void StopScanner()
        {
            try
            {
                if (_reader != null)
                {
                    try { _reader.Actions.Disable(); }
                    catch { }
                    try { _reader.ReadNotify -= new EventHandler(Reader_ReadNotify); }
                    catch { }
                    try { _reader.Dispose(); }
                    catch { }
                    _reader = null;
                }

                _readerData = null;
            }
            catch { }
        }

        private void BeginRead()
        {
            if (_reader == null) return;

            try
            {
                // Old API: Read requires ReaderData parameter
                _reader.Actions.Read(_readerData);
            }
            catch
            {
                // ignore
            }
        }

        private void Reader_ReadNotify(object sender, EventArgs e)
        {
            if (_reader == null) return;

            try
            {
                ReaderData data = _reader.GetNextReaderData();

                if (data != null && data.Text != null && data.Text.Length > 0)
                {
                    // Show the raw scan immediately
                    txtUpc.Text = data.Text;
                    txtUpc.Focus();

                    // OPTIONAL: If you want to auto-normalize the textbox after scan
                    // (still no printer/COM interaction), uncomment:
                    /*
                    try
                    {
                        txtUpc.Text = NormalizeUpcForStorage(txtUpc.Text);
                    }
                    catch
                    {
                        // keep raw text if it doesn't look like UPC
                    }
                    */
                }
            }
            catch
            {
                // ignore
            }

            BeginRead();
        }

        // =========================================================
        // UPC normalization helpers (VS2008 / CF-safe)
        // =========================================================

        private static string NormalizeUpcForStorage(string raw)
        {
            string digits = DigitsOnly(raw);

            if (digits.Length == 0)
                throw new ArgumentException("Scan a UPC.");

            // UPC-A
            if (digits.Length == 12)
                return digits;

            // UPC-E already full form: NS + 6 + check
            if (digits.Length == 8)
                return digits;

            // UPC-E: 6 + check (assume number system 0)
            if (digits.Length == 7)
                return "0" + digits;

            // UPC-E body only: assume number system 0 and compute check digit
            if (digits.Length == 6)
            {
                char check = ComputeUpcECheckDigitAssumingNs0(digits);
                return "0" + digits + check; // 8-digit UPC-E
            }

            throw new ArgumentException("UPC must be 12 digits (UPC-A) or 6/7/8 digits (UPC-E).");
        }

        private static string DigitsOnly(string s)
        {
            if (s == null) return "";

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                char ch = s[i];
                if (ch >= '0' && ch <= '9')
                    sb.Append(ch);
            }
            return sb.ToString();
        }

        /// <summary>
        /// Compute UPC-E check digit from 6-digit UPC-E body, assuming number system = 0.
        /// We expand to UPC-A using a dummy check digit, then compute UPC-A check digit.
        /// </summary>
        private static char ComputeUpcECheckDigitAssumingNs0(string upcE6)
        {
            if (upcE6 == null || upcE6.Length != 6)
                throw new ArgumentException("UPC-E body must be 6 digits.");

            // Build UPC-E8 with dummy check '0'
            string upcE8Dummy = "0" + upcE6 + "0";

            // Expand to UPC-A (dummy check at end)
            string upcA12Dummy = ExpandUpcE8ToUpcA12(upcE8Dummy);

            // Compute check digit from first 11 digits
            string first11 = upcA12Dummy.Substring(0, 11);
            int check = ComputeUpcACheckDigit(first11);

            return (char)('0' + check);
        }

        /// <summary>
        /// Expand UPC-E (8 digits: NS + 6 + check) into UPC-A (12 digits).
        /// </summary>
        private static string ExpandUpcE8ToUpcA12(string upcE8)
        {
            if (upcE8 == null || upcE8.Length != 8)
                throw new ArgumentException("UPC-E must be 8 digits to expand.");

            char ns = upcE8[0];
            string d = upcE8.Substring(1, 6);
            char check = upcE8[7];

            char d1 = d[0], d2 = d[1], d3 = d[2], d4 = d[3], d5 = d[4], d6 = d[5];

            string manufacturer;
            string product;

            switch (d6)
            {
                case '0':
                case '1':
                case '2':
                    manufacturer = "" + d1 + d2 + d6 + "00";
                    product = "00" + d3 + d4 + d5;
                    break;

                case '3':
                    manufacturer = "" + d1 + d2 + d3 + "00";
                    product = "000" + d4 + d5;
                    break;

                case '4':
                    manufacturer = "" + d1 + d2 + d3 + d4 + "0";
                    product = "0000" + d5;
                    break;

                default:
                    manufacturer = "" + d1 + d2 + d3 + d4 + d5;
                    product = "0000" + d6;
                    break;
            }

            return "" + ns + manufacturer + product + check;
        }

        /// <summary>
        /// Compute UPC-A check digit from 11 digits.
        /// </summary>
        private static int ComputeUpcACheckDigit(string upcA11)
        {
            if (upcA11 == null || upcA11.Length != 11)
                throw new ArgumentException("Need 11 digits to compute UPC-A check digit.");

            int sumOdd = 0;
            int sumEven = 0;

            for (int i = 0; i < 11; i++)
            {
                int digit = upcA11[i] - '0';
                int pos = i + 1; // 1-based positions from left

                if ((pos % 2) == 1) sumOdd += digit;
                else sumEven += digit;
            }

            int total = (sumOdd * 3) + sumEven;
            int mod = total % 10;
            return (mod == 0) ? 0 : (10 - mod);
        }

        private void exitUpcPopupForm_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
