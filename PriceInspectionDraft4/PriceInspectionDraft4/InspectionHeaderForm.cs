using System;
using System.Windows.Forms;

namespace PriceInspectionDraft4
{
    public partial class InspectionHeaderForm : Form
    {
        public string LocationName { get { return txtLocationName.Text.Trim(); } }
        public string LocationAddress { get { return txtLocationAddress.Text.Trim(); } }
        public DateTime CreatedAt { get { return DateTime.Now; } } // date/time captured at save

        public InspectionHeaderForm()
        {
            InitializeComponent();

            // Force uppercase on these text boxes
            ForceUppercase(txtLocationName);
            ForceUppercase(txtLocationAddress);

            btnOk.Click += new EventHandler(btnOk_Click);
            btnCancel.Click += new EventHandler(btnCancel_Click);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (LocationName.Length == 0)
            {
                MessageBox.Show("Please enter the location name.");
                return;
            }
            if (LocationAddress.Length == 0)
            {
                MessageBox.Show("Please enter the location address.");
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ForceUppercase(TextBox tb)
        {
            tb.TextChanged += delegate
            {
                int cursor = tb.SelectionStart;
                string upper = tb.Text.ToUpper();

                if (tb.Text != upper)
                {
                    tb.Text = upper;
                    tb.SelectionStart = cursor;
                }
            };
        }
        public void SetDefaults(string locationName, string locationAddress)
        {
            txtLocationName.Text = locationName ?? "";
            txtLocationAddress.Text = locationAddress ?? "";
        }


    }
}
