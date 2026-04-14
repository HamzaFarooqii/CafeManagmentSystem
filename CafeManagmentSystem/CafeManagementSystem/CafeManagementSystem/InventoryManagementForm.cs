using System;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class InventoryManagementForm : Form
    {
        public InventoryManagementForm()
        {
            InitializeComponent();
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            // Add functionality to open the form for adding a new category
            AddCategoryForm addCategoryForm = new AddCategoryForm();
            addCategoryForm.ShowDialog();
        }

        private void btnCheckStock_Click(object sender, EventArgs e)
        {
            // Add functionality to check stock
            CheckStockForm checkStockForm = new CheckStockForm();
            checkStockForm.ShowDialog();
        }

        private void btnSearchProduct_Click(object sender, EventArgs e)
        {
            // Add functionality to search for a product
            SearchProductForm searchProductForm = new SearchProductForm();
            searchProductForm.ShowDialog();
        }

      
    }
}
