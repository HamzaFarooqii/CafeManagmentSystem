namespace CafeManagementSystem
{
    partial class CustomerEmployeeManagement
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
            this.dgvCustomersEmployees = new System.Windows.Forms.DataGridView();
            this.btnAddCustomerEmployee = new System.Windows.Forms.Button();
            this.btnEditCustomerEmployee = new System.Windows.Forms.Button();
            this.btnRemoveCustomerEmployee = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomersEmployees)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvCustomersEmployees
            // 
            this.dgvCustomersEmployees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCustomersEmployees.Location = new System.Drawing.Point(12, 12);
            this.dgvCustomersEmployees.Name = "dgvCustomersEmployees";
            this.dgvCustomersEmployees.Size = new System.Drawing.Size(776, 300);
            this.dgvCustomersEmployees.TabIndex = 0;
            // 
            // btnAddCustomerEmployee
            // 
            this.btnAddCustomerEmployee.Location = new System.Drawing.Point(12, 318);
            this.btnAddCustomerEmployee.Name = "btnAddCustomerEmployee";
            this.btnAddCustomerEmployee.Size = new System.Drawing.Size(75, 23);
            this.btnAddCustomerEmployee.TabIndex = 1;
            this.btnAddCustomerEmployee.Text = "Add";
            this.btnAddCustomerEmployee.UseVisualStyleBackColor = true;
            this.btnAddCustomerEmployee.Click += new System.EventHandler(this.btnAddCustomerEmployee_Click);
            // 
            // btnEditCustomerEmployee
            // 
            this.btnEditCustomerEmployee.Location = new System.Drawing.Point(93, 318);
            this.btnEditCustomerEmployee.Name = "btnEditCustomerEmployee";
            this.btnEditCustomerEmployee.Size = new System.Drawing.Size(75, 23);
            this.btnEditCustomerEmployee.TabIndex = 2;
            this.btnEditCustomerEmployee.Text = "Edit";
            this.btnEditCustomerEmployee.UseVisualStyleBackColor = true;
            this.btnEditCustomerEmployee.Click += new System.EventHandler(this.btnEditCustomerEmployee_Click);
            // 
            // btnRemoveCustomerEmployee
            // 
            this.btnRemoveCustomerEmployee.Location = new System.Drawing.Point(174, 318);
            this.btnRemoveCustomerEmployee.Name = "btnRemoveCustomerEmployee";
            this.btnRemoveCustomerEmployee.Size = new System.Drawing.Size(75, 23);
            this.btnRemoveCustomerEmployee.TabIndex = 3;
            this.btnRemoveCustomerEmployee.Text = "Remove";
            this.btnRemoveCustomerEmployee.UseVisualStyleBackColor = true;
            this.btnRemoveCustomerEmployee.Click += new System.EventHandler(this.btnRemoveCustomerEmployee_Click);
            // 
            // CustomerEmployeeManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 353);
            this.Controls.Add(this.btnRemoveCustomerEmployee);
            this.Controls.Add(this.btnEditCustomerEmployee);
            this.Controls.Add(this.btnAddCustomerEmployee);
            this.Controls.Add(this.dgvCustomersEmployees);
            this.Name = "CustomerEmployeeManagement";
            this.Text = "Customer/Employee Management";
            this.Load += new System.EventHandler(this.CustomerEmployeeManagement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomersEmployees)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvCustomersEmployees;
        private System.Windows.Forms.Button btnAddCustomerEmployee;
        private System.Windows.Forms.Button btnEditCustomerEmployee;
        private System.Windows.Forms.Button btnRemoveCustomerEmployee;
    }
}
