using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class ViewFeedbackPage : Form
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ProjectDB;Integrated Security=True;Encrypt=False";

        public ViewFeedbackPage()
        {
            InitializeComponent();
            LoadFeedback(); // Load feedback on form load
        }

        private void LoadFeedback()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                    SELECT
                        f.feedback_id,
                        f.date AS feedback_date,
                        f.comments,
                        f.rating,
                        c.name AS customer_name,
                        o.delivery_time AS order_delivery_time,
                        o.order_date AS order_date,
                        o.order_time AS order_time
                    FROM
                        Feedback f
                        LEFT JOIN Customer c ON f.customer_id = c.customer_id
                        LEFT JOIN Orders o ON f.order_id = o.order_id";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvFeedback.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading feedback: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void ViewFeedbackPage_Load(object sender, EventArgs e)
        {
            // Load feedback when the form is loaded
            LoadFeedback();
        }
    }
}

