using System;
using System.Data;
using System.Windows.Forms;

namespace PriceInspectionDraft4
{
    public partial class MainMenu : Form
    {
        private DataTable _inspectionList;          // full list from DB
        private DataTable _filteredInspectionList;  // what the ListBox is currently showing

        public MainMenu()
        {
            InitializeComponent();

            btnLoad.Click += new EventHandler(btnLoad_Click);
            btnNew.Click += new EventHandler(btnNew_Click);
            btnExit.Click += new EventHandler(btnExit_Click);

            // IMPORTANT: You must have a TextBox on the form named txtSearch
            // (place it above the list in the designer)
            txtSearch.TextChanged += new EventHandler(txtSearch_TextChanged);

            LoadInspectionList();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter(txtSearch.Text);
        }

        private void LoadInspectionList()
        {
            try
            {
                lstInspections.Items.Clear();

                using (InspectionDb db = new InspectionDb())
                {
                    _inspectionList = db.GetInspectionList();
                }

                if (_inspectionList == null || _inspectionList.Rows.Count == 0)
                {
                    _filteredInspectionList = null;
                    lstInspections.Items.Add("(No saved inspections)");
                    lstInspections.SelectedIndex = 0;
                    btnLoad.Enabled = false;
                    return;
                }

                btnLoad.Enabled = true;

                // Start unfiltered
                _filteredInspectionList = _inspectionList.Copy();
                PopulateListBox(_filteredInspectionList);

                lstInspections.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load inspections: " + ex.Message);
                btnLoad.Enabled = false;
            }
        }

        private void PopulateListBox(DataTable table)
        {
            lstInspections.Items.Clear();

            if (table == null || table.Rows.Count == 0)
            {
                lstInspections.Items.Add("(No matches)");
                lstInspections.SelectedIndex = 0;
                btnLoad.Enabled = false;
                return;
            }

            for (int i = 0; i < table.Rows.Count; i++)
            {
                DataRow r = table.Rows[i];

                int id = Convert.ToInt32(r["InspectionId"]);
                string name = Convert.ToString(r["LocationName"]);
                DateTime dt = Convert.ToDateTime(r["CreatedAt"]);

                // Short, readable line for WM6 screens
                string line = id + " - " + name + " - " + dt.ToString("yyyy-MM-dd HH:mm");
                lstInspections.Items.Add(line);
            }

            btnLoad.Enabled = true;
        }

        private void ApplyFilter(string text)
        {
            if (_inspectionList == null || _inspectionList.Rows.Count == 0)
                return;

            string q = (text ?? "").Trim();

            if (q.Length == 0)
            {
                _filteredInspectionList = _inspectionList.Copy();
                PopulateListBox(_filteredInspectionList);
                if (_filteredInspectionList.Rows.Count > 0)
                    lstInspections.SelectedIndex = 0;
                return;
            }

            string qLower = q.ToLower();

            // Build a filtered table by manual matching (simple + Compact Framework friendly)
            DataTable matches = _inspectionList.Clone();

            foreach (DataRow r in _inspectionList.Rows)
            {
                string id = Convert.ToString(r["InspectionId"]);
                string name = Convert.ToString(r["LocationName"]);

                // Keep CreatedAt formatted same as display
                string dt = "";
                try
                {
                    dt = Convert.ToDateTime(r["CreatedAt"]).ToString("yyyy-MM-dd HH:mm");
                }
                catch { }

                if ((id != null && id.ToLower().Contains(qLower)) ||
                    (name != null && name.ToLower().Contains(qLower)) ||
                    (dt != null && dt.ToLower().Contains(qLower)))
                {
                    matches.ImportRow(r);
                }
            }

            _filteredInspectionList = matches;
            PopulateListBox(_filteredInspectionList);
            if (_filteredInspectionList.Rows.Count > 0)
                lstInspections.SelectedIndex = 0;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // Optional: keep the current search text and re-apply after reload
            string currentSearch = txtSearch.Text;

            LoadInspectionList();

            // Re-apply search after reload
            if (!string.IsNullOrEmpty(currentSearch))
                ApplyFilter(currentSearch);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
                using (InspectionDb db = new InspectionDb())
                    db.ClearTempInspection();
            }
            catch { } // ignore

            Form1 f = new Form1();
            f.Show();
            this.Hide();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (_filteredInspectionList == null || _filteredInspectionList.Rows.Count == 0)
                return;

            int idx = lstInspections.SelectedIndex;
            if (idx < 0 || idx >= _filteredInspectionList.Rows.Count)
                return;

            int inspectionId = Convert.ToInt32(_filteredInspectionList.Rows[idx]["InspectionId"]);

            try
            {
                DataTable items;
                using (InspectionDb db = new InspectionDb())
                {
                    items = db.LoadInspectionItems(inspectionId);
                }

                Form1 f = new Form1();

                // IMPORTANT: pass inspectionId so FinishInspection can overwrite later
                f.LoadTable(items, inspectionId);

                f.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load failed: " + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void RemoveInspectionFromTables(int inspectionId)
        {
            if (_inspectionList != null)
            {
                for (int i = _inspectionList.Rows.Count - 1; i >= 0; i--)
                {
                    if (Convert.ToInt32(_inspectionList.Rows[i]["InspectionId"]) == inspectionId)
                        _inspectionList.Rows.RemoveAt(i);
                }
            }

            if (_filteredInspectionList != null)
            {
                for (int i = _filteredInspectionList.Rows.Count - 1; i >= 0; i--)
                {
                    if (Convert.ToInt32(_filteredInspectionList.Rows[i]["InspectionId"]) == inspectionId)
                        _filteredInspectionList.Rows.RemoveAt(i);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Nothing to delete
            if (_filteredInspectionList == null || _filteredInspectionList.Rows.Count == 0)
                return;

            int idx = lstInspections.SelectedIndex;
            if (idx < 0 || idx >= _filteredInspectionList.Rows.Count)
                return;

            int inspectionId = Convert.ToInt32(_filteredInspectionList.Rows[idx]["InspectionId"]);
            string locationName = Convert.ToString(_filteredInspectionList.Rows[idx]["LocationName"]);

            // WM6-safe confirmation popup
            DialogResult dr = MessageBox.Show(
                "Delete this inspection?\r\n\r\nID: " + inspectionId + "\r\nLocation: " + locationName +
                "\r\n\r\nThis cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Exclamation,
                MessageBoxDefaultButton.Button2);

            if (dr != DialogResult.Yes)
                return;

            try
            {
                using (InspectionDb db = new InspectionDb())
                {
                    db.DeleteInspection(inspectionId);
                }

                // Remove from both tables so UI stays consistent without full reload
                RemoveInspectionFromTables(inspectionId);

                // Rebuild list using current search text (keeps filter behavior)
                ApplyFilter(txtSearch.Text);

                MessageBox.Show("Inspection deleted.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed: " + ex.Message);
            }
        }

    }
}
