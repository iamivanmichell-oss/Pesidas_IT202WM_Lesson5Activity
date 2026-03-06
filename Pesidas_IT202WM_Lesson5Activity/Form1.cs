using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Pesidas_IT202WM_Lesson5Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGrossIncome_Click(object sender, EventArgs e)
        {
            double bi_rate, bi_numofhour, bi_income, hi_rate, hi_numofhour, hi_income, oi_rate, oi_numofhour, oi_income,
                   sss_loan, pagibig_loan, savings_deposit, savings_loan, salary_loan, other_loan;

            if (double.TryParse(txtBIRate.Text, out bi_rate) &&
               double.TryParse(txtBINoofHours.Text, out bi_numofhour) &&
               double.TryParse(txtHIRate.Text, out hi_rate) &&
               double.TryParse(txtHINoofHours.Text, out hi_numofhour) &&
               double.TryParse(txtOIRate.Text, out oi_rate) &&
               double.TryParse(txtOINoofHours.Text, out oi_numofhour) &&
			   double.TryParse(txtSSSLoan.Text, out sss_loan) &&
			   double.TryParse(txtPGLoan.Text, out pagibig_loan) &&
			   double.TryParse(txtFacultyDeposit.Text, out savings_deposit) &&
			   double.TryParse(txtFacultyLoan.Text, out savings_loan) &&
			   double.TryParse(txtSalaryLoan.Text, out salary_loan) &&
			   double.TryParse(txtOtherLoan.Text, out other_loan) 
			   )
            {
                bi_income = bi_rate * bi_numofhour;
                hi_income = hi_rate * hi_numofhour;
                oi_income = oi_rate * oi_numofhour;


                
                double gross_income = bi_income + hi_income + oi_income;
                if (gross_income >= 0 &&
                    bi_income >= 0 &&
                    hi_income >= 0 &&
                    oi_income >= 0)
                {
                    string firstname, middlename, surname, fullname,department;
                    firstname = txtFirstname.Text;
                    middlename = txtMiddlename.Text;
                    surname = txtSurname.Text;
                    fullname = firstname+" "+middlename+" "+surname;
                    txtEmployeeName.Text = fullname;
                    department = txtDesignation.Text;
                    txtDepartment.Text = department;
                    txtBIIncome.Text = bi_income.ToString();
                    txtHIIncome.Text = hi_income.ToString();
                    txtOIIncome.Text = oi_income.ToString();
                    txtGross.Text = gross_income.ToString();

                    double sss_cont, philhealth_cont, pagibig_cont, incometax_cont;
                    if (gross_income < 5000)
                    {
                        sss_cont = 0;
                    }
                    else if (gross_income <= 5500)
                    {
                        sss_cont = 250.00;
                    }
                    else if (gross_income <= 6000)
                    {
                        sss_cont = 275.00;
                    }
                    else if (gross_income <= 6500)
                    {
                        sss_cont = 300.00;
                    }
                    else if (gross_income <= 7000)
                    {
                        sss_cont = 325.00;
                    }
                    else if (gross_income <= 7500)
                    {
                        sss_cont = 350.00;
                    }
                    else if (gross_income <= 8000)
                    {
                        sss_cont = 375.00;
                    }
                    else if (gross_income <= 8500)
                    {
                        sss_cont = 400.00;
                    }
                    else if (gross_income <= 9000)
                    {
                        sss_cont = 425.00;
                    }
                    else if (gross_income <= 9500)
                    {
                        sss_cont = 450.00;
                    }
                    else if (gross_income <= 10000)
                    {
                        sss_cont = 475.00;
                    }
                    else if (gross_income <= 10500)
                    {
                        sss_cont = 500.00;
                    }
                    else if (gross_income <= 11000)
                    {
                        sss_cont = 525.00;
                    }
                    else if (gross_income <= 11500)
                    {
                        sss_cont = 550.00;
                    }
                    else if (gross_income <= 12000)
                    {
                        sss_cont = 575.00;
                    }
                    else if (gross_income <= 12500)
                    {
                        sss_cont = 600.00;
                    }
                    else if (gross_income <= 13000)
                    {
                        sss_cont = 625.00;
                    }
                    else if (gross_income <= 13500)
                    {
                        sss_cont = 650.00;
                    }
                    else if (gross_income <= 14000)
                    {
                        sss_cont = 675.00;
                    }
                    else if (gross_income <= 14500)
                    {
                        sss_cont = 700.00;
                    }
                    else if (gross_income <= 15000)
                    {
                        sss_cont = 725.00;
                    }
                    else if (gross_income <= 15500)
                    {
                        sss_cont = 750.00;
                    }
                    else if (gross_income <= 16000)
                    {
                        sss_cont = 775.00;
                    }
                    else if (gross_income <= 16500)
                    {
                        sss_cont = 800.00;
                    }
                    else if (gross_income <= 17000)
                    {
                        sss_cont = 825.00;
                    }
                    else if (gross_income <= 17500)
                    {
                        sss_cont = 850.00;
                    }
                    else if (gross_income <= 18000)
                    {
                        sss_cont = 875.00;
                    }
                    else if (gross_income <= 18500)
                    {
                        sss_cont = 900.00;
                    }
                    else if (gross_income <= 19000)
                    {
                        sss_cont = 925.00;
                    }
                    else if (gross_income <= 19500)
                    {
                        sss_cont = 950.00;
                    }
                    else if (gross_income <= 20000)
                    {
                        sss_cont = 975.00;
                    }
                    else
                    {
                        sss_cont = 1000.00;
                        txtSSSCont.Text = sss_cont.ToString();
                    }

                    txtSSSCont.Text = sss_cont.ToString();
                    pagibig_cont = 200;
                    philhealth_cont = gross_income * 0.01;
                    txtPGCont.Text = pagibig_cont.ToString();
                    txtPHCont.Text = philhealth_cont.ToString();


                    if (gross_income <= 250000)
                    {
                        incometax_cont = 0;
                    }
                    else if (gross_income > 250000 && gross_income <= 400000)
                    {
                        incometax_cont = (gross_income - 250000) * 0.15;
                    }
                    else if (gross_income > 400000 && gross_income <= 800000)
                    {
                        incometax_cont = ((gross_income - 400000) * 0.2) + 22500;
                    }
                    else if (gross_income > 800000 && gross_income <= 2000000)
                    {
                        incometax_cont = ((gross_income - 800000) * 0.25) + 102500;
                        txtTaxCont.Text = incometax_cont.ToString();
                    }
                    else if (gross_income > 200000 && gross_income <= 8000000)
                    {
                        incometax_cont = ((gross_income - 2000000) * 0.3) + 402500;
                    }
                    else
                    {
                        incometax_cont = ((gross_income - 8000000) * 0.35) + 2202500;
                    }
                    txtTaxCont.Text = incometax_cont.ToString();
                    double total_deduction = sss_cont + pagibig_cont + philhealth_cont + incometax_cont + sss_loan + pagibig_loan + savings_deposit + savings_loan + salary_loan + other_loan;
                    txtDeduction.Text = total_deduction.ToString();
                }
                else
                {
                    MessageBox.Show("Following inputs should not be a negative value.");
                }
			}
            else
            {
                MessageBox.Show("Please input a valid value.");
            }

        }

        private void btnNetIncome_Click(object sender, EventArgs e)
        {
            try
            {
                double deduction = Convert.ToDouble(txtDeduction.Text);
                double gross = Convert.ToDouble(txtGross.Text);
                double net_income = gross - deduction;
                txtNet.Text = net_income.ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Please compute your gross income.");
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {   
            txtEmployeeName.Clear();
            txtDepartment.Clear();
			txtFirstname.Clear();
			txtMiddlename.Clear();
            txtSurname.Clear();
            txtCivilStatus.Clear();
            txtQDS.Clear();
            txtPaydate.Clear();
            txtEmployeeStatus.Clear();
            txtDesignation.Clear();
            txtBIRate.Clear();
            txtBINoofHours.Clear();
            txtBIIncome.Clear();
            txtHIRate.Clear();
            txtHINoofHours.Clear();
            txtHIIncome.Clear();
            txtOIRate.Clear();
            txtOINoofHours.Clear();
            txtOIIncome.Clear();
            txtGross.Clear();
            txtNet.Clear();
            txtSSSCont.Clear();
            txtPHCont.Clear();
            txtPGCont.Clear();
            txtTaxCont.Clear();
            txtSSSLoan.Clear();
            txtPGLoan.Clear();
            txtFacultyDeposit.Clear();
            txtFacultyLoan.Clear();
            txtSalaryLoan.Clear();
            txtOtherLoan.Clear();
            txtDeduction.Clear();
            txtFirstname.Focus();

		}

        private void btnUpdate_Click(object sender, EventArgs e)
        {
			txtBIRate.Clear();
			txtBINoofHours.Clear();
			txtBIIncome.Clear();
			txtHIRate.Clear();
			txtHINoofHours.Clear();
			txtHIIncome.Clear();
			txtOIRate.Clear();
			txtOINoofHours.Clear();
			txtOIIncome.Clear();
			txtGross.Clear();
			txtNet.Clear();
			txtSSSCont.Clear();
			txtPHCont.Clear();
			txtPGCont.Clear();
			txtTaxCont.Clear();
			txtSSSLoan.Clear();
			txtPGLoan.Clear();
			txtFacultyDeposit.Clear();
			txtFacultyLoan.Clear();
			txtSalaryLoan.Clear();
			txtOtherLoan.Clear();
			txtDeduction.Clear();
			txtBIRate.Focus();
		}

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {


				string emp_name = txtEmployeeName.Text;
				string dep = txtDepartment.Text;
				string cutoff = txtPaydate.Text;
				string payperiod = txtPaydate.Text;
				string basic_pay = txtBIIncome.Text;
				string otherpay = txtOIIncome.Text;
				string honorarium = txtHIIncome.Text;
				string tax = txtTaxCont.Text;
				string ssscont = txtSSSCont.Text;
				string philhealthcont = txtPHCont.Text;
				string pagibigcont = txtPGCont.Text;
				string grossincome = txtGross.Text;
				string totaldeduction = txtDeduction.Text;
				string netincome = txtNet.Text;



                Form2 f2 = new Form2(emp_name, dep, cutoff, payperiod, basic_pay, otherpay, honorarium, tax,ssscont, pagibigcont, philhealthcont, grossincome, totaldeduction, netincome);
                f2.Show();
            }
            catch
            {
                MessageBox.Show("Incomplete Data");
            }

		
	}
    }
}
