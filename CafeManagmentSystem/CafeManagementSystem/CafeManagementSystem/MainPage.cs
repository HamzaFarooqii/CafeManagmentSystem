using System;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class MainPage : Form
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void btnOrderManagement_Click(object sender, EventArgs e)
        {
            
            OrderManagement orderManagementForm = new OrderManagement();
            orderManagementForm.Show(); // Show the form
        }

        private void btnMenuManagement_Click(object sender, EventArgs e)
        {
            
            MenuManagement menuManagementForm = new MenuManagement();
            menuManagementForm.Show(); // Show the form
        }

        private void btnViewFeedback_Click(object sender, EventArgs e)
        {
            
            ViewFeedbackPage viewFeedbackPageForm = new ViewFeedbackPage();
            viewFeedbackPageForm.Show(); // Show the form
        }

        private void btnEmployeeManagement_Click(object sender, EventArgs e)
        {
            
            CustomerEmployeeManagement customerEmployeeManagementForm = new CustomerEmployeeManagement();
            customerEmployeeManagementForm.Show(); // Show the form
        }

        private void MainPage_Load(object sender, EventArgs e)
        {

        }
    }
}
