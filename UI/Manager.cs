using BO;
using DO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class Manager : Form
    {
        private BlApi.IBl _bl = BlApi.Factory.Get();

        public Manager()
        {
            InitializeComponent();
        }

        private void backgroundWorker2_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void add_product_button_Click(object sender, EventArgs e)
        {
            //עדכון פרטי המוצר החדשים
            BO.Product p = new BO.Product();
            p.ProductName = name_product.Text;
            p.Category = Enum.Parse<BO.Categories>(category.Text);
            p.Price = (double)price.Value;
            p.CountInStock = (int)count_in_stock.Value;
            //הוספת המוצר
            try
            {
                _bl.IProduct.Create(p);
                MessageBox.Show("המוצר נוסף בהצלחה!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //ריקון השדות
            name_product.Text = string.Empty;
            category.Text = string.Empty;
            price.Value = 0;
            count_in_stock.Value = 0;
        }

        private void delete_product_button_Click(object sender, EventArgs e)
        {
            try
            {
                _bl.IProduct.Delete((int)product_id.Value);
                MessageBox.Show("המוצר נמחק בהצלחה!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //ריקון השדה
            product_id.Value = 100;
        }

        private void update_product_Click(object sender, EventArgs e)
        {
            BO.Product p = new BO.Product();
            p.ProductName = name_prod_update.Text;
            p.Category = Enum.Parse<BO.Categories>(category_prod_update.Text);
            p.Price = (double)price_prod_update.Value;
            p.CountInStock = (int)count_in_stock_prod_update.Value;

            try
            {
                _bl.IProduct.Update(p, (int)id_prod_update.Value);
                MessageBox.Show("המוצר התעדכן בהצלחה!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //ריקון השדות
            id_prod_update.Value = 100;
            name_prod_update.Text = string.Empty;
            category_prod_update.Text = string.Empty;
            price_prod_update.Value = 0;
            count_in_stock_prod_update.Value = 0;
        }
        private void print_products_Click(object sender, EventArgs e)
        {
            try
            {
                List<BO.Product> products = _bl.IProduct.ReadAll();

                //מנקה את המסך
                list_products.Items.Clear();
                //מציד במסך את המוצרים
                list_products.Items.AddRange(products.Select(p => $"מזהה: {p.Id}   שם: {p.ProductName}   מחיר: {p.Price}  " +
                $" קטגוריה: {p.Category}   כמות במלאי: {p.CountInStock}").ToArray());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void add_sale_button_Click_1(object sender, EventArgs e)
        {
            BO.Sale s = new BO.Sale();
            s.ProductId = (int)product_id_add_sale.Value;
            s.CountInSale = (int)count_add_sale.Value;
            s.IsCustClub = club_add_sale.Checked;
            s.SalePrice = (int)price_add_sale.Value;
            s.BeginSale = begin_sale_add_sale.Value;
            s.EndSale = end_sale_add_sale.Value;
            try
            {
                _bl.ISale.Create(s);
                MessageBox.Show("המבצע נוסף בהצלחה!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //ריקון השדות
            product_id_add_sale.Value = 100;
            count_add_sale.Value = 0;
            club_add_sale.Checked = false;
            price_add_sale.Value = 0;
            begin_sale_add_sale.Value = DateTime.Now;
            end_sale_add_sale.Value = DateTime.Now;

        }

        private void delete_sele_button_Click(object sender, EventArgs e)
        {
            try
            {
                _bl.ISale.Delete((int)id_sale_delete.Value);
                MessageBox.Show("המבצע נמחק בהצלחה!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //ריקון השדה
            id_sale_delete.Value = 200;
        }

        private void update_sale_button_Click(object sender, EventArgs e)
        {
            BO.Sale s = new BO.Sale();
            s.ProductId = (int)id_product_update_sale.Value;
            s.CountInSale = (int)count_in_sale_update_sale.Value;
            s.IsCustClub = club_update_sale.Checked;
            s.SalePrice = (int)price_update_sale.Value;
            s.BeginSale = begin_sale_update_sale.Value;
            s.EndSale = end_sale_update_sale.Value;

            try
            {
                _bl.ISale.Update(s, (int)id_sale_update_sale.Value);
                MessageBox.Show("המבצע התעדכן בהצלחה!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //ריקון השדות
            id_sale_update_sale.Value = 200;
            id_product_update_sale.Value = 100;
            count_in_sale_update_sale.Value = 0;
            club_update_sale.Checked = false;
            price_update_sale.Value = 0;
            begin_sale_update_sale.Value = DateTime.Now;
            end_sale_update_sale.Value = DateTime.Now;
        }

        private void print_sales_Click(object sender, EventArgs e)
        {
            try
            {
                List<BO.Sale> sales = _bl.ISale.ReadAll();

                //מנקה את המסך
                list_sales.Items.Clear();
                //מציג במסך את המוצרים
                list_sales.Items.AddRange(sales.Select(s => $"מזהה: {s.Id}   מוצר שבמבצע: {s.ProductId}   מחיר במבצע: {s.SalePrice}  " + "\n" +
                $"כמות במבצע:{s.CountInSale} \n  תחילת המבצע: {s.BeginSale}   סיום המבצע: {s.EndSale}").ToArray());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void tabControl3_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void add_cust_buttton_Click(object sender, EventArgs e)
        {
            BO.Customer c = new BO.Customer();
            c.Id = int.Parse(id_cust_add_cust.Text);
            c.CustName = cust_name_add_cust.Text;
            c.Address = address__add_cust.Text;
            c.Phone = phone_add_cust.Text;

            try
            {
                _bl.ICustomer.Create(c);
                MessageBox.Show("הלקוח נוסף בהצלחה!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //ריקון השדות
            id_cust_add_cust.Text = string.Empty;
            cust_name_add_cust.Text = string.Empty;
            address__add_cust.Text = string.Empty;
            phone_add_cust.Text = string.Empty;
        }

        private void delete_cust_button_Click(object sender, EventArgs e)
        {
            try
            {
                _bl.ICustomer.Delete(int.Parse(id_cust_delete_cust.Text));
                MessageBox.Show("הלקוח נמחק בהצלחה!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //ריקון השדה
            id_cust_delete_cust.Text = string.Empty;

        }
        private void update_cust_button_Click(object sender, EventArgs e)
        {
            BO.Customer c = new BO.Customer();
            c.Id = int.Parse(id_cust_update_cust.Text);
            c.CustName = name_cust_update_cust.Text;
            c.Address = address_cust_update_cust.Text;
            c.Phone = phone_cust_update_cust.Text;

            try
            {
                _bl.ICustomer.Update(c, int.Parse(id_cust_update_cust.Text));
                MessageBox.Show("הלקוח עודכן בהצלחה!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //ריקון השדות
            id_cust_update_cust.Text = string.Empty;
            name_cust_update_cust.Text = string.Empty;
            address_cust_update_cust.Text = string.Empty;
            phone_cust_update_cust.Text = string.Empty;
        }

        private void print_customers_Click(object sender, EventArgs e)
        {
            try
            {
                List<BO.Customer> customers = _bl.ICustomer.ReadAll();
                //מנקה את המסך
                list_customers.Items.Clear();
                //מציג על המסך
                list_customers.Items.AddRange(customers.Select(c => $"מזהה: {c.Id}   שם: {c.CustName}   כתובת: {c.Address}   טלפון: {c.Phone}").ToArray());

            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

        private void search_product_Click(object sender, EventArgs e)
        {
            try
            {
                BO.Product product = _bl.IProduct.Read((int)id_prod_update.Value);
                //מילוי השדות ע"פ המזהה
                name_prod_update.Text = product.ProductName;
                category_prod_update.Text = product.Category.ToString();
                price_prod_update.Value = (int)product.Price;
                count_in_stock_prod_update.Value = (int)product.CountInStock;
            }
            catch (Exception ex)
            {
                id_prod_update.Value = 100;
                MessageBox.Show(ex.Message);
            }
        }

        private void search_sale_Click(object sender, EventArgs e)
        {
            try
            {
                BO.Sale sale = _bl.ISale.Read((int)id_sale_update_sale.Value);
                //מילוי השדות ע"פ המזהה
                id_product_update_sale.Value = sale.ProductId;
                count_in_sale_update_sale.Value = sale.CountInSale;
                club_update_sale.Checked = sale.IsCustClub;
                price_update_sale.Value = (int)sale.SalePrice;
                begin_sale_update_sale.Value = sale.BeginSale;
                end_sale_update_sale.Value = sale.EndSale;
            }
            catch (Exception ex)
            {
                id_sale_update_sale.Value = 200;
                MessageBox.Show(ex.Message);
            }
        }

        private void search_cust_Click(object sender, EventArgs e)
        {
            try
            {
                BO.Customer customer = _bl.ICustomer.Read(int.Parse(id_cust_update_cust.Text));
                //מילוי השדות ע"פ המזהה
                name_cust_update_cust.Text = customer.CustName;
                address_cust_update_cust.Text = customer.Address;
                phone_cust_update_cust.Text = customer.Phone;
            }
            catch (Exception ex)
            {
                id_cust_update_cust.Text = string.Empty;
                MessageBox.Show(ex.Message);
            }
        }
    }
}
