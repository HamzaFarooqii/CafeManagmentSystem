namespace CafeManagementSystem
{
    partial class FoodMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FoodMenu));
            this.panelMenuItems = new System.Windows.Forms.Panel();
            this.labelMenuHeading = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMenuItems
            // 
            this.panelMenuItems.AutoScroll = true;
            this.panelMenuItems.BackColor = System.Drawing.Color.White;
            this.panelMenuItems.Location = new System.Drawing.Point(9, 49);
            this.panelMenuItems.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelMenuItems.Name = "panelMenuItems";
            this.panelMenuItems.Size = new System.Drawing.Size(347, 307);
            this.panelMenuItems.TabIndex = 0;
            // 
            // labelMenuHeading
            // 
            this.labelMenuHeading.AutoSize = true;
            this.labelMenuHeading.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMenuHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.labelMenuHeading.Location = new System.Drawing.Point(225, 9);
            this.labelMenuHeading.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelMenuHeading.Name = "labelMenuHeading";
            this.labelMenuHeading.Size = new System.Drawing.Size(154, 30);
            this.labelMenuHeading.TabIndex = 1;
            this.labelMenuHeading.Text = "Menu Display";
            this.labelMenuHeading.Click += new System.EventHandler(this.labelMenuHeading_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(395, 65);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(193, 261);
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // FoodMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panelMenuItems);
            this.Controls.Add(this.labelMenuHeading);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FoodMenu";
            this.Text = "FoodMenu";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Panel panelMenuItems;
        private System.Windows.Forms.Label labelMenuHeading;

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
    }
}