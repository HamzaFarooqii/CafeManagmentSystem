using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class MenuManagement : Form
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ProjectDB;Integrated Security=True;Encrypt=False";

        public MenuManagement()
        {
            InitializeComponent();
            LoadMenuItems();
        }

        private void LoadMenuItems()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT p.product_id, p.name AS productName, p.description, p.price, c.category_id AS categoryID, c.name AS categoryName " +
                                   "FROM Product p " +
                                   "INNER JOIN Category c ON p.category_id = c.category_id " +
                                   "GROUP BY p.product_id, p.name, p.description, p.price, c.category_id, c.name";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvMenuItems.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading menu items: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnAddItem_Click(object sender, EventArgs e)
        {
            AddMenuItemForm addItemForm = new AddMenuItemForm();
            if (addItemForm.ShowDialog() == DialogResult.OK)
            {
                // Refresh the menu items after adding
                LoadMenuItems();
            }
        }

        private void btnEditItem_Click(object sender, EventArgs e)
        {
            if (dgvMenuItems.SelectedRows.Count > 0)
            {
                int productId = Convert.ToInt32(dgvMenuItems.SelectedRows[0].Cells["product_id"].Value);
                EditMenuItemForm editItemForm = new EditMenuItemForm(productId);
                if (editItemForm.ShowDialog() == DialogResult.OK)
                {
                    // Refresh the menu items after editing
                    LoadMenuItems();
                }
            }
            else
            {
                MessageBox.Show("Please select a menu item to edit.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvMenuItems.SelectedRows.Count > 0)
            {
                int productId = Convert.ToInt32(dgvMenuItems.SelectedRows[0].Cells["product_id"].Value);
                DialogResult result = MessageBox.Show("Are you sure you want to delete this menu item?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    // Delete the menu item
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            connection.Open();

                            // Delete related records from Product_Menu table
                            string deleteProductMenuQuery = "DELETE FROM Product_Menu WHERE product_id = @ProductId";
                            SqlCommand deleteProductMenuCommand = new SqlCommand(deleteProductMenuQuery, connection);
                            deleteProductMenuCommand.Parameters.AddWithValue("@ProductId", productId);
                            deleteProductMenuCommand.ExecuteNonQuery();

                            // Now delete the product from the Product table
                            string deleteProductQuery = "DELETE FROM Product WHERE product_id = @ProductId";
                            SqlCommand command = new SqlCommand(deleteProductQuery, connection);
                            command.Parameters.AddWithValue("@ProductId", productId);

                            int rowsAffected = command.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Menu item removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                // Refresh the menu items after deleting
                                LoadMenuItems();
                            }
                            else
                            {
                                MessageBox.Show("Failed to remove menu item.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while removing menu item: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
            }
            else
            {
                MessageBox.Show("Please select a menu item to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MenuManagement_Load(object sender, EventArgs e)
        {
            
        }

        private void dgvMenuItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Handle cell content click event if needed
        }
    }
}
