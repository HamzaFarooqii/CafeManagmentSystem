namespace CafeManagementSystem
{
    partial class AddDiscountsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddDiscountsForm));
            this.labelDiscountPercentage = new System.Windows.Forms.Label();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelOrderID = new System.Windows.Forms.Label();
            this.textBoxDiscountPercentage = new System.Windows.Forms.TextBox();
            this.textBoxDescription = new System.Windows.Forms.TextBox();
            this.textBoxOrderID = new System.Windows.Forms.TextBox();
            this.btnSaveDiscount = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // labelDiscountPercentage
            // 
            this.labelDiscountPercentage.AutoSize = true;
            this.labelDiscountPercentage.Location = new System.Drawing.Point(29, 46);
            this.labelDiscountPercentage.Name = "labelDiscountPercentage";
            this.labelDiscountPercentage.Size = new System.Drawing.Size(110, 13);
            this.labelDiscountPercentage.TabIndex = 1;
            this.labelDiscountPercentage.Text = "Discount Percentage:";
            // 
            // labelDescription
            // 
            this.labelDescription.AutoSize = true;
            this.labelDescription.Location = new System.Drawing.Point(29, 91);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(63, 13);
            this.labelDescription.TabIndex = 2;
            this.labelDescription.Text = "Description:";
            // 
            // labelOrderID
            // 
            this.labelOrderID.AutoSize = true;
            this.labelOrderID.Location = new System.Drawing.Point(29, 136);
            this.labelOrderID.Name = "labelOrderID";
            this.labelOrderID.Size = new System.Drawing.Size(50, 13);
            this.labelOrderID.TabIndex = 3;
            this.labelOrderID.Text = "Order ID:";
            // 
            // textBoxDiscountPercentage
            // 
            this.textBoxDiscountPercentage.Location = new System.Drawing.Point(152, 40);
            this.textBoxDiscountPercentage.Name = "textBoxDiscountPercentage";
            this.textBoxDiscountPercentage.Size = new System.Drawing.Size(200, 20);
            this.textBoxDiscountPercentage.TabIndex = 4;
            // 
            // textBoxDescription
            // 
            this.textBoxDescription.Location = new System.Drawing.Point(152, 85);
            this.textBoxDescription.Name = "textBoxDescription";
            this.textBoxDescription.Size = new System.Drawing.Size(200, 20);
            this.textBoxDescription.TabIndex = 5;
            // 
            // textBoxOrderID
            // 
            this.textBoxOrderID.Location = new System.Drawing.Point(152, 130);
            this.textBoxOrderID.Name = "textBoxOrderID";
            this.textBoxOrderID.Size = new System.Drawing.Size(200, 20);
            this.textBoxOrderID.TabIndex = 6;
            // 
            // btnSaveDiscount
            // 
            this.btnSaveDiscount.Location = new System.Drawing.Point(152, 184);
            this.btnSaveDiscount.Name = "btnSaveDiscount";
            this.btnSaveDiscount.Size = new System.Drawing.Size(75, 23);
            this.btnSaveDiscount.TabIndex = 7;
            this.btnSaveDiscount.Text = "Save Discount";
            this.btnSaveDiscount.UseVisualStyleBackColor = true;
            this.btnSaveDiscount.Click += new System.EventHandler(this.btnSaveDiscount_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(277, 184);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(435, 27);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(182, 170);
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // AddDiscountsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SandyBrown;
            this.ClientSize = new System.Drawing.Size(661, 244);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSaveDiscount);
            this.Controls.Add(this.textBoxOrderID);
            this.Controls.Add(this.textBoxDescription);
            this.Controls.Add(this.textBoxDiscountPercentage);
            this.Controls.Add(this.labelOrderID);
            this.Controls.Add(this.labelDescription);
            this.Controls.Add(this.labelDiscountPercentage);
            this.Name = "AddDiscountsForm";
            this.Text = "Add Discount";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelDiscountPercentage;
        private System.Windows.Forms.Label labelDescription;
        private System.Windows.Forms.Label labelOrderID;
        private System.Windows.Forms.TextBox textBoxDiscountPercentage;
        private System.Windows.Forms.TextBox textBoxDescription;
        private System.Windows.Forms.TextBox textBoxOrderID;
        private System.Windows.Forms.Button btnSaveDiscount;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
