using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SARRIA_IT202WM_lesson4ACT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool TryGetDouble(TextBox tb, string fieldName, out double value)
        {
            if (double.TryParse(tb.Text, out value))
            {
                return true;
            }

            // If the user left the field empty, treat it as zero
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                value = 0.0;
                return true;
            }

            MessageBox.Show($"Please enter a valid number for {fieldName} (use digits and optional decimal point).",
                            "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            tb.Focus();
            value = 0;
            return false;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
  
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Validate and parse all numeric inputs individually so we can provide specific feedback
            double basicRate, basicHours;
            if (!TryGetDouble(txtRatePerHour, "Rate Per Hour", out basicRate)) return;
            if (!TryGetDouble(txtNumHours, "Number of Hours", out basicHours)) return;

            double totalBasic = basicRate * basicHours;
            txtBasicIncome.Text = totalBasic.ToString("N2");

            double honRate, honHours;
            if (!TryGetDouble(txtHonRate, "Honorarium Rate", out honRate)) return;
            if (!TryGetDouble(txtHonHours, "Honorarium Hours", out honHours)) return;
            double totalHon = honRate * honHours;
            txtHonTotal.Text = totalHon.ToString("N2");

            double otherRate, otherHours;
            if (!TryGetDouble(txtOtherRate, "Other Rate", out otherRate)) return;
            if (!TryGetDouble(txtOtherHours, "Other Hours", out otherHours)) return;
            double totalOther = otherRate * otherHours;
            txtOtherTotal.Text = totalOther.ToString("N2");

            double grossIncome = totalBasic + totalHon + totalOther;
            txtGrossIncome.Text = grossIncome.ToString("N2");

            double sss, philHealth, pagIbig, tax;
            if (!TryGetDouble(txtSSSDed, "SSS Deduction", out sss)) return;
            if (!TryGetDouble(txtPhilHealthDed, "PhilHealth Deduction", out philHealth)) return;
            if (!TryGetDouble(txtPagIbigDed, "Pag-IBIG Deduction", out pagIbig)) return;
            if (!TryGetDouble(txtTaxDed, "Tax Deduction", out tax)) return;

            double sssLoan, pagIbigLoan, facDep, facLon, salLoan;
            if (!TryGetDouble(txtSSSLon, "SSS Loan", out sssLoan)) return;
            if (!TryGetDouble(txtPagIbigLon, "Pag-IBIG Loan", out pagIbigLoan)) return;
            if (!TryGetDouble(txtFacultyDep, "Faculty Dep", out facDep)) return;
            if (!TryGetDouble(txtFacultyLon, "Faculty Loan", out facLon)) return;
            if (!TryGetDouble(txtSalaryLon, "Salary Loan", out salLoan)) return;

            double totalDeductions = sss + philHealth + pagIbig + tax + sssLoan + pagIbigLoan + facDep + facLon + salLoan;
            txtTotalDeductions.Text = totalDeductions.ToString("N2");

            double netIncome = grossIncome - totalDeductions;
            txtNetIncome.Text = netIncome.ToString("N2");
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox)
                {
                    ((TextBox)c).Clear();
                }
            }
            txtEmpNum.Focus();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog opnfd = new OpenFileDialog();
            opnfd.Filter = "Image Files (.jpg;.jpeg;*.png;)|*.jpg;*.jpeg;*.png;";
            if (opnfd.ShowDialog() == DialogResult.OK)
            {
                picEmployee.Image = new System.Drawing.Bitmap(opnfd.FileName);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox)
                {
                    ((TextBox)c).Clear();
                }
            }
            txtEmpNum.Focus();
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font headerFont = new Font("Arial", 18, FontStyle.Bold);
            Font bodyFont = new Font("Arial", 12, FontStyle.Regular);

            int x = 100;
            int y = 100;

            e.Graphics.DrawString("OFFICIAL PAYSLIP", headerFont, Brushes.Black, x, y);
            y += 50;

            e.Graphics.DrawString("Employee: " + txtFirstName.Text + " " + txtSurname.Text, bodyFont, Brushes.Black, x, y);
            y += 30;
            e.Graphics.DrawString("Date: " + dtpPayDate.Text, bodyFont, Brushes.Black, x, y);
            y += 50;

            e.Graphics.DrawString("------------------------------------------", bodyFont, Brushes.Black, x, y);
            y += 20;
            e.Graphics.DrawString("GROSS INCOME: " + txtGrossIncome.Text, bodyFont, Brushes.Black, x, y);
            y += 30;
            e.Graphics.DrawString("TOTAL DEDUCTIONS: " + txtTotalDeductions.Text, bodyFont, Brushes.Black, x, y);
            y += 30;
            e.Graphics.DrawString("------------------------------------------", bodyFont, Brushes.Black, x, y);
            y += 30;
            e.Graphics.DrawString("NET INCOME: Php " + txtNetIncome.Text, headerFont, Brushes.DarkGreen, x, y);
        }

        private void txtRatePerHour_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
