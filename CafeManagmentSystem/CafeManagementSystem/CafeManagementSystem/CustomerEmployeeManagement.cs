using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class CustomerEmployeeManagement : Form
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ProjectDB;Integrated Security=True;Encrypt=False";

        public CustomerEmployeeManagement()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT name, contact, password, NULL AS salary, NULL AS hire_date, 'Customer' AS SourceTable FROM Customer " +
                                   "GROUP BY name, contact, password " +
                                   "UNION " +
                                   "SELECT name, NULL AS contact, password, salary, hire_date, 'Employee' AS SourceTable FROM Employee " +
                                   "GROUP BY name, password, salary, hire_date"; // Combine data from Customer and Employee tables

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvCustomersEmployees.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddCustomerEmployee_Click(object sender, EventArgs e)
        {
            // Open a form or dialog to add a new customer/employee
            AddCustomerEmployeeForm addForm = new AddCustomerEmployeeForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                // If the user successfully added a customer/employee, refresh the DataGridView
                LoadData();
            }
        }

        private void btnEditCustomerEmployee_Click(object sender, EventArgs e)
        {
            // Implement logic to edit the selected customer/employee
            // Open a form or dialog for editing
            if (dgvCustomersEmployees.SelectedRows.Count > 0)
            {
                // Pass the selected customer/employee information to the editing form or dialog
                string selectedUsername = dgvCustomersEmployees.SelectedRows[0].Cells["name"].Value.ToString();

                EditCustomerEmployeeForm editForm = new EditCustomerEmployeeForm(selectedUsername);

                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    // If the user successfully edited the customer/employee, refresh the DataGridView
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Please select a Customer/Employee to edit.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveCustomerEmployee_Click(object sender, EventArgs e)
        {
            if (dgvCustomersEmployees.SelectedRows.Count > 0)
            {
                string selectedUsername = dgvCustomersEmployees.SelectedRows[0].Cells["name"].Value.ToString();

                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = "DELETE FROM Employee WHERE name = @Username; " +
                                       "DELETE FROM Customer WHERE name = @Username"; // Delete from both tables
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@Username", selectedUsername);

                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Customer/Employee removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Failed to remove Customer/Employee.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while removing Customer/Employee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a Customer/Employee to remove.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CustomerEmployeeManagement_Load(object sender, EventArgs e)
        {
            // Add any initialization logic here when the form loads
        }
    }
}
