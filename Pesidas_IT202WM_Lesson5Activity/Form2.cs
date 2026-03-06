using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pesidas_IT202WM_Lesson5Activity
{
    public partial class Form2 : Form
    {
		public Form2(string emp_name, string dep, string cutoff, string payperiod,
			  string basic_pay, string otherpay, string honorarium,
			  string tax, string ssscont, string philhealthcont,
			  string pagibigcont, string grossincome,
			  string totaldeduction, string netincome)
		{
			InitializeComponent();

			// example of assigning values
			lblEmployeeName.Text = emp_name;

			Random rnd = new Random();
			int emp_num = rnd.Next(1000000,9999999);
			string employee_number = emp_num.ToString();
			lblEmployeeCode.Text = employee_number;

			lblDepartment.Text = dep;
			lblCutoff.Text = cutoff;
			lblPayperiod.Text = payperiod;
			lblBasicPay.Text = basic_pay;
			lblOT.Text = otherpay;
			lblOvertime.Text = otherpay;
			lblHonorarium.Text = honorarium;
			lblTax.Text = tax;
			lblSSSCont.Text = ssscont;
			lblPagibigCont.Text = pagibigcont;
			lblPhilhealth.Text = philhealthcont;

			double oldnetincome = Convert.ToDouble(netincome);
			double olddeduction = Convert.ToDouble(totaldeduction);
			double newdeduction = olddeduction + 750;
			double newnetincome = oldnetincome - 750;

			lblGrossIncome.Text = grossincome;
			lblTotalEarning.Text = grossincome;
			lblDeduction.Text = newdeduction.ToString();
			lblTotalDeduction.Text = newdeduction.ToString();
			lblNetIncome.Text = newnetincome.ToString();
			


		}

		private void Form2_Load(object sender, EventArgs e)
        {
            
        }

        private void lblEmployeeCode_Click(object sender, EventArgs e)
        {
            
        }
    }
}
