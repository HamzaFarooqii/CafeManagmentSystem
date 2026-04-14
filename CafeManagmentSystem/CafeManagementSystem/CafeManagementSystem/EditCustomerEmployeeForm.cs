using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class EditCustomerEmployeeForm : Form
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ProjectDB;Integrated Security=True;Encrypt=False";
        private string selectedUsername;

        public EditCustomerEmployeeForm(string selectedUsername)
        {
            InitializeComponent();
            this.selectedUsername = selectedUsername;
            LoadDataByUsername();
        }

        private void LoadDataByUsername()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "";
                    if (selectedUsername.StartsWith("EMP"))
                    {
                        query = "SELECT * FROM Employee WHERE name = @Username";
                        rbtnEmployee.Checked = true; // Set the radio button to Employee mode
                    }
                    else
                    {
                        query = "SELECT * FROM Customer WHERE name = @Username";
                        rbtnCustomer.Checked = true; // Set the radio button to Customer mode
                    }
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Username", selectedUsername);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        txtName.Text = reader["name"].ToString();
                        txtPassword.Text = reader["password"].ToString();

                        if (rbtnEmployee.Checked)
                        {
                            lblSalary.Visible = true;
                            txtSalary.Visible = true;
                            lblHireDate.Visible = true;
                            dtpHireDate.Visible = true;

                            txtSalary.Text = reader["salary"].ToString();
                            dtpHireDate.Value = Convert.ToDateTime(reader["hire_date"]);

                            // Hide Contact related controls for Employee
                            lblContact.Visible = false;
                            txtContact.Visible = false;
                        }
                        else
                        {
                            lblContact.Visible = true;
                            txtContact.Visible = true;
                            txtContact.Text = reader["contact"].ToString();

                            lblSalary.Visible = false;
                            txtSalary.Visible = false;
                            lblHireDate.Visible = false;
                            dtpHireDate.Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string password = txtPassword.Text;
            // Get other fields like email, phone number, etc.

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query;
                    if (rbtnEmployee.Checked)
                    {
                        query = "UPDATE Employee SET name = @Name, password = @Password, salary = @Salary, hire_date = @HireDate WHERE name = @Username";
                    }
                    else
                    {
                        query = "UPDATE Customer SET name = @Name, contact = @Contact, password = @Password WHERE name = @Username";
                    }

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@Password", password);
                    command.Parameters.AddWithValue("@Username", selectedUsername);

                    // Add parameters for salary and hire date if the user is an employee
                    if (rbtnEmployee.Checked)
                    {
                        command.Parameters.AddWithValue("@Salary", Convert.ToDecimal(txtSalary.Text));
                        command.Parameters.AddWithValue("@HireDate", dtpHireDate.Value);
                    }
                    else
                    {
                        // Add Contact parameter for Customer
                        command.Parameters.AddWithValue("@Contact", txtContact.Text);
                    }

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Customer/Employee updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update Customer/Employee.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while updating Customer/Employee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbtnEmployee_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnEmployee.Checked)
            {
                lblSalary.Visible = true;
                txtSalary.Visible = true;
                lblHireDate.Visible = true;
                dtpHireDate.Visible = true;

                // Hide Contact related controls for Employee
                lblContact.Visible = false;
                txtContact.Visible = false;
            }
            else
            {
                lblSalary.Visible = false;
                txtSalary.Visible = false;
                lblHireDate.Visible = false;
                dtpHireDate.Visible = false;

                // Show Contact related controls for Customer
                lblContact.Visible = true;
                txtContact.Visible = true;
            }
        }

        private void rbtnCustomer_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnCustomer.Checked)
            {
                lblSalary.Visible = false;
                txtSalary.Visible = false;
                lblHireDate.Visible = false;
                dtpHireDate.Visible = false;

                // Show Contact related controls for Customer
                lblContact.Visible = true;
                txtContact.Visible = true;
            }
        }
    }
}

