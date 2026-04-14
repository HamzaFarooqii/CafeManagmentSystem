using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class AddCustomerEmployeeForm : Form
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ProjectDB;Integrated Security=True;Encrypt=False";

        public AddCustomerEmployeeForm()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string password = txtPassword.Text;
            string contact = txtContact.Text;
            decimal salary = 0;
            DateTime hireDate = DateTime.Now;

            // Check if the Employee radio button is checked to get additional fields
            if (rbtnEmployee.Checked)
            {
                // Only parse salary if the field is not empty
                if (!string.IsNullOrEmpty(txtSalary.Text))
                {
                    salary = Convert.ToDecimal(txtSalary.Text);
                }

                // Hire date can be directly taken from the DateTimePicker control
                hireDate = dtpHireDate.Value;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query;

                    if (rbtnEmployee.Checked)
                    {
                        // Insert into Employee table
                        query = "INSERT INTO Employee (name, password, salary, hire_date) VALUES (@Name, @Password, @Salary, @HireDate)";
                    }
                    else
                    {
                        // Insert into Customer table
                        query = "INSERT INTO Customer (name, password, contact) VALUES (@Name, @Password, @Contact)";
                    }

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@Password", password);

                    // Add parameters based on the user type
                    if (rbtnEmployee.Checked)
                    {
                        command.Parameters.AddWithValue("@Salary", salary);
                        command.Parameters.AddWithValue("@HireDate", hireDate);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@Contact", contact);
                    }

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Customer/Employee added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to add Customer/Employee.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while adding Customer/Employee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbtnCustomer_CheckedChanged(object sender, EventArgs e)
        {
            // Toggle visibility of additional fields based on radio button selection
            txtContact.Visible = rbtnCustomer.Checked;
            lblContact.Visible = rbtnCustomer.Checked;

            txtSalary.Visible = rbtnEmployee.Checked;
            lblSalary.Visible = rbtnEmployee.Checked;
            dtpHireDate.Visible = rbtnEmployee.Checked;
            lblHireDate.Visible = rbtnEmployee.Checked;
        }

        private void rbtnEmployee_CheckedChanged(object sender, EventArgs e)
        {
            // Toggle visibility of additional fields based on radio button selection
            txtContact.Visible = rbtnCustomer.Checked;
            lblContact.Visible = rbtnCustomer.Checked;

            txtSalary.Visible = rbtnEmployee.Checked;
            lblSalary.Visible = rbtnEmployee.Checked;
            dtpHireDate.Visible = rbtnEmployee.Checked;
            lblHireDate.Visible = rbtnEmployee.Checked;
        }
    }
}

