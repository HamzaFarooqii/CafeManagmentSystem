using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class OrderManagement : Form
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ProjectDB;Integrated Security=True;Encrypt=False";

        public OrderManagement()
        {
            InitializeComponent();
            LoadOrders(); // Load orders on form load
        }

        private void LoadOrders()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT oi.order_id, p.name AS ProductName, oi.quantity, 
                                    o.delivery_time, o.order_time, o.customer_id
                             FROM Order_Items oi
                             INNER JOIN Orders o ON oi.order_id = o.order_id
                             INNER JOIN Product p ON oi.product_id = p.product_id";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvOrders.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading orders: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddDiscount_Click(object sender, EventArgs e)
        {
            // Check if a row is selected
            if (dgvOrders.SelectedRows.Count > 0)
            {
                // Get the selected order details
                int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["order_id"].Value);

                // Pass the order ID to the Add Discounts form
                AddDiscountsForm addDiscountsForm = new AddDiscountsForm(orderId);
                if (addDiscountsForm.ShowDialog() == DialogResult.OK)
                {
                    LoadOrders(); // Refresh orders after updating
                }
            }
            else
            {
                MessageBox.Show("Please select an order to add discounts.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteOrder_Click(object sender, EventArgs e)
        {
            // Check if a row is selected
            if (dgvOrders.SelectedRows.Count > 0)
            {
                // Get the selected order ID
                int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["order_id"].Value);

                // Confirm deletion
                DialogResult result = MessageBox.Show("Are you sure you want to delete this order?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            // Start a transaction
                            connection.Open();
                            SqlTransaction transaction = connection.BeginTransaction();

                            try
                            {
                                // Check if the order has associated feedback records
                                string checkFeedbackQuery = "SELECT COUNT(*) FROM Feedback WHERE order_id = @OrderId";
                                SqlCommand checkFeedbackCommand = new SqlCommand(checkFeedbackQuery, connection, transaction);
                                checkFeedbackCommand.Parameters.AddWithValue("@OrderId", orderId);
                                int feedbackCount = Convert.ToInt32(checkFeedbackCommand.ExecuteScalar());

                                if (feedbackCount > 0)
                                {
                                    MessageBox.Show("Cannot delete order because it has associated feedback records.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }

                                // Delete related order items
                                string deleteOrderItemsQuery = "DELETE FROM Order_Items WHERE order_id = @OrderId";
                                SqlCommand deleteOrderItemsCommand = new SqlCommand(deleteOrderItemsQuery, connection, transaction);
                                deleteOrderItemsCommand.Parameters.AddWithValue("@OrderId", orderId);
                                int orderItemsDeleted = deleteOrderItemsCommand.ExecuteNonQuery();

                                // Delete related payment records
                                string deletePaymentQuery = "DELETE FROM Payment WHERE order_id = @OrderId";
                                SqlCommand deletePaymentCommand = new SqlCommand(deletePaymentQuery, connection, transaction);
                                deletePaymentCommand.Parameters.AddWithValue("@OrderId", orderId);
                                int paymentsDeleted = deletePaymentCommand.ExecuteNonQuery();

                                // Delete related discount records
                                string deleteDiscountsQuery = "DELETE FROM Discounts WHERE order_id = @OrderId";
                                SqlCommand deleteDiscountsCommand = new SqlCommand(deleteDiscountsQuery, connection, transaction);
                                deleteDiscountsCommand.Parameters.AddWithValue("@OrderId", orderId);
                                int discountsDeleted = deleteDiscountsCommand.ExecuteNonQuery();

                                // Delete the order
                                string deleteOrderQuery = "DELETE FROM Orders WHERE order_id = @OrderId";
                                SqlCommand deleteOrderCommand = new SqlCommand(deleteOrderQuery, connection, transaction);
                                deleteOrderCommand.Parameters.AddWithValue("@OrderId", orderId);
                                int orderDeleted = deleteOrderCommand.ExecuteNonQuery();

                                // Commit the transaction if all deletions were successful
                                if (orderItemsDeleted > 0 && paymentsDeleted > 0 && orderDeleted > 0 && discountsDeleted >= 0)
                                {
                                    transaction.Commit();
                                    MessageBox.Show("Order deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    LoadOrders(); // Refresh orders after deleting
                                }
                                else
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("Failed to delete order.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                MessageBox.Show("An error occurred while deleting order: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while connecting to the database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select an order to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                    SELECT
                        Orders.order_id,
                        Orders.delivery_time,
                        Orders.order_date,
                        Orders.order_time,
                        Customer.name AS customer_name,
                        Product.name AS product_name,
                        Order_Items.quantity,
                        Payment.amount AS total_amount
                    FROM
                        Orders
                        INNER JOIN Customer ON Orders.customer_id = Customer.customer_id
                        INNER JOIN Order_Items ON Orders.order_id = Order_Items.order_id
                        INNER JOIN Product ON Order_Items.product_id = Product.product_id
                        LEFT JOIN Payment ON Orders.order_id = Payment.order_id";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvOrders.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while generating report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnAddDiscounts_Click(object sender, EventArgs e)
        {
            // Check if a row is selected
            if (dgvOrders.SelectedRows.Count > 0)
            {
                // Get the selected order details
                int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["order_id"].Value);

                // Pass the order ID to the Add Discounts form
                AddDiscountsForm addDiscountsForm = new AddDiscountsForm(orderId);
                if (addDiscountsForm.ShowDialog() == DialogResult.OK)
                {
                    LoadOrders(); // Refresh orders after updating
                }
            }
            else
            {
                MessageBox.Show("Please select an order to add discounts.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

