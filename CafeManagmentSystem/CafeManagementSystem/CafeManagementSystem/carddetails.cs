using System;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class carddetails : Form
    {
        public string CardNumber { get; private set; }

        public carddetails()
        {
            InitializeComponent();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // getcard number from the text box
            CardNumber = txtCardNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(CardNumber))
            {
                MessageBox.Show("Please enter a valid card number.", "Invalid Card Number", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}