using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Maravillas_BSIT201NISLesson3Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private decimal GetDecimalFromTextBox(TextBox textBox)
        {
            if (decimal.TryParse(textBox.Text, out decimal value))
            {
                return value;
            }

            return 0m;
        }

        private void buttonComputeFees_Click(object sender, EventArgs e)
        {
            // Basic fee components
            decimal tuition = GetDecimalFromTextBox(textBoxTuitionFee);
            decimal misc = GetDecimalFromTextBox(textBoxMiscFees);
            decimal comLab = GetDecimalFromTextBox(textBoxComLabFee);
            decimal sap = GetDecimalFromTextBox(textBoxSapFee);
            decimal cisco = GetDecimalFromTextBox(textBoxCiscoLabFee);
            decimal examBk = GetDecimalFromTextBox(textBoxExamBookletFee);

            // Other school fees total
            decimal otherSchoolFees = comLab + sap + cisco + examBk;
            textBoxOtherSchoolFeesTotal.Text = otherSchoolFees.ToString("N2");

            // Total tuition and fees before charges/discounts
            decimal baseTotal = tuition + misc + otherSchoolFees;

            // Optional installment charge
            decimal installmentCharge = GetDecimalFromTextBox(textBoxInstallmentCharge);
            decimal totalWithCharge = baseTotal + installmentCharge;

            // Simple discount rules based on scholar and mode of payment
            decimal discountRate = 0m;

            if (comboBoxScholar.SelectedItem != null)
            {
                string scholar = comboBoxScholar.SelectedItem.ToString();

                if (scholar.Equals("Academic", StringComparison.OrdinalIgnoreCase))
                {
                    discountRate += 0.10m; // 10% discount
                }
                else if (scholar.Equals("Athletic", StringComparison.OrdinalIgnoreCase))
                {
                    discountRate += 0.15m; // 15% discount
                }
            }

            if (comboBoxModeOfPayment.SelectedItem != null)
            {
                string mode = comboBoxModeOfPayment.SelectedItem.ToString();

                if (mode.Equals("Cash", StringComparison.OrdinalIgnoreCase))
                {
                    discountRate += 0.05m; // extra 5% discount for full cash payment
                }
            }

            decimal discountAmount = totalWithCharge * discountRate;
            decimal grandTotal = totalWithCharge - discountAmount;

            textBoxAmountDue.Text = totalWithCharge.ToString("N2");
            textBoxDiscount.Text = discountAmount.ToString("N2");
            textBoxGrandTotal.Text = grandTotal.ToString("N2");
        }

        private void buttonClearStudentInfo_Click(object sender, EventArgs e)
        {
            textBoxStudentName.Clear();
            textBoxStudentNo.Clear();

            comboBoxProgram.SelectedIndex = -1;
            comboBoxYearLevel.SelectedIndex = -1;
            comboBoxScholar.SelectedIndex = -1;
            comboBoxMode.SelectedIndex = -1;

            dateTimePickerEnrolled.Value = DateTime.Today;
        }

        private void buttonClearSchedule_Click(object sender, EventArgs e)
        {
            // Clear any TextBox controls inside the schedule table (if you add them later)
            foreach (Control control in tableLayoutPanelSchedule.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Clear();
                }
            }

            textBoxTotalCredUnits.Clear();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void labelCiscoLabFee_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxProgram_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
