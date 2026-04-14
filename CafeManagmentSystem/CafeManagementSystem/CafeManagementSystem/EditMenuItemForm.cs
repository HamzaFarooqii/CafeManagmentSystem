using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class EditMenuItemForm : Form
    {
        // Update the connection string with your SQL Server instance and database name
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ProjectDB;Integrated Security=True;Encrypt=False";
        private int productId;

        public EditMenuItemForm(int productId)
        {
            InitializeComponent();
            this.productId = productId;
            LoadMenuItemDetails();
        }

        public EditMenuItemForm()
        {
        }

        private void LoadMenuItemDetails()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT p.name, p.description, p.price, c.category_id, c.name AS category_name " +
                                   "FROM Product p " +
                                   "INNER JOIN Category c ON p.category_id = c.category_id " +
                                   "WHERE p.product_id = @ProductId " +
                                   "GROUP BY p.name, p.description, p.price, c.category_id, c.name";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ProductId", productId);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        txtName.Text = reader["name"].ToString();
                        txtDescription.Text = reader["description"].ToString();
                        txtPrice.Text = reader["price"].ToString();
                        int categoryId = Convert.ToInt32(reader["category_id"]);
                        string categoryName = reader["category_name"].ToString();

                        // Now, populate the ComboBox with category options
                        PopulateCategories();

                        // Set the selected value after populating the ComboBox
                        cmbCategory.SelectedValue = categoryId;
                        cmbCategory.SelectedItem = categoryName;
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading menu item details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateCategories()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT category_id, name FROM Category GROUP BY category_id, name";
                    SqlCommand command = new SqlCommand(query, connection);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    // Bind the DataTable to the ComboBox
                    cmbCategory.DataSource = dt;
                    cmbCategory.DisplayMember = "name"; // Display category name
                    cmbCategory.ValueMember = "category_id"; // Use category ID as value
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading categories: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "UPDATE Product SET name = @Name, description = @Description, price = @Price, category_id = @CategoryId " +
                                   "WHERE product_id = @ProductId";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Name", txtName.Text);
                    command.Parameters.AddWithValue("@Description", txtDescription.Text);
                    command.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtPrice.Text));
                    command.Parameters.AddWithValue("@CategoryId", cmbCategory.SelectedValue);
                    command.Parameters.AddWithValue("@ProductId", productId);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Menu item details updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update menu item details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while updating menu item details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
