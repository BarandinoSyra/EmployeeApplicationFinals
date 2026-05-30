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
    public partial class frmComputeSalary : Form
    {
        public frmComputeSalary()
        {
            InitializeComponent();
        }

        private void btnComputeSalary_Click(object sender, EventArgs e)
        {
            try
            {
                string fname = txtFirstName.Text;
                string lname = txtLastName.Text;
                string deot = txtDepartment.Text;
                string job = txtJobTitle.Text;

                double rate = Convert.ToDouble(txtRateHour.Text);
                int hours = Convert.ToInt32(txtTotalHours.Text);

                PartTimeEmployee emp = new PartTimeEmployee(fname, lname, deot, job);
                emp.computeSalary(hours, rate);

                lblNameResult.Text = emp.FirstName;
                lblLastnameResult.Text = emp.LastName;

                lblSalaryResult.Text = emp.getSalary().ToString("N2");
            }

            catch
            {
                MessageBox.Show("Please enter valid input for hours and rate per hour.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblLastnameResult_Click(object sender, EventArgs e)
        {

        }
    }
}
