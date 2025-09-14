namespace UI
{
    partial class Manager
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
            customers = new TabControl();
            products = new TabPage();
            tabControl1 = new TabControl();
            add_product = new TabPage();
            price = new NumericUpDown();
            count_in_stock = new NumericUpDown();
            category = new ComboBox();
            label6 = new Label();
            label4 = new Label();
            label3 = new Label();
            add_product_button = new Button();
            name_product = new TextBox();
            label2 = new Label();
            delete_product = new TabPage();
            product_id = new NumericUpDown();
            label5 = new Label();
            delete_product_button = new Button();
            all_products = new TabPage();
            list_products = new ListBox();
            label7 = new Label();
            print_products = new Button();
            tabPage1 = new TabPage();
            id_prod_update = new NumericUpDown();
            search_product = new Button();
            label18 = new Label();
            price_prod_update = new NumericUpDown();
            count_in_stock_prod_update = new NumericUpDown();
            category_prod_update = new ComboBox();
            label14 = new Label();
            label15 = new Label();
            label16 = new Label();
            update_product = new Button();
            name_prod_update = new TextBox();
            label17 = new Label();
            label1 = new Label();
            tabPage2 = new TabPage();
            tabControl3 = new TabControl();
            tabPage3 = new TabPage();
            phone_add_cust = new TextBox();
            address__add_cust = new TextBox();
            cust_name_add_cust = new TextBox();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            add_cust_buttton = new Button();
            id_cust_add_cust = new TextBox();
            label11 = new Label();
            tabPage4 = new TabPage();
            id_cust_delete_cust = new TextBox();
            label12 = new Label();
            delete_cust_button = new Button();
            tabPage5 = new TabPage();
            list_customers = new ListBox();
            label13 = new Label();
            print_customers = new Button();
            tabPage6 = new TabPage();
            search_cust = new Button();
            phone_cust_update_cust = new TextBox();
            address_cust_update_cust = new TextBox();
            name_cust_update_cust = new TextBox();
            label19 = new Label();
            label20 = new Label();
            label21 = new Label();
            id_cust_update_cust = new TextBox();
            label22 = new Label();
            update_cust_button = new Button();
            label24 = new Label();
            sales = new TabPage();
            tabControl2 = new TabControl();
            add_sale = new TabPage();
            label31 = new Label();
            label32 = new Label();
            end_sale_add_sale = new DateTimePicker();
            begin_sale_add_sale = new DateTimePicker();
            club_add_sale = new CheckBox();
            product_id_add_sale = new NumericUpDown();
            price_add_sale = new NumericUpDown();
            count_add_sale = new NumericUpDown();
            label33 = new Label();
            label34 = new Label();
            add_sale_button = new Button();
            label35 = new Label();
            tabPage7 = new TabPage();
            id_sale_delete = new NumericUpDown();
            label36 = new Label();
            delete_sele_button = new Button();
            tabPage9 = new TabPage();
            list_sales = new ListBox();
            label25 = new Label();
            print_sales = new Button();
            tabPage11 = new TabPage();
            search_sale = new Button();
            id_sale_update_sale = new NumericUpDown();
            label44 = new Label();
            label45 = new Label();
            label46 = new Label();
            end_sale_update_sale = new DateTimePicker();
            begin_sale_update_sale = new DateTimePicker();
            club_update_sale = new CheckBox();
            id_product_update_sale = new NumericUpDown();
            price_update_sale = new NumericUpDown();
            count_in_sale_update_sale = new NumericUpDown();
            label47 = new Label();
            label48 = new Label();
            update_sale_button = new Button();
            label49 = new Label();
            label50 = new Label();
            customers.SuspendLayout();
            products.SuspendLayout();
            tabControl1.SuspendLayout();
            add_product.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)price).BeginInit();
            ((System.ComponentModel.ISupportInitialize)count_in_stock).BeginInit();
            delete_product.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)product_id).BeginInit();
            all_products.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)id_prod_update).BeginInit();
            ((System.ComponentModel.ISupportInitialize)price_prod_update).BeginInit();
            ((System.ComponentModel.ISupportInitialize)count_in_stock_prod_update).BeginInit();
            tabPage2.SuspendLayout();
            tabControl3.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            tabPage5.SuspendLayout();
            tabPage6.SuspendLayout();
            sales.SuspendLayout();
            tabControl2.SuspendLayout();
            add_sale.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)product_id_add_sale).BeginInit();
            ((System.ComponentModel.ISupportInitialize)price_add_sale).BeginInit();
            ((System.ComponentModel.ISupportInitialize)count_add_sale).BeginInit();
            tabPage7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)id_sale_delete).BeginInit();
            tabPage9.SuspendLayout();
            tabPage11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)id_sale_update_sale).BeginInit();
            ((System.ComponentModel.ISupportInitialize)id_product_update_sale).BeginInit();
            ((System.ComponentModel.ISupportInitialize)price_update_sale).BeginInit();
            ((System.ComponentModel.ISupportInitialize)count_in_sale_update_sale).BeginInit();
            SuspendLayout();
            // 
            // customers
            // 
            customers.Controls.Add(products);
            customers.Controls.Add(tabPage2);
            customers.Controls.Add(sales);
            customers.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            customers.ItemSize = new Size(120, 25);
            customers.Location = new Point(2, 1);
            customers.Name = "customers";
            customers.Padding = new Point(6, 0);
            customers.RightToLeft = RightToLeft.Yes;
            customers.RightToLeftLayout = true;
            customers.SelectedIndex = 0;
            customers.Size = new Size(1047, 587);
            customers.SizeMode = TabSizeMode.Fixed;
            customers.TabIndex = 5;
            // 
            // products
            // 
            products.Controls.Add(tabControl1);
            products.Controls.Add(label1);
            products.Location = new Point(4, 29);
            products.Name = "products";
            products.Padding = new Padding(3);
            products.Size = new Size(1039, 554);
            products.TabIndex = 0;
            products.Text = "מוצרים";
            products.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(add_product);
            tabControl1.Controls.Add(delete_product);
            tabControl1.Controls.Add(all_products);
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Location = new Point(75, 70);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(857, 450);
            tabControl1.TabIndex = 5;
            // 
            // add_product
            // 
            add_product.Controls.Add(price);
            add_product.Controls.Add(count_in_stock);
            add_product.Controls.Add(category);
            add_product.Controls.Add(label6);
            add_product.Controls.Add(label4);
            add_product.Controls.Add(label3);
            add_product.Controls.Add(add_product_button);
            add_product.Controls.Add(name_product);
            add_product.Controls.Add(label2);
            add_product.Location = new Point(4, 37);
            add_product.Name = "add_product";
            add_product.Padding = new Padding(3);
            add_product.Size = new Size(849, 409);
            add_product.TabIndex = 0;
            add_product.Text = "הוספת מוצר";
            add_product.UseVisualStyleBackColor = true;
            // 
            // price
            // 
            price.DecimalPlaces = 2;
            price.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            price.Location = new Point(230, 172);
            price.Name = "price";
            price.Size = new Size(180, 34);
            price.TabIndex = 14;
            // 
            // count_in_stock
            // 
            count_in_stock.Location = new Point(230, 232);
            count_in_stock.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            count_in_stock.Name = "count_in_stock";
            count_in_stock.Size = new Size(178, 34);
            count_in_stock.TabIndex = 13;
            // 
            // category
            // 
            category.FormattingEnabled = true;
            category.Items.AddRange(new object[] { "ביולוגיה", "ילדים", "נוער", "מבוגרים", "קודש" });
            category.Location = new Point(230, 112);
            category.Name = "category";
            category.Size = new Size(180, 36);
            category.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(437, 170);
            label6.Name = "label6";
            label6.RightToLeft = RightToLeft.Yes;
            label6.Size = new Size(70, 31);
            label6.TabIndex = 11;
            label6.Text = "מחיר:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(431, 232);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.Yes;
            label4.Size = new Size(140, 31);
            label4.TabIndex = 7;
            label4.Text = "כמות במלאי:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(437, 109);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.Yes;
            label3.Size = new Size(101, 31);
            label3.TabIndex = 5;
            label3.Text = "קטגוריה:";
            // 
            // add_product_button
            // 
            add_product_button.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            add_product_button.Location = new Point(25, 323);
            add_product_button.Name = "add_product_button";
            add_product_button.Size = new Size(193, 71);
            add_product_button.TabIndex = 2;
            add_product_button.Text = "הוספת מוצר";
            add_product_button.UseVisualStyleBackColor = true;
            add_product_button.Click += add_product_button_Click;
            // 
            // name_product
            // 
            name_product.Location = new Point(230, 48);
            name_product.Name = "name_product";
            name_product.Size = new Size(180, 34);
            name_product.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(431, 48);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.Yes;
            label2.Size = new Size(107, 31);
            label2.TabIndex = 3;
            label2.Text = "שם מוצר:";
            // 
            // delete_product
            // 
            delete_product.Controls.Add(product_id);
            delete_product.Controls.Add(label5);
            delete_product.Controls.Add(delete_product_button);
            delete_product.Location = new Point(4, 37);
            delete_product.Name = "delete_product";
            delete_product.Padding = new Padding(3);
            delete_product.Size = new Size(849, 409);
            delete_product.TabIndex = 1;
            delete_product.Text = "מחיקת מוצר";
            delete_product.UseVisualStyleBackColor = true;
            // 
            // product_id
            // 
            product_id.Location = new Point(168, 91);
            product_id.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            product_id.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            product_id.Name = "product_id";
            product_id.Size = new Size(178, 34);
            product_id.TabIndex = 14;
            product_id.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(367, 91);
            label5.Name = "label5";
            label5.RightToLeft = RightToLeft.Yes;
            label5.Size = new Size(189, 31);
            label5.TabIndex = 5;
            label5.Text = "הכנס מזהה מוצר:";
            // 
            // delete_product_button
            // 
            delete_product_button.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            delete_product_button.Location = new Point(245, 290);
            delete_product_button.Name = "delete_product_button";
            delete_product_button.Size = new Size(193, 71);
            delete_product_button.TabIndex = 3;
            delete_product_button.Text = "מחיקת מוצר";
            delete_product_button.UseVisualStyleBackColor = true;
            delete_product_button.Click += delete_product_button_Click;
            // 
            // all_products
            // 
            all_products.Controls.Add(list_products);
            all_products.Controls.Add(label7);
            all_products.Controls.Add(print_products);
            all_products.Location = new Point(4, 37);
            all_products.Name = "all_products";
            all_products.Padding = new Padding(3);
            all_products.Size = new Size(849, 409);
            all_products.TabIndex = 4;
            all_products.Text = "מוצרים";
            all_products.UseVisualStyleBackColor = true;
            // 
            // list_products
            // 
            list_products.FormattingEnabled = true;
            list_products.ItemHeight = 28;
            list_products.Location = new Point(32, 77);
            list_products.Name = "list_products";
            list_products.Size = new Size(788, 312);
            list_products.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            label7.Location = new Point(626, 29);
            label7.Name = "label7";
            label7.Size = new Size(194, 38);
            label7.TabIndex = 2;
            label7.Text = "המוצרים שלנו";
            // 
            // print_products
            // 
            print_products.Location = new Point(32, 15);
            print_products.Name = "print_products";
            print_products.Size = new Size(170, 52);
            print_products.TabIndex = 1;
            print_products.Text = "להצגת המוצרים";
            print_products.UseVisualStyleBackColor = true;
            print_products.Click += print_products_Click;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(id_prod_update);
            tabPage1.Controls.Add(search_product);
            tabPage1.Controls.Add(label18);
            tabPage1.Controls.Add(price_prod_update);
            tabPage1.Controls.Add(count_in_stock_prod_update);
            tabPage1.Controls.Add(category_prod_update);
            tabPage1.Controls.Add(label14);
            tabPage1.Controls.Add(label15);
            tabPage1.Controls.Add(label16);
            tabPage1.Controls.Add(update_product);
            tabPage1.Controls.Add(name_prod_update);
            tabPage1.Controls.Add(label17);
            tabPage1.Location = new Point(4, 37);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(849, 409);
            tabPage1.TabIndex = 6;
            tabPage1.Text = "עדכון מוצר";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // id_prod_update
            // 
            id_prod_update.Location = new Point(278, 28);
            id_prod_update.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            id_prod_update.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            id_prod_update.Name = "id_prod_update";
            id_prod_update.Size = new Size(180, 34);
            id_prod_update.TabIndex = 27;
            id_prod_update.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // search_product
            // 
            search_product.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            search_product.Location = new Point(183, 29);
            search_product.Name = "search_product";
            search_product.Size = new Size(89, 34);
            search_product.TabIndex = 26;
            search_product.Text = "חפש";
            search_product.UseVisualStyleBackColor = true;
            search_product.Click += search_product_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label18.Location = new Point(485, 32);
            label18.Name = "label18";
            label18.RightToLeft = RightToLeft.Yes;
            label18.Size = new Size(129, 31);
            label18.TabIndex = 25;
            label18.Text = "מזהה מוצר:";
            // 
            // price_prod_update
            // 
            price_prod_update.DecimalPlaces = 2;
            price_prod_update.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            price_prod_update.Location = new Point(278, 208);
            price_prod_update.Name = "price_prod_update";
            price_prod_update.Size = new Size(180, 34);
            price_prod_update.TabIndex = 23;
            // 
            // count_in_stock_prod_update
            // 
            count_in_stock_prod_update.Location = new Point(278, 268);
            count_in_stock_prod_update.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            count_in_stock_prod_update.Name = "count_in_stock_prod_update";
            count_in_stock_prod_update.Size = new Size(178, 34);
            count_in_stock_prod_update.TabIndex = 22;
            // 
            // category_prod_update
            // 
            category_prod_update.FormattingEnabled = true;
            category_prod_update.Items.AddRange(new object[] { "נוער", "ביולוגיה", "קודש", "מבוגרים", "ילדים" });
            category_prod_update.Location = new Point(278, 148);
            category_prod_update.Name = "category_prod_update";
            category_prod_update.Size = new Size(180, 36);
            category_prod_update.TabIndex = 19;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label14.Location = new Point(485, 206);
            label14.Name = "label14";
            label14.RightToLeft = RightToLeft.Yes;
            label14.Size = new Size(70, 31);
            label14.TabIndex = 21;
            label14.Text = "מחיר:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label15.Location = new Point(479, 268);
            label15.Name = "label15";
            label15.RightToLeft = RightToLeft.Yes;
            label15.Size = new Size(140, 31);
            label15.TabIndex = 20;
            label15.Text = "כמות במלאי:";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label16.Location = new Point(485, 145);
            label16.Name = "label16";
            label16.RightToLeft = RightToLeft.Yes;
            label16.Size = new Size(101, 31);
            label16.TabIndex = 18;
            label16.Text = "קטגוריה:";
            // 
            // update_product
            // 
            update_product.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            update_product.Location = new Point(43, 310);
            update_product.Name = "update_product";
            update_product.Size = new Size(193, 71);
            update_product.TabIndex = 15;
            update_product.Text = "עדכון מוצר";
            update_product.UseVisualStyleBackColor = true;
            update_product.Click += update_product_Click;
            // 
            // name_prod_update
            // 
            name_prod_update.Location = new Point(278, 84);
            name_prod_update.Name = "name_prod_update";
            name_prod_update.Size = new Size(180, 34);
            name_prod_update.TabIndex = 17;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label17.Location = new Point(479, 84);
            label17.Name = "label17";
            label17.RightToLeft = RightToLeft.Yes;
            label17.Size = new Size(107, 31);
            label17.TabIndex = 16;
            label17.Text = "שם מוצר:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(444, 21);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(129, 46);
            label1.TabIndex = 0;
            label1.Text = "מוצרים";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(tabControl3);
            tabPage2.Controls.Add(label24);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1039, 554);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "לקוחות";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabControl3
            // 
            tabControl3.Controls.Add(tabPage3);
            tabControl3.Controls.Add(tabPage4);
            tabControl3.Controls.Add(tabPage5);
            tabControl3.Controls.Add(tabPage6);
            tabControl3.Location = new Point(91, 77);
            tabControl3.Name = "tabControl3";
            tabControl3.SelectedIndex = 0;
            tabControl3.Size = new Size(857, 450);
            tabControl3.TabIndex = 7;
            tabControl3.SelectedIndexChanged += tabControl3_SelectedIndexChanged;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(phone_add_cust);
            tabPage3.Controls.Add(address__add_cust);
            tabPage3.Controls.Add(cust_name_add_cust);
            tabPage3.Controls.Add(label8);
            tabPage3.Controls.Add(label9);
            tabPage3.Controls.Add(label10);
            tabPage3.Controls.Add(add_cust_buttton);
            tabPage3.Controls.Add(id_cust_add_cust);
            tabPage3.Controls.Add(label11);
            tabPage3.Location = new Point(4, 37);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(849, 409);
            tabPage3.TabIndex = 0;
            tabPage3.Text = "הוספת לקוח";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // phone_add_cust
            // 
            phone_add_cust.Location = new Point(230, 235);
            phone_add_cust.MaxLength = 10;
            phone_add_cust.Name = "phone_add_cust";
            phone_add_cust.Size = new Size(180, 34);
            phone_add_cust.TabIndex = 17;
            // 
            // address__add_cust
            // 
            address__add_cust.Location = new Point(230, 173);
            address__add_cust.Name = "address__add_cust";
            address__add_cust.Size = new Size(180, 34);
            address__add_cust.TabIndex = 16;
            // 
            // cust_name_add_cust
            // 
            cust_name_add_cust.Location = new Point(230, 109);
            cust_name_add_cust.Name = "cust_name_add_cust";
            cust_name_add_cust.Size = new Size(180, 34);
            cust_name_add_cust.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location = new Point(440, 173);
            label8.Name = "label8";
            label8.RightToLeft = RightToLeft.Yes;
            label8.Size = new Size(85, 31);
            label8.TabIndex = 11;
            label8.Text = "כתובת:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(434, 235);
            label9.Name = "label9";
            label9.RightToLeft = RightToLeft.Yes;
            label9.Size = new Size(75, 31);
            label9.TabIndex = 7;
            label9.Text = "טלפון:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label10.Location = new Point(440, 112);
            label10.Name = "label10";
            label10.RightToLeft = RightToLeft.Yes;
            label10.Size = new Size(109, 31);
            label10.TabIndex = 5;
            label10.Text = "שם לקוח:";
            // 
            // add_cust_buttton
            // 
            add_cust_buttton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            add_cust_buttton.Location = new Point(25, 323);
            add_cust_buttton.Name = "add_cust_buttton";
            add_cust_buttton.Size = new Size(193, 71);
            add_cust_buttton.TabIndex = 2;
            add_cust_buttton.Text = "הוספת לקוח";
            add_cust_buttton.UseVisualStyleBackColor = true;
            add_cust_buttton.Click += add_cust_buttton_Click;
            // 
            // id_cust_add_cust
            // 
            id_cust_add_cust.Location = new Point(230, 48);
            id_cust_add_cust.MaxLength = 9;
            id_cust_add_cust.Name = "id_cust_add_cust";
            id_cust_add_cust.Size = new Size(180, 34);
            id_cust_add_cust.TabIndex = 4;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label11.Location = new Point(434, 51);
            label11.Name = "label11";
            label11.RightToLeft = RightToLeft.Yes;
            label11.Size = new Size(131, 31);
            label11.TabIndex = 3;
            label11.Text = "מזהה לקוח:";
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(id_cust_delete_cust);
            tabPage4.Controls.Add(label12);
            tabPage4.Controls.Add(delete_cust_button);
            tabPage4.Location = new Point(4, 37);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(849, 409);
            tabPage4.TabIndex = 1;
            tabPage4.Text = "מחיקת לקוח";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // id_cust_delete_cust
            // 
            id_cust_delete_cust.Location = new Point(208, 88);
            id_cust_delete_cust.Name = "id_cust_delete_cust";
            id_cust_delete_cust.Size = new Size(184, 34);
            id_cust_delete_cust.TabIndex = 6;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label12.Location = new Point(398, 89);
            label12.Name = "label12";
            label12.RightToLeft = RightToLeft.Yes;
            label12.Size = new Size(191, 31);
            label12.TabIndex = 5;
            label12.Text = "הכנס מזהה לקוח:";
            // 
            // delete_cust_button
            // 
            delete_cust_button.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            delete_cust_button.Location = new Point(291, 288);
            delete_cust_button.Name = "delete_cust_button";
            delete_cust_button.Size = new Size(193, 71);
            delete_cust_button.TabIndex = 3;
            delete_cust_button.Text = "מחיקת לקוח";
            delete_cust_button.UseVisualStyleBackColor = true;
            delete_cust_button.Click += delete_cust_button_Click;
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(list_customers);
            tabPage5.Controls.Add(label13);
            tabPage5.Controls.Add(print_customers);
            tabPage5.Location = new Point(4, 37);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3);
            tabPage5.Size = new Size(849, 409);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "לקוחות";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // list_customers
            // 
            list_customers.FormattingEnabled = true;
            list_customers.ItemHeight = 28;
            list_customers.Location = new Point(30, 79);
            list_customers.Name = "list_customers";
            list_customers.Size = new Size(788, 312);
            list_customers.TabIndex = 6;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            label13.Location = new Point(624, 31);
            label13.Name = "label13";
            label13.Size = new Size(196, 38);
            label13.TabIndex = 5;
            label13.Text = "הלקוחות שלנו";
            // 
            // print_customers
            // 
            print_customers.Location = new Point(30, 17);
            print_customers.Name = "print_customers";
            print_customers.Size = new Size(170, 52);
            print_customers.TabIndex = 4;
            print_customers.Text = "להצגת הלקוחות";
            print_customers.UseVisualStyleBackColor = true;
            print_customers.Click += print_customers_Click;
            // 
            // tabPage6
            // 
            tabPage6.Controls.Add(search_cust);
            tabPage6.Controls.Add(phone_cust_update_cust);
            tabPage6.Controls.Add(address_cust_update_cust);
            tabPage6.Controls.Add(name_cust_update_cust);
            tabPage6.Controls.Add(label19);
            tabPage6.Controls.Add(label20);
            tabPage6.Controls.Add(label21);
            tabPage6.Controls.Add(id_cust_update_cust);
            tabPage6.Controls.Add(label22);
            tabPage6.Controls.Add(update_cust_button);
            tabPage6.Location = new Point(4, 37);
            tabPage6.Name = "tabPage6";
            tabPage6.Padding = new Padding(3);
            tabPage6.Size = new Size(849, 409);
            tabPage6.TabIndex = 6;
            tabPage6.Text = "עדכון לקוח";
            tabPage6.UseVisualStyleBackColor = true;
            // 
            // search_cust
            // 
            search_cust.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            search_cust.Location = new Point(168, 48);
            search_cust.Name = "search_cust";
            search_cust.Size = new Size(89, 34);
            search_cust.TabIndex = 27;
            search_cust.Text = "חפש";
            search_cust.UseVisualStyleBackColor = true;
            search_cust.Click += search_cust_Click;
            // 
            // phone_cust_update_cust
            // 
            phone_cust_update_cust.Location = new Point(263, 235);
            phone_cust_update_cust.MaxLength = 10;
            phone_cust_update_cust.Name = "phone_cust_update_cust";
            phone_cust_update_cust.Size = new Size(180, 34);
            phone_cust_update_cust.TabIndex = 25;
            // 
            // address_cust_update_cust
            // 
            address_cust_update_cust.Location = new Point(263, 173);
            address_cust_update_cust.Name = "address_cust_update_cust";
            address_cust_update_cust.Size = new Size(180, 34);
            address_cust_update_cust.TabIndex = 24;
            // 
            // name_cust_update_cust
            // 
            name_cust_update_cust.Location = new Point(263, 109);
            name_cust_update_cust.Name = "name_cust_update_cust";
            name_cust_update_cust.Size = new Size(180, 34);
            name_cust_update_cust.TabIndex = 23;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label19.Location = new Point(473, 173);
            label19.Name = "label19";
            label19.RightToLeft = RightToLeft.Yes;
            label19.Size = new Size(85, 31);
            label19.TabIndex = 22;
            label19.Text = "כתובת:";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label20.Location = new Point(467, 235);
            label20.Name = "label20";
            label20.RightToLeft = RightToLeft.Yes;
            label20.Size = new Size(75, 31);
            label20.TabIndex = 21;
            label20.Text = "טלפון:";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label21.Location = new Point(473, 112);
            label21.Name = "label21";
            label21.RightToLeft = RightToLeft.Yes;
            label21.Size = new Size(109, 31);
            label21.TabIndex = 20;
            label21.Text = "שם לקוח:";
            // 
            // id_cust_update_cust
            // 
            id_cust_update_cust.Location = new Point(263, 48);
            id_cust_update_cust.MaxLength = 9;
            id_cust_update_cust.Name = "id_cust_update_cust";
            id_cust_update_cust.Size = new Size(180, 34);
            id_cust_update_cust.TabIndex = 19;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label22.Location = new Point(467, 51);
            label22.Name = "label22";
            label22.RightToLeft = RightToLeft.Yes;
            label22.Size = new Size(131, 31);
            label22.TabIndex = 18;
            label22.Text = "מזהה לקוח:";
            // 
            // update_cust_button
            // 
            update_cust_button.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            update_cust_button.Location = new Point(43, 310);
            update_cust_button.Name = "update_cust_button";
            update_cust_button.Size = new Size(193, 71);
            update_cust_button.TabIndex = 15;
            update_cust_button.Text = "עדכון לקוח";
            update_cust_button.UseVisualStyleBackColor = true;
            update_cust_button.Click += update_cust_button_Click;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            label24.Location = new Point(460, 28);
            label24.Name = "label24";
            label24.RightToLeft = RightToLeft.Yes;
            label24.Size = new Size(133, 46);
            label24.TabIndex = 6;
            label24.Text = "לקוחות";
            // 
            // sales
            // 
            sales.Controls.Add(tabControl2);
            sales.Controls.Add(label50);
            sales.Location = new Point(4, 29);
            sales.Name = "sales";
            sales.Padding = new Padding(3);
            sales.Size = new Size(1039, 554);
            sales.TabIndex = 2;
            sales.Text = "מבצעים";
            sales.UseVisualStyleBackColor = true;
            // 
            // tabControl2
            // 
            tabControl2.Controls.Add(add_sale);
            tabControl2.Controls.Add(tabPage7);
            tabControl2.Controls.Add(tabPage9);
            tabControl2.Controls.Add(tabPage11);
            tabControl2.Location = new Point(91, 77);
            tabControl2.Name = "tabControl2";
            tabControl2.SelectedIndex = 0;
            tabControl2.Size = new Size(857, 450);
            tabControl2.TabIndex = 7;
            // 
            // add_sale
            // 
            add_sale.Controls.Add(label31);
            add_sale.Controls.Add(label32);
            add_sale.Controls.Add(end_sale_add_sale);
            add_sale.Controls.Add(begin_sale_add_sale);
            add_sale.Controls.Add(club_add_sale);
            add_sale.Controls.Add(product_id_add_sale);
            add_sale.Controls.Add(price_add_sale);
            add_sale.Controls.Add(count_add_sale);
            add_sale.Controls.Add(label33);
            add_sale.Controls.Add(label34);
            add_sale.Controls.Add(add_sale_button);
            add_sale.Controls.Add(label35);
            add_sale.Location = new Point(4, 37);
            add_sale.Name = "add_sale";
            add_sale.Padding = new Padding(3);
            add_sale.Size = new Size(849, 409);
            add_sale.TabIndex = 2;
            add_sale.Text = "הוספת מבצע";
            add_sale.UseVisualStyleBackColor = true;
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);
            label31.Location = new Point(582, 313);
            label31.Name = "label31";
            label31.Size = new Size(122, 32);
            label31.TabIndex = 30;
            label31.Text = "סוף מבצע:";
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label32.Location = new Point(582, 257);
            label32.Name = "label32";
            label32.Size = new Size(149, 31);
            label32.TabIndex = 29;
            label32.Text = "תחילת מבצע:";
            // 
            // end_sale_add_sale
            // 
            end_sale_add_sale.Location = new Point(275, 310);
            end_sale_add_sale.Name = "end_sale_add_sale";
            end_sale_add_sale.Size = new Size(290, 34);
            end_sale_add_sale.TabIndex = 28;
            // 
            // begin_sale_add_sale
            // 
            begin_sale_add_sale.Location = new Point(275, 251);
            begin_sale_add_sale.Name = "begin_sale_add_sale";
            begin_sale_add_sale.Size = new Size(290, 34);
            begin_sale_add_sale.TabIndex = 27;
            // 
            // club_add_sale
            // 
            club_add_sale.AutoSize = true;
            club_add_sale.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            club_add_sale.Location = new Point(535, 201);
            club_add_sale.Name = "club_add_sale";
            club_add_sale.RightToLeft = RightToLeft.No;
            club_add_sale.Size = new Size(193, 35);
            club_add_sale.TabIndex = 26;
            club_add_sale.Text = "    :ללקוח מועדון";
            club_add_sale.UseVisualStyleBackColor = true;
            // 
            // product_id_add_sale
            // 
            product_id_add_sale.Location = new Point(377, 30);
            product_id_add_sale.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            product_id_add_sale.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            product_id_add_sale.Name = "product_id_add_sale";
            product_id_add_sale.Size = new Size(178, 34);
            product_id_add_sale.TabIndex = 24;
            product_id_add_sale.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // price_add_sale
            // 
            price_add_sale.DecimalPlaces = 2;
            price_add_sale.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            price_add_sale.Location = new Point(377, 145);
            price_add_sale.Name = "price_add_sale";
            price_add_sale.Size = new Size(180, 34);
            price_add_sale.TabIndex = 23;
            // 
            // count_add_sale
            // 
            count_add_sale.Location = new Point(377, 86);
            count_add_sale.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            count_add_sale.Name = "count_add_sale";
            count_add_sale.Size = new Size(178, 34);
            count_add_sale.TabIndex = 22;
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label33.Location = new Point(582, 148);
            label33.Name = "label33";
            label33.RightToLeft = RightToLeft.Yes;
            label33.Size = new Size(132, 31);
            label33.TabIndex = 21;
            label33.Text = "מחיר מבצע:";
            // 
            // label34
            // 
            label34.AutoSize = true;
            label34.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label34.Location = new Point(582, 92);
            label34.Name = "label34";
            label34.RightToLeft = RightToLeft.Yes;
            label34.Size = new Size(146, 31);
            label34.TabIndex = 20;
            label34.Text = "כמות במבצע:";
            // 
            // add_sale_button
            // 
            add_sale_button.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            add_sale_button.Location = new Point(37, 316);
            add_sale_button.Name = "add_sale_button";
            add_sale_button.Size = new Size(193, 71);
            add_sale_button.TabIndex = 15;
            add_sale_button.Text = "הוספת מבצע";
            add_sale_button.UseVisualStyleBackColor = true;
            add_sale_button.Click += add_sale_button_Click_1;
            // 
            // label35
            // 
            label35.AutoSize = true;
            label35.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label35.Location = new Point(582, 36);
            label35.Name = "label35";
            label35.RightToLeft = RightToLeft.Yes;
            label35.Size = new Size(129, 31);
            label35.TabIndex = 16;
            label35.Text = "מזהה מוצר:";
            // 
            // tabPage7
            // 
            tabPage7.Controls.Add(id_sale_delete);
            tabPage7.Controls.Add(label36);
            tabPage7.Controls.Add(delete_sele_button);
            tabPage7.Location = new Point(4, 37);
            tabPage7.Name = "tabPage7";
            tabPage7.Padding = new Padding(3);
            tabPage7.Size = new Size(849, 409);
            tabPage7.TabIndex = 3;
            tabPage7.Text = "מחיקת מבצע";
            tabPage7.UseVisualStyleBackColor = true;
            // 
            // id_sale_delete
            // 
            id_sale_delete.Location = new Point(241, 84);
            id_sale_delete.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            id_sale_delete.Minimum = new decimal(new int[] { 200, 0, 0, 0 });
            id_sale_delete.Name = "id_sale_delete";
            id_sale_delete.Size = new Size(178, 34);
            id_sale_delete.TabIndex = 17;
            id_sale_delete.Value = new decimal(new int[] { 200, 0, 0, 0 });
            // 
            // label36
            // 
            label36.AutoSize = true;
            label36.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label36.Location = new Point(443, 87);
            label36.Name = "label36";
            label36.RightToLeft = RightToLeft.Yes;
            label36.Size = new Size(197, 31);
            label36.TabIndex = 16;
            label36.Text = "הכנס מזהה מבצע:";
            // 
            // delete_sele_button
            // 
            delete_sele_button.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            delete_sele_button.Location = new Point(318, 283);
            delete_sele_button.Name = "delete_sele_button";
            delete_sele_button.Size = new Size(193, 71);
            delete_sele_button.TabIndex = 15;
            delete_sele_button.Text = "מחיקת מבצע";
            delete_sele_button.UseVisualStyleBackColor = true;
            delete_sele_button.Click += delete_sele_button_Click;
            // 
            // tabPage9
            // 
            tabPage9.Controls.Add(list_sales);
            tabPage9.Controls.Add(label25);
            tabPage9.Controls.Add(print_sales);
            tabPage9.Location = new Point(4, 37);
            tabPage9.Name = "tabPage9";
            tabPage9.Padding = new Padding(3);
            tabPage9.Size = new Size(849, 409);
            tabPage9.TabIndex = 5;
            tabPage9.Text = "מבצעים";
            tabPage9.UseVisualStyleBackColor = true;
            // 
            // list_sales
            // 
            list_sales.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point);
            list_sales.FormattingEnabled = true;
            list_sales.ItemHeight = 17;
            list_sales.Location = new Point(6, 75);
            list_sales.Name = "list_sales";
            list_sales.Size = new Size(834, 293);
            list_sales.TabIndex = 9;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            label25.Location = new Point(642, 31);
            label25.Name = "label25";
            label25.Size = new Size(204, 38);
            label25.TabIndex = 8;
            label25.Text = "המבצעים שלנו";
            // 
            // print_sales
            // 
            print_sales.Location = new Point(6, 17);
            print_sales.Name = "print_sales";
            print_sales.Size = new Size(170, 52);
            print_sales.TabIndex = 7;
            print_sales.Text = "להצגת המבצעים";
            print_sales.UseVisualStyleBackColor = true;
            print_sales.Click += print_sales_Click;
            // 
            // tabPage11
            // 
            tabPage11.Controls.Add(search_sale);
            tabPage11.Controls.Add(id_sale_update_sale);
            tabPage11.Controls.Add(label44);
            tabPage11.Controls.Add(label45);
            tabPage11.Controls.Add(label46);
            tabPage11.Controls.Add(end_sale_update_sale);
            tabPage11.Controls.Add(begin_sale_update_sale);
            tabPage11.Controls.Add(club_update_sale);
            tabPage11.Controls.Add(id_product_update_sale);
            tabPage11.Controls.Add(price_update_sale);
            tabPage11.Controls.Add(count_in_sale_update_sale);
            tabPage11.Controls.Add(label47);
            tabPage11.Controls.Add(label48);
            tabPage11.Controls.Add(update_sale_button);
            tabPage11.Controls.Add(label49);
            tabPage11.Location = new Point(4, 37);
            tabPage11.Name = "tabPage11";
            tabPage11.Padding = new Padding(3);
            tabPage11.Size = new Size(849, 409);
            tabPage11.TabIndex = 7;
            tabPage11.Text = "עדכון מבצע";
            tabPage11.UseVisualStyleBackColor = true;
            // 
            // search_sale
            // 
            search_sale.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            search_sale.Location = new Point(279, 19);
            search_sale.Name = "search_sale";
            search_sale.Size = new Size(89, 34);
            search_sale.TabIndex = 45;
            search_sale.Text = "חפש";
            search_sale.UseVisualStyleBackColor = true;
            search_sale.Click += search_sale_Click;
            // 
            // id_sale_update_sale
            // 
            id_sale_update_sale.Location = new Point(383, 19);
            id_sale_update_sale.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            id_sale_update_sale.Minimum = new decimal(new int[] { 200, 0, 0, 0 });
            id_sale_update_sale.Name = "id_sale_update_sale";
            id_sale_update_sale.Size = new Size(178, 34);
            id_sale_update_sale.TabIndex = 44;
            id_sale_update_sale.Value = new decimal(new int[] { 200, 0, 0, 0 });
            // 
            // label44
            // 
            label44.AutoSize = true;
            label44.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label44.Location = new Point(588, 25);
            label44.Name = "label44";
            label44.RightToLeft = RightToLeft.Yes;
            label44.Size = new Size(137, 31);
            label44.TabIndex = 43;
            label44.Text = "מזהה מבצע:";
            // 
            // label45
            // 
            label45.AutoSize = true;
            label45.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);
            label45.Location = new Point(586, 354);
            label45.Name = "label45";
            label45.Size = new Size(122, 32);
            label45.TabIndex = 42;
            label45.Text = "סוף מבצע:";
            // 
            // label46
            // 
            label46.AutoSize = true;
            label46.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label46.Location = new Point(586, 298);
            label46.Name = "label46";
            label46.Size = new Size(149, 31);
            label46.TabIndex = 41;
            label46.Text = "תחילת מבצע:";
            // 
            // end_sale_update_sale
            // 
            end_sale_update_sale.Location = new Point(279, 351);
            end_sale_update_sale.Name = "end_sale_update_sale";
            end_sale_update_sale.Size = new Size(290, 34);
            end_sale_update_sale.TabIndex = 40;
            // 
            // begin_sale_update_sale
            // 
            begin_sale_update_sale.Location = new Point(279, 292);
            begin_sale_update_sale.Name = "begin_sale_update_sale";
            begin_sale_update_sale.Size = new Size(290, 34);
            begin_sale_update_sale.TabIndex = 39;
            // 
            // club_update_sale
            // 
            club_update_sale.AutoSize = true;
            club_update_sale.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            club_update_sale.Location = new Point(539, 242);
            club_update_sale.Name = "club_update_sale";
            club_update_sale.RightToLeft = RightToLeft.No;
            club_update_sale.Size = new Size(193, 35);
            club_update_sale.TabIndex = 38;
            club_update_sale.Text = "    :ללקוח מועדון";
            club_update_sale.UseVisualStyleBackColor = true;
            // 
            // id_product_update_sale
            // 
            id_product_update_sale.Location = new Point(381, 71);
            id_product_update_sale.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            id_product_update_sale.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            id_product_update_sale.Name = "id_product_update_sale";
            id_product_update_sale.Size = new Size(178, 34);
            id_product_update_sale.TabIndex = 37;
            id_product_update_sale.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // price_update_sale
            // 
            price_update_sale.DecimalPlaces = 2;
            price_update_sale.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            price_update_sale.Location = new Point(381, 186);
            price_update_sale.Name = "price_update_sale";
            price_update_sale.Size = new Size(180, 34);
            price_update_sale.TabIndex = 36;
            // 
            // count_in_sale_update_sale
            // 
            count_in_sale_update_sale.Location = new Point(381, 127);
            count_in_sale_update_sale.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            count_in_sale_update_sale.Name = "count_in_sale_update_sale";
            count_in_sale_update_sale.Size = new Size(178, 34);
            count_in_sale_update_sale.TabIndex = 35;
            // 
            // label47
            // 
            label47.AutoSize = true;
            label47.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label47.Location = new Point(586, 189);
            label47.Name = "label47";
            label47.RightToLeft = RightToLeft.Yes;
            label47.Size = new Size(132, 31);
            label47.TabIndex = 34;
            label47.Text = "מחיר מבצע:";
            // 
            // label48
            // 
            label48.AutoSize = true;
            label48.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label48.Location = new Point(586, 133);
            label48.Name = "label48";
            label48.RightToLeft = RightToLeft.Yes;
            label48.Size = new Size(146, 31);
            label48.TabIndex = 33;
            label48.Text = "כמות במבצע:";
            // 
            // update_sale_button
            // 
            update_sale_button.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            update_sale_button.Location = new Point(34, 312);
            update_sale_button.Name = "update_sale_button";
            update_sale_button.Size = new Size(193, 71);
            update_sale_button.TabIndex = 31;
            update_sale_button.Text = "עדכון מבצע";
            update_sale_button.UseVisualStyleBackColor = true;
            update_sale_button.Click += update_sale_button_Click;
            // 
            // label49
            // 
            label49.AutoSize = true;
            label49.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label49.Location = new Point(586, 76);
            label49.Name = "label49";
            label49.RightToLeft = RightToLeft.Yes;
            label49.Size = new Size(129, 31);
            label49.TabIndex = 32;
            label49.Text = "מזהה מוצר:";
            // 
            // label50
            // 
            label50.AutoSize = true;
            label50.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            label50.Location = new Point(460, 28);
            label50.Name = "label50";
            label50.RightToLeft = RightToLeft.Yes;
            label50.Size = new Size(141, 46);
            label50.TabIndex = 6;
            label50.Text = "מבצעים";
            // 
            // Manager
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1052, 588);
            Controls.Add(customers);
            Name = "Manager";
            Text = "Manager";
            customers.ResumeLayout(false);
            products.ResumeLayout(false);
            products.PerformLayout();
            tabControl1.ResumeLayout(false);
            add_product.ResumeLayout(false);
            add_product.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)price).EndInit();
            ((System.ComponentModel.ISupportInitialize)count_in_stock).EndInit();
            delete_product.ResumeLayout(false);
            delete_product.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)product_id).EndInit();
            all_products.ResumeLayout(false);
            all_products.PerformLayout();
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)id_prod_update).EndInit();
            ((System.ComponentModel.ISupportInitialize)price_prod_update).EndInit();
            ((System.ComponentModel.ISupportInitialize)count_in_stock_prod_update).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabControl3.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            tabPage6.ResumeLayout(false);
            tabPage6.PerformLayout();
            sales.ResumeLayout(false);
            sales.PerformLayout();
            tabControl2.ResumeLayout(false);
            add_sale.ResumeLayout(false);
            add_sale.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)product_id_add_sale).EndInit();
            ((System.ComponentModel.ISupportInitialize)price_add_sale).EndInit();
            ((System.ComponentModel.ISupportInitialize)count_add_sale).EndInit();
            tabPage7.ResumeLayout(false);
            tabPage7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)id_sale_delete).EndInit();
            tabPage9.ResumeLayout(false);
            tabPage9.PerformLayout();
            tabPage11.ResumeLayout(false);
            tabPage11.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)id_sale_update_sale).EndInit();
            ((System.ComponentModel.ISupportInitialize)id_product_update_sale).EndInit();
            ((System.ComponentModel.ISupportInitialize)price_update_sale).EndInit();
            ((System.ComponentModel.ISupportInitialize)count_in_sale_update_sale).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private TabControl customers;
        private TabPage products;
        private TabPage tabPage2;
        private Label label1;
        private TabPage sales;
        private TabControl tabControl2;
        private TabPage add_sale;
        private Label label31;
        private Label label32;
        private DateTimePicker end_sale_add_sale;
        private DateTimePicker begin_sale_add_sale;
        private CheckBox club_add_sale;
        private NumericUpDown product_id_add_sale;
        private NumericUpDown price_add_sale;
        private NumericUpDown count_add_sale;
        private Label label33;
        private Label label34;
        private Button add_sale_button;
        private Label label35;
        private TabPage tabPage7;
        private NumericUpDown id_sale_delete;
        private Label label36;
        private Button delete_sele_button;
        private TabPage tabPage9;
        private TabPage tabPage11;
        private NumericUpDown id_sale_update_sale;
        private Label label44;
        private Label label45;
        private Label label46;
        private DateTimePicker end_sale_update_sale;
        private DateTimePicker begin_sale_update_sale;
        private CheckBox club_update_sale;
        private NumericUpDown id_product_update_sale;
        private NumericUpDown price_update_sale;
        private NumericUpDown count_in_sale_update_sale;
        private Label label47;
        private Label label48;
        private Button update_sale_button;
        private Label label49;
        private Label label50;
        private TabControl tabControl1;
        private TabPage add_product;
        private NumericUpDown price;
        private NumericUpDown count_in_stock;
        private ComboBox category;
        private Label label6;
        private Label label4;
        private Label label3;
        private Button add_product_button;
        private TextBox name_product;
        private Label label2;
        private TabPage delete_product;
        private NumericUpDown product_id;
        private Label label5;
        private Button delete_product_button;
        private TabPage all_products;
        private Label label7;
        private Button print_products;
        private TabPage tabPage1;
        private Label label18;
        private NumericUpDown price_prod_update;
        private NumericUpDown count_in_stock_prod_update;
        private ComboBox category_prod_update;
        private Label label14;
        private Label label15;
        private Label label16;
        private Button update_product;
        private TextBox name_prod_update;
        private Label label17;
        private TabControl tabControl3;
        private TabPage tabPage3;
        private Label label8;
        private Label label9;
        private Label label10;
        private Button add_cust_buttton;
        private TextBox id_cust_add_cust;
        private Label label11;
        private TabPage tabPage4;
        private Label label12;
        private Button delete_cust_button;
        private TabPage tabPage5;
        private TabPage tabPage6;
        private NumericUpDown numericUpDown4;
        private NumericUpDown numericUpDown5;
        private NumericUpDown numericUpDown6;
        private ComboBox comboBox2;
        private Button update_cust_button;
        private TextBox textBox2;
        private Label label23;
        private Label label24;
        private TextBox phone_add_cust;
        private TextBox address__add_cust;
        private TextBox cust_name_add_cust;
        private TextBox id_cust_delete_cust;
        private TextBox phone_cust_update_cust;
        private TextBox address_cust_update_cust;
        private TextBox name_cust_update_cust;
        private Label label19;
        private Label label20;
        private Label label21;
        private TextBox id_cust_update_cust;
        private Label label22;
        private ListBox list_products;
        private ListBox list_customers;
        private Label label13;
        private Button print_customers;
        private ListBox list_sales;
        private Label label25;
        private Button print_sales;
        private Button search_product;
        private Button search_cust;
        private Button search_sale;
        private NumericUpDown id_prod_update;
    }
}