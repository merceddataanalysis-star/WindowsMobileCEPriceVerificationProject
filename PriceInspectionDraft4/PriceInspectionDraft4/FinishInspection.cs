using System;
using System.Data;
using System.Windows.Forms;

namespace PriceInspectionDraft4
{
    public partial class FinishInspection : Form
    {
        private readonly Form1 _form1;
        private readonly DataTable _reviewTable;
        private int _inspectionId = -1;

        public FinishInspection(DataTable reviewTable, Form1 form1, int inspectionId)
        {
            InitializeComponent();

            _form1 = form1;
            _reviewTable = reviewTable;
            _inspectionId = inspectionId;

            // Bind and make read-only
            reviewGrid.DataSource = _reviewTable;
            foreach (DataColumn col in _reviewTable.Columns)
                col.ReadOnly = true;

            backBtn.Click += new EventHandler(backBtn_Click);
            saveBtn.Click += new EventHandler(saveBtn_Click);
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (InspectionDb db = new InspectionDb())
                {
                    DataTable temp = db.LoadTempInspection();
                    if (_form1 != null)
                        _form1.LoadTable(temp);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Temp load failed: " + ex.Message);
            }

            if (_form1 != null)
                _form1.Show();

            this.Close();
        }


        private void saveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // If this was a loaded inspection, fetch its header and prefill
                string defaultName = "";
                string defaultAddr = "";

                if (_inspectionId > 0)
                {
                    using (InspectionDb db = new InspectionDb())
                    {
                        DataRow hdr = db.LoadInspectionHeader(_inspectionId);
                        if (hdr != null)
                        {
                            defaultName = Convert.ToString(hdr["LocationName"]);
                            defaultAddr = Convert.ToString(hdr["LocationAddress"]);
                        }
                    }
                }

                using (InspectionHeaderForm headerDlg = new InspectionHeaderForm())
                {
                    // OPTIONAL: only if your dialog exposes textboxes publicly
                    // headerDlg.SetDefaults(defaultName, defaultAddr);
                    // If not, just manually set:
                    headerDlg.SetDefaults(defaultName, defaultAddr);

                    if (headerDlg.ShowDialog() != DialogResult.OK)
                        return;

                    using (InspectionDb db = new InspectionDb())
                    {
                        if (_inspectionId > 0)
                        {
                            // OVERWRITE existing inspection
                            db.UpdateInspection(
                                _inspectionId,
                                _reviewTable,
                                headerDlg.LocationName,
                                headerDlg.LocationAddress,
                                headerDlg.CreatedAt);

                            db.ClearTempInspection();
                            MessageBox.Show("Inspection updated.\r\nID: " + _inspectionId);
                        }
                        else
                        {
                            // NEW inspection
                            int newId = db.SaveInspection(
                                _reviewTable,
                                headerDlg.LocationName,
                                headerDlg.LocationAddress,
                                headerDlg.CreatedAt);

                            _inspectionId = newId; // now it becomes an existing one
                            db.ClearTempInspection();
                            MessageBox.Show("Inspection saved.\r\nID: " + newId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save failed: " + ex.Message);
            }
        }



        private void exitFinishInspection_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
