using System;
using System.Text;
using System.Windows.Forms;

namespace PriceInspectionDraft4
{
    public partial class PopupForm : Form
    {
        public string ResultValue { get; private set; }
        private readonly bool _isPrice;

        public PopupForm(string colName, int colIndex, int rowIndex, string currentValue)
        {
            InitializeComponent();

            lblInfo.Text = "Row " + (rowIndex + 1) +
                           ", Column " + (colIndex + 1) +
                           " (" + colName + ")";

            _isPrice = (colName == "Price Advertised");

            // For price, show digits only for editing:
            // "$1.99" -> "199"
            txtValue.Text = _isPrice ? DigitsOnly(currentValue) : currentValue;

            // Enter = OK, Esc = Cancel
            txtValue.KeyDown += new KeyEventHandler(txtValue_KeyDown);

            // For price, block non-digit input while typing (CF-safe)
            if (_isPrice)
                txtValue.KeyPress += new KeyPressEventHandler(txtValue_KeyPress);

            // Force alphabetic text to uppercase (non-price fields)
            if (!_isPrice)
                txtValue.TextChanged += new EventHandler(txtValue_TextChanged);

            txtValue.Focus();
        }

        private void txtValue_KeyDown(object sender, KeyEventArgs e)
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

        // Price typing: digits only + backspace
        private void txtValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow backspace
            if (e.KeyChar == (char)8) return;

            // Digits only
            if (e.KeyChar < '0' || e.KeyChar > '9')
                e.Handled = true;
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
            txtValue.Text = "";
            txtValue.Focus();
        }

        private void DoOk()
        {
            if (_isPrice)
            {
                string digits = DigitsOnly(txtValue.Text);

                if (digits.Length == 0)
                {
                    // CF-safe overload (1 arg)
                    MessageBox.Show("Enter numbers only (example: 199 for $1.99)");
                    txtValue.Focus();
                    return;
                }

                ResultValue = FormatCentsDigitsToDollars(digits);
            }
            else
            {
                ResultValue = txtValue.Text;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void DoCancel()
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Keeps only 0-9 from a string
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

        // Interprets last 2 digits as cents; formats $d.cc
        private static string FormatCentsDigitsToDollars(string digits)
        {
            // Trim leading zeros but keep at least one digit
            int firstNonZero = 0;
            while (firstNonZero < digits.Length - 1 && digits[firstNonZero] == '0')
                firstNonZero++;
            digits = digits.Substring(firstNonZero);

            if (digits.Length == 1)
                return "$0.0" + digits;     // "5" -> $0.05

            if (digits.Length == 2)
                return "$0." + digits;      // "50" -> $0.50

            string dollars = digits.Substring(0, digits.Length - 2);
            string cents = digits.Substring(digits.Length - 2, 2);

            return "$" + dollars + "." + cents; // "12345" -> $123.45
        }

        private void exitPopupForm_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void txtValue_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;

            int cursorPos = tb.SelectionStart;
            string upper = tb.Text.ToUpper();

            if (tb.Text != upper)
            {
                tb.Text = upper;
                tb.SelectionStart = cursorPos; // restore caret
            }
        }

    }
}
