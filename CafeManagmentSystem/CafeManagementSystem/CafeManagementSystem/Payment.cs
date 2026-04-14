using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class Payment : Form
    {
        string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ProjectDB;Integrated Security=True;Encrypt=False";

        decimal totalAmount;
        int orderId;
        DateTime currentDate; // Declare currentDate at the class level

        public Payment(decimal amount, int orderId)
        {
            InitializeComponent();
            totalAmount = amount;
            this.orderId = orderId;
        }

        private void Payment_Load(object sender, EventArgs e)
        {
            // Display the total amount
            lblAmount.Text = $"Total Amount: ${totalAmount}";

            // Fetch the current date
            currentDate = DateTime.Today; // Assign currentDate in the Payment_Load method
            txtPaymentDate.Text = currentDate.ToString("yyyy-MM-dd");

            // Display the order ID
            txtOrderId.Text = orderId.ToString();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // Get payment type from the textbox
            string paymentType = txtPaymentType.Text.Trim();

            // Check if the payment type is online
            if (paymentType.Equals("online", StringComparison.OrdinalIgnoreCase))
            {
                // Open a dialog box to input card number
                carddetails cardNumberForm = new carddetails();
                if (cardNumberForm.ShowDialog() == DialogResult.OK)
                {
                    // If the user confirms, insert payment details into the Payment table
                    InsertPayment(totalAmount, orderId, currentDate); // Use the class-level currentDate variable
                    MessageBox.Show("Payment confirmed successfully.", "Payment Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Payment canceled.", "Payment Canceled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                // Insert payment details into the Payment table
                InsertPayment(totalAmount, orderId, currentDate); // Use the class-level currentDate variable
                MessageBox.Show("Payment confirmed successfully.", "Payment Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void InsertPayment(decimal amount, int orderId, DateTime paymentDate)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string insertPaymentQuery = "INSERT INTO Payment (amount, payment_date, order_id) VALUES (@Amount, @PaymentDate, @OrderId)";

                    using (SqlCommand command = new SqlCommand(insertPaymentQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Amount", amount);
                        command.Parameters.AddWithValue("@PaymentDate", paymentDate);
                        command.Parameters.AddWithValue("@OrderId", orderId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while inserting payment details:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
