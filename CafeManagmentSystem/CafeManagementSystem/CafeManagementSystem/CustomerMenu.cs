using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CafeManagementSystem
{
    public partial class CustomerMenu : Form
    {
        private int customerID;

        public CustomerMenu(int customerId)
        {
            InitializeComponent();
            this.customerID = customerId;
        }


        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            int customerID = this.customerID;

            PlaceOrder placeOrderForm = new PlaceOrder(customerID);
            placeOrderForm.Show();
        }

        private void btnViewMenu_Click(object sender, EventArgs e)
        {

            FoodMenu foodmenuform = new FoodMenu();
            foodmenuform.Show();

        }

        private void btnGiveFeedback_Click(object sender, EventArgs e)
        {
            Feedback feedbackform = new Feedback(customerID);
            feedbackform.Show();

        }
    }
}