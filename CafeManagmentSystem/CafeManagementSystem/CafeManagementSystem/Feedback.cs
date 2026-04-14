using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class Feedback : Form
    {
        private int customer_id;
        private int order_id;

        public Feedback(int customer_id)
        {
            InitializeComponent();
            this.customer_id = customer_id;
            GetLatestOrderID();
        }

        private void GetLatestOrderID()
        {
            string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ProjectDB;Integrated Security=True;Encrypt=False";
            string query = "SELECT TOP 1 order_id FROM Orders WHERE customer_id = @customer_id ORDER BY order_date DESC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@customer_id", customer_id);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        order_id = Convert.ToInt32(reader["order_id"]);
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while retrieving the order ID: " + ex.Message);
                }
            }
        }

        private void buttonSubmit_Click(object sender, EventArgs e)
        {
            //get feedback data 
            DateTime date = dateTimePickerDate.Value.Date;
            string comments = richTextBoxFeedback.Text;
            int rating = int.Parse(comboBoxRating.SelectedItem.ToString());

            // Store feedback in database
            string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ProjectDB;Integrated Security=True;Encrypt=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "INSERT INTO Feedback (date, comments, rating, customer_id, order_id) " +
                                   "VALUES (@date, @comments, @rating, @customer_id, @order_id)";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@date", date);
                    command.Parameters.AddWithValue("@comments", comments);
                    command.Parameters.AddWithValue("@rating", rating);
                    command.Parameters.AddWithValue("@customer_id", customer_id);
                    command.Parameters.AddWithValue("@order_id", order_id);

                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Thank you for your feedback!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to submit feedback. Please try again.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
        }
    }
}
