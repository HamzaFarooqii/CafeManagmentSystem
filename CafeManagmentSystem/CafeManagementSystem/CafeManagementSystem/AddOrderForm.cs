using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class AddOrderForm : Form
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ProjectDB;Integrated Security=True;Encrypt=False";

        public AddOrderForm()
        {
            InitializeComponent();
            // Set default values
            dateTimePickerDeliveryTime.Value = DateTime.Now;
            dateTimePickerOrderDate.Value = DateTime.Now.Date;
            dateTimePickerOrderTime.Value = DateTime.Now;
            textBoxCustomerName.Text = string.Empty;
        }

        private void btnSaveOrder_Click(object sender, EventArgs e)
        {
            // Get values from controls
            DateTime deliveryTime = dateTimePickerDeliveryTime.Value;
            DateTime orderDate = dateTimePickerOrderDate.Value.Date;
            TimeSpan orderTime = dateTimePickerOrderTime.Value.TimeOfDay;
            string customerName = textBoxCustomerName.Text;

            // Insert order data into the database
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO Orders (delivery_time, order_date, order_time, customer_id) " +
                                   "VALUES (@DeliveryTime, @OrderDate, @OrderTime, @CustomerId)";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@DeliveryTime", deliveryTime);
                    command.Parameters.AddWithValue("@OrderDate", orderDate);
                    command.Parameters.AddWithValue("@OrderTime", orderTime);
                    command.Parameters.AddWithValue("@CustomerId", GetCustomerId(customerName));

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Order saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to save order.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while saving order: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Close the form with Cancel result
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // Helper method to get customer ID from database based on customer name
        private int GetCustomerId(string customerName)
        {
            int customerId = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT customer_id FROM Customer WHERE name = @CustomerName";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@CustomerName", customerName);

                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null)
                    {
                        customerId = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while retrieving customer ID: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return customerId;
        }
    }
}

