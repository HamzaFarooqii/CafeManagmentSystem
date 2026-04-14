using System;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class Type : Form
    {
        public Type()
        {
            InitializeComponent();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            this.Hide();
            // Open the admin login form or perform admin-related functionality
            AdminLoginForm adminLoginForm = new AdminLoginForm();
            adminLoginForm.ShowDialog();
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            this.Hide();
            //Open the customer login form or perform customer-related functionality
            CustomerLoginForm customerLoginForm = new CustomerLoginForm();
            customerLoginForm.ShowDialog();
        }

        

        private void Type_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            EmployeeLoginForm employeeLoginForm = new EmployeeLoginForm();
            employeeLoginForm.ShowDialog();
        }
    }
}
