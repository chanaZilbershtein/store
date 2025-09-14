namespace UI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Customer = new Button();
            Manager = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // Customer
            // 
            Customer.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            Customer.Location = new Point(523, 169);
            Customer.Name = "Customer";
            Customer.Size = new Size(233, 120);
            Customer.TabIndex = 0;
            Customer.Text = "לקוח";
            Customer.UseVisualStyleBackColor = true;
            Customer.Click += Customer_Click;
            // 
            // Manager
            // 
            Manager.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            Manager.Location = new Point(201, 169);
            Manager.Name = "Manager";
            Manager.Size = new Size(233, 120);
            Manager.TabIndex = 1;
            Manager.Text = "מנהל";
            Manager.UseVisualStyleBackColor = true;
            Manager.Click += Manager_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(355, 63);
            label1.Name = "label1";
            label1.Size = new Size(215, 46);
            label1.TabIndex = 2;
            label1.Text = "קופה רושמת";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(918, 549);
            Controls.Add(label1);
            Controls.Add(Manager);
            Controls.Add(Customer);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Customer;
        private Button Manager;
        private Label label1;
    }
}