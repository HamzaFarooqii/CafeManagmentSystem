using System;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class EmployeeForm : Form
    {
        public EmployeeForm()
        {
            InitializeComponent();
        }

        private void btnEditMenu_Click(object sender, EventArgs e)
        {
            // Open the Edit Menu form
            MenuManagement menuManagement = new MenuManagement();
            menuManagement.ShowDialog();
        }

        private void btnManageOrders_Click(object sender, EventArgs e)
        {
            OrderManagement orderManagement = new OrderManagement();
            orderManagement.ShowDialog();
        }

        private void btnManageInventory_Click(object sender, EventArgs e)
        {
            // Open the Manage Inventory form
            InventoryManagementForm inventoryManagementForm = new InventoryManagementForm();
            inventoryManagementForm.ShowDialog();
        }

      
    }
}
