using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnComputeSalary_Click(object sender, EventArgs e)
        {
            try
            {
                string fname = txtFirstName.Text;
                string lname = txtLastName.Text;
                string dept = txtDept.Text;
                string job = txtJob.Text;

                double rate = Convert.ToDouble(txtHourRate.Text);
                int hours = Convert.ToInt32(txtWorkedhours.Text);

                PartTimeEmployee emp = new PartTimeEmployee(fname, lname, dept, job);
                emp.computeSalary(hours, rate);

                lblnameresult.Text = emp.FirstName;
                lbllastresult.Text = emp.LastName;

                lblsalaryresult.Text = emp.getSalary().ToString("N2");
            }
            catch 
            {
                MessageBox.Show("Please enter valid input for hours and rate per hour.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
