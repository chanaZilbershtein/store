namespace UI
{
    partial class Customer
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
            label1 = new Label();
            label2 = new Label();
            IdCustomer = new TextBox();
            Sava = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(505, 105);
            label1.Name = "label1";
            label1.Size = new Size(169, 46);
            label1.TabIndex = 0;
            label1.Text = "ברוך הבא";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(648, 243);
            label2.Name = "label2";
            label2.Size = new Size(144, 25);
            label2.TabIndex = 1;
            label2.Text = "הכנס מזהה לקוח";
            // 
            // IdCustomer
            // 
            IdCustomer.Location = new Point(334, 241);
            IdCustomer.MaxLength = 9;
            IdCustomer.Name = "IdCustomer";
            IdCustomer.Size = new Size(251, 27);
            IdCustomer.TabIndex = 2;
            // 
            // Sava
            // 
            Sava.Location = new Point(136, 375);
            Sava.Name = "Sava";
            Sava.Size = new Size(190, 73);
            Sava.TabIndex = 3;
            Sava.Text = "אישור";
            Sava.UseVisualStyleBackColor = true;
            Sava.Click += Sava_Click;
            // 
            // Customer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1053, 528);
            Controls.Add(Sava);
            Controls.Add(IdCustomer);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Customer";
            Text = "Customer";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox IdCustomer;
        private Button Sava;
    }
}