namespace CafeManagementSystem
{
    partial class AddOrderForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddOrderForm));
            this.dateTimePickerDeliveryTime = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerOrderDate = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerOrderTime = new System.Windows.Forms.DateTimePicker();
            this.textBoxCustomerName = new System.Windows.Forms.TextBox();
            this.btnSaveOrder = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.labelDeliveryTime = new System.Windows.Forms.Label();
            this.labelOrderDate = new System.Windows.Forms.Label();
            this.labelOrderTime = new System.Windows.Forms.Label();
            this.labelCustomerName = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dateTimePickerDeliveryTime
            // 
            this.dateTimePickerDeliveryTime.Location = new System.Drawing.Point(12, 25);
            this.dateTimePickerDeliveryTime.Name = "dateTimePickerDeliveryTime";
            this.dateTimePickerDeliveryTime.Size = new System.Drawing.Size(200, 20);
            this.dateTimePickerDeliveryTime.TabIndex = 0;
            // 
            // dateTimePickerOrderDate
            // 
            this.dateTimePickerOrderDate.Location = new System.Drawing.Point(12, 64);
            this.dateTimePickerOrderDate.Name = "dateTimePickerOrderDate";
            this.dateTimePickerOrderDate.Size = new System.Drawing.Size(200, 20);
            this.dateTimePickerOrderDate.TabIndex = 1;
            // 
            // dateTimePickerOrderTime
            // 
            this.dateTimePickerOrderTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimePickerOrderTime.Location = new System.Drawing.Point(12, 103);
            this.dateTimePickerOrderTime.Name = "dateTimePickerOrderTime";
            this.dateTimePickerOrderTime.Size = new System.Drawing.Size(200, 20);
            this.dateTimePickerOrderTime.TabIndex = 2;
            // 
            // textBoxCustomerName
            // 
            this.textBoxCustomerName.Location = new System.Drawing.Point(12, 142);
            this.textBoxCustomerName.Name = "textBoxCustomerName";
            this.textBoxCustomerName.Size = new System.Drawing.Size(200, 20);
            this.textBoxCustomerName.TabIndex = 3;
            // 
            // btnSaveOrder
            // 
            this.btnSaveOrder.Location = new System.Drawing.Point(12, 181);
            this.btnSaveOrder.Name = "btnSaveOrder";
            this.btnSaveOrder.Size = new System.Drawing.Size(75, 23);
            this.btnSaveOrder.TabIndex = 4;
            this.btnSaveOrder.Text = "Save";
            this.btnSaveOrder.UseVisualStyleBackColor = true;
            this.btnSaveOrder.Click += new System.EventHandler(this.btnSaveOrder_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(137, 181);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // labelDeliveryTime
            // 
            this.labelDeliveryTime.AutoSize = true;
            this.labelDeliveryTime.Location = new System.Drawing.Point(12, 9);
            this.labelDeliveryTime.Name = "labelDeliveryTime";
            this.labelDeliveryTime.Size = new System.Drawing.Size(74, 13);
            this.labelDeliveryTime.TabIndex = 6;
            this.labelDeliveryTime.Text = "Delivery Time:";
            // 
            // labelOrderDate
            // 
            this.labelOrderDate.AutoSize = true;
            this.labelOrderDate.Location = new System.Drawing.Point(12, 48);
            this.labelOrderDate.Name = "labelOrderDate";
            this.labelOrderDate.Size = new System.Drawing.Size(62, 13);
            this.labelOrderDate.TabIndex = 7;
            this.labelOrderDate.Text = "Order Date:";
            // 
            // labelOrderTime
            // 
            this.labelOrderTime.AutoSize = true;
            this.labelOrderTime.Location = new System.Drawing.Point(12, 87);
            this.labelOrderTime.Name = "labelOrderTime";
            this.labelOrderTime.Size = new System.Drawing.Size(62, 13);
            this.labelOrderTime.TabIndex = 8;
            this.labelOrderTime.Text = "Order Time:";
            // 
            // labelCustomerName
            // 
            this.labelCustomerName.AutoSize = true;
            this.labelCustomerName.Location = new System.Drawing.Point(12, 126);
            this.labelCustomerName.Name = "labelCustomerName";
            this.labelCustomerName.Size = new System.Drawing.Size(85, 13);
            this.labelCustomerName.TabIndex = 9;
            this.labelCustomerName.Text = "Customer Name:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(290, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(186, 177);
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // AddOrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PeachPuff;
            this.ClientSize = new System.Drawing.Size(514, 215);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.labelCustomerName);
            this.Controls.Add(this.labelOrderTime);
            this.Controls.Add(this.labelOrderDate);
            this.Controls.Add(this.labelDeliveryTime);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSaveOrder);
            this.Controls.Add(this.textBoxCustomerName);
            this.Controls.Add(this.dateTimePickerOrderTime);
            this.Controls.Add(this.dateTimePickerOrderDate);
            this.Controls.Add(this.dateTimePickerDeliveryTime);
            this.Name = "AddOrderForm";
            this.Text = "Add Order";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dateTimePickerDeliveryTime;
        private System.Windows.Forms.DateTimePicker dateTimePickerOrderDate;
        private System.Windows.Forms.DateTimePicker dateTimePickerOrderTime;
        private System.Windows.Forms.TextBox textBoxCustomerName;
        private System.Windows.Forms.Button btnSaveOrder;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label labelDeliveryTime;
        private System.Windows.Forms.Label labelOrderDate;
        private System.Windows.Forms.Label labelOrderTime;
        private System.Windows.Forms.Label labelCustomerName;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
