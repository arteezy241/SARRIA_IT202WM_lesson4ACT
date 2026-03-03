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

        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
  
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double basicRate = Convert.ToDouble(txtRatePerHour.Text);
                double basicHours = Convert.ToDouble(txtNumHours.Text);
                double totalBasic = basicRate * basicHours;
                txtBasicIncome.Text = totalBasic.ToString("N2");

                double honRate = Convert.ToDouble(txtHonRate.Text);
                double honHours = Convert.ToDouble(txtHonHours.Text);
                double totalHon = honRate * honHours;
                txtHonTotal.Text = totalHon.ToString("N2");

                double otherRate = Convert.ToDouble(txtOtherRate.Text);
                double otherHours = Convert.ToDouble(txtOtherHours.Text);
                double totalOther = otherRate * otherHours;
                txtOtherTotal.Text = totalOther.ToString("N2");

                double grossIncome = totalBasic + totalHon + totalOther;
                txtGrossIncome.Text = grossIncome.ToString("N2");

                double sss = Convert.ToDouble(txtSSSDed.Text);
                double philHealth = Convert.ToDouble(txtPhilHealthDed.Text);
                double pagIbig = Convert.ToDouble(txtPagIbigDed.Text);
                double tax = Convert.ToDouble(txtTaxDed.Text);

                double sssLoan = Convert.ToDouble(txtSSSLon.Text);
                double pagIbigLoan = Convert.ToDouble(txtPagIbigLon.Text);
                double facDep = Convert.ToDouble(txtFacultyDep.Text);
                double facLon = Convert.ToDouble(txtFacultyLon.Text);
                double salLoan = Convert.ToDouble(txtSalaryLon.Text);

                double totalDeductions = sss + philHealth + pagIbig + tax + sssLoan + pagIbigLoan + facDep + facLon + salLoan;
                txtTotalDeductions.Text = totalDeductions.ToString("N2");

                double netIncome = grossIncome - totalDeductions;
                txtNetIncome.Text = netIncome.ToString("N2");
            }
            catch 
            {
                MessageBox.Show("Please enter valid numbers in all fields or put 0",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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

   
        
    }
}
