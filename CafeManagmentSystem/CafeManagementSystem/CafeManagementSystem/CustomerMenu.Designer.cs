namespace CafeManagementSystem
{
    partial class CustomerMenu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerMenu));
            this.btnPlaceOrder = new System.Windows.Forms.Button();
            this.btnViewMenu = new System.Windows.Forms.Button();
            this.btnGiveFeedback = new System.Windows.Forms.Button();
            this.labelWelcome = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnPlaceOrder
            // 
            this.btnPlaceOrder.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPlaceOrder.Location = new System.Drawing.Point(105, 143);
            this.btnPlaceOrder.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnPlaceOrder.Name = "btnPlaceOrder";
            this.btnPlaceOrder.Size = new System.Drawing.Size(150, 24);
            this.btnPlaceOrder.TabIndex = 0;
            this.btnPlaceOrder.Text = "Place Order";
            this.btnPlaceOrder.UseVisualStyleBackColor = true;
            this.btnPlaceOrder.Click += new System.EventHandler(this.btnPlaceOrder_Click);
            // 
            // btnViewMenu
            // 
            this.btnViewMenu.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnViewMenu.Location = new System.Drawing.Point(105, 183);
            this.btnViewMenu.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnViewMenu.Name = "btnViewMenu";
            this.btnViewMenu.Size = new System.Drawing.Size(150, 24);
            this.btnViewMenu.TabIndex = 1;
            this.btnViewMenu.Text = "View Menu";
            this.btnViewMenu.UseVisualStyleBackColor = true;
            this.btnViewMenu.Click += new System.EventHandler(this.btnViewMenu_Click);
            // 
            // btnGiveFeedback
            // 
            this.btnGiveFeedback.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGiveFeedback.Location = new System.Drawing.Point(105, 224);
            this.btnGiveFeedback.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnGiveFeedback.Name = "btnGiveFeedback";
            this.btnGiveFeedback.Size = new System.Drawing.Size(150, 24);
            this.btnGiveFeedback.TabIndex = 2;
            this.btnGiveFeedback.Text = "Give Feedback";
            this.btnGiveFeedback.UseVisualStyleBackColor = true;
            this.btnGiveFeedback.Click += new System.EventHandler(this.btnGiveFeedback_Click);
            // 
            // labelWelcome
            // 
            this.labelWelcome.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.labelWelcome.AutoSize = true;
            this.labelWelcome.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWelcome.Location = new System.Drawing.Point(86, 63);
            this.labelWelcome.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelWelcome.Name = "labelWelcome";
            this.labelWelcome.Size = new System.Drawing.Size(206, 26);
            this.labelWelcome.TabIndex = 3;
            this.labelWelcome.Text = "Welcome Customer!";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(349, 45);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(199, 257);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // CustomerMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnPlaceOrder);
            this.Controls.Add(this.btnViewMenu);
            this.Controls.Add(this.btnGiveFeedback);
            this.Controls.Add(this.labelWelcome);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "CustomerMenu";
            this.Text = "CustomerMenu";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button btnPlaceOrder;
        private System.Windows.Forms.Button btnViewMenu;
        private System.Windows.Forms.Button btnGiveFeedback;
        private System.Windows.Forms.Label labelWelcome;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}