namespace UI
{
    partial class Order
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
            custName = new Label();
            label2 = new Label();
            label3 = new Label();
            productId = new TextBox();
            productCount = new TextBox();
            add_product = new Button();
            endOrder = new Button();
            productList = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(670, 59);
            label1.Name = "label1";
            label1.Size = new Size(102, 46);
            label1.TabIndex = 0;
            label1.Text = "שלום";
            // 
            // custName
            // 
            custName.AutoSize = true;
            custName.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            custName.Location = new Point(461, 59);
            custName.Name = "custName";
            custName.Size = new Size(161, 46);
            custName.TabIndex = 1;
            custName.Text = "לקוח יקר";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(905, 193);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.Yes;
            label2.Size = new Size(147, 28);
            label2.TabIndex = 4;
            label2.Text = "הכנס קוד מוצר :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(905, 255);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.Yes;
            label3.Size = new Size(117, 28);
            label3.TabIndex = 5;
            label3.Text = "הכנס כמות :";
            // 
            // productId
            // 
            productId.Location = new Point(696, 194);
            productId.Name = "productId";
            productId.Size = new Size(203, 27);
            productId.TabIndex = 6;
            // 
            // productCount
            // 
            productCount.Location = new Point(696, 259);
            productCount.Name = "productCount";
            productCount.Size = new Size(203, 27);
            productCount.TabIndex = 7;
            // 
            // add_product
            // 
            add_product.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            add_product.Location = new Point(870, 475);
            add_product.Name = "add_product";
            add_product.Size = new Size(182, 74);
            add_product.TabIndex = 8;
            add_product.Text = "מוצר נוסף";
            add_product.UseVisualStyleBackColor = true;
            add_product.Click += add_product_Click;
            // 
            // endOrder
            // 
            endOrder.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            endOrder.Location = new Point(636, 475);
            endOrder.Name = "endOrder";
            endOrder.Size = new Size(182, 74);
            endOrder.TabIndex = 9;
            endOrder.Text = "סיום הזמנה";
            endOrder.UseVisualStyleBackColor = true;
            endOrder.Click += endOrder_Click;
            // 
            // productList
            // 
            productList.FormattingEnabled = true;
            productList.ItemHeight = 20;
            productList.Location = new Point(34, 145);
            productList.Name = "productList";
            productList.RightToLeft = RightToLeft.Yes;
            productList.Size = new Size(536, 404);
            productList.TabIndex = 10;
            productList.SelectedIndexChanged += productList_SelectedIndexChanged;
            // 
            // Order
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1160, 594);
            Controls.Add(productList);
            Controls.Add(endOrder);
            Controls.Add(add_product);
            Controls.Add(productCount);
            Controls.Add(productId);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(custName);
            Controls.Add(label1);
            Name = "Order";
            Text = "Order";
            Load += Order_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label custName;
        private Label label2;
        private Label label3;
        private TextBox productId;
        private TextBox productCount;
        private Button add_product;
        private Button endOrder;
        private ListBox productList;
    }
}