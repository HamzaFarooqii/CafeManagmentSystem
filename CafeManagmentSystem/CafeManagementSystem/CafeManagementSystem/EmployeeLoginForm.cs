using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CafeManagementSystem
{
    public partial class EmployeeLoginForm : Form
    {
        // Connection string for your SQL Server database
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ProjectDB;Integrated Security=True;Encrypt=False";

        public EmployeeLoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            // SQL query to retrieve user data based on username
            string query = "SELECT name, password FROM Employee WHERE name = @Username";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);

                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();

                        if (reader.Read())
                        {
                            string storedPassword = reader["Password"].ToString();

                            if (password == storedPassword)
                            {
                                MessageBox.Show("Login successful!");
                                // Open the EmployeeForm
                                EmployeeForm employeeForm = new EmployeeForm();
                                employeeForm.Show();
                                this.Hide(); // Hide the login form
                            }
                            else
                            {
                                MessageBox.Show("Invalid username or password. Please try again.");
                            }
                        }
                        else
                        {
                            MessageBox.Show("User not found. Please check the username.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        // Event handler for the link label click event (Sign Up)
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Open the sign-up form when the link label is clicked
            EmployeeSignUpForm signupForm = new EmployeeSignUpForm();
            signupForm.Show();
        }

        

        private void CustomerLoginForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}

