using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class CustomerLoginForm : Form
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ProjectDB;Integrated Security=True;Encrypt=False";

        public CustomerLoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            int customerId;
            if (!int.TryParse(txtCustomerID.Text, out customerId))
            {
                MessageBox.Show("Please enter a valid customer ID.");
                return;
            }

            string password = txtPassword.Text;

            string query = "SELECT customer_id, password FROM Customer WHERE customer_id = @CustomerId";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CustomerId", customerId);

                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();

                        if (reader.Read())
                        {
                            string storedPassword = reader["password"].ToString();

                            if (password == storedPassword)
                            {
                                MessageBox.Show("Login successful!");
                                int customerID = Convert.ToInt32(reader["customer_id"]);
                                CustomerMenu customermenu = new CustomerMenu(customerID);
                                customermenu.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Invalid password. Please try again.");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Customer ID not found. Please check the ID.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SignupForm signupForm = new SignupForm();
            signupForm.Show();
        }

        private void CustomerLoginForm_Load(object sender, EventArgs e)
        {
            // Implement any actions you want to perform when the form loads here
        }
    }
}
