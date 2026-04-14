using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class FoodMenu : Form
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ProjectDB;Integrated Security=True;Encrypt=False";

        public FoodMenu()
        {
            InitializeComponent();
            DisplayMenuItems();
        }

        private void DisplayMenuItems()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string getMenuItemsQuery = "SELECT p.product_id, p.name AS productName, p.description, p.price, c.category_id AS categoryID, c.name AS categoryName " +
                                               "FROM Product p " +
                                               "INNER JOIN Category c ON p.category_id = c.category_id " +
                                               "GROUP BY p.product_id, p.name, p.description, p.price, c.category_id, c.name";
                    SqlCommand getMenuItemsCommand = new SqlCommand(getMenuItemsQuery, connection);
                    SqlDataReader menuItemsReader = getMenuItemsCommand.ExecuteReader();

                    int topMargin = 10;

                    while (menuItemsReader.Read())
                    {
                        string itemName = menuItemsReader["productName"].ToString();
                        decimal itemPrice = Convert.ToDecimal(menuItemsReader["price"]);
                        string categoryName = menuItemsReader["categoryName"].ToString();

                        // label for the menu item
                        Label itemLabel = new Label();
                        itemLabel.Text = $"{itemName} - ${itemPrice} ({categoryName})";
                        itemLabel.AutoSize = true;
                        itemLabel.Font = new Font("Segoe UI", 12, FontStyle.Regular);
                        itemLabel.Top = topMargin;

                        // add label to panel
                        panelMenuItems.Controls.Add(itemLabel);

                        // top margin for the next label
                        topMargin += itemLabel.Height + 5;
                    }

                    menuItemsReader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void labelMenuHeading_Click(object sender, EventArgs e)
        {
            // Handle the click event for the labelMenuHeading (if needed)
        }
    }
}
