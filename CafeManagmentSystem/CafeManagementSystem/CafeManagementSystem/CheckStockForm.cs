using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class CheckStockForm : Form
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ProjectDB;Integrated Security=True;Encrypt=False";

        public CheckStockForm()
        {
            InitializeComponent();
        }

        private void CheckStockForm_Load(object sender, EventArgs e)
        {
            LoadStock();
        }

        private void LoadStock()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                    SELECT s.stock_id, p.name AS ProductName, p.description AS Description, p.price AS Price, s.quantity AS Quantity
                    FROM Stock s
                    INNER JOIN (
                        SELECT p.product_id, p.name, p.description, p.price
                        FROM Product p
                    ) p ON s.product_id = p.product_id
                    GROUP BY s.stock_id, p.name, p.description, p.price, s.quantity";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvStock.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading stock: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}

