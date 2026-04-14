using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class AddDiscountsForm : Form
    {
        private System.Windows.Forms.DataGridView dgvOrders;
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ProjectDB;Integrated Security=True;Encrypt=False";
        private int orderId;

        public AddDiscountsForm(int orderId)
        {
            InitializeComponent();
            this.orderId = orderId;
            LoadData(); // Load data on form load
        }


        private void LoadData()
        {
            try
            {
                dgvOrders = new DataGridView(); // Initialize the DataGridView if not already initialized

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT o.order_id, oi.product_id, oi.quantity, 
                d.disc_percentage, d.description, p.name AS product_name, p.description AS product_description, p.price AS product_price
                FROM Order_Items oi
                INNER JOIN Orders o ON oi.order_id = o.order_id
                INNER JOIN Product p ON oi.product_id = p.product_id
                LEFT JOIN Discounts d ON oi.product_id = d.product_id
                WHERE oi.order_id = @OrderId";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@OrderId", orderId);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dgvOrders != null)
                    {
                        dgvOrders.DataSource = dt; // Assign the DataSource property
                    }
                    else
                    {
                        MessageBox.Show("DataGridView is null. Please ensure it is properly initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnSaveDiscount_Click(object sender, EventArgs e)
        {
            // Get values from controls
            int orderId = Convert.ToInt32(textBoxOrderID.Text); // Assuming you have a TextBox named textBoxOrderID for entering Order ID
            int discountPercentage = Convert.ToInt32(textBoxDiscountPercentage.Text);
            string description = textBoxDescription.Text;

            // Apply discount to the order in the database
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO Discounts (disc_percentage, description, order_id) " +
                                   "VALUES (@DiscountPercentage, @Description, @OrderId)";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@OrderId", orderId);
                    command.Parameters.AddWithValue("@DiscountPercentage", discountPercentage);
                    command.Parameters.AddWithValue("@Description", description);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Discount applied successfully to the order.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to apply discount to the order.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while applying discount to the order: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Close the form with Cancel result
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}

