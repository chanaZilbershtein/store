using BlApi;
using BO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace UI
{
    public partial class Order : Form
    {
        private BlApi.IBl _bl = BlApi.Factory.Get();
        private bool isClub;
        private string name;
        BO.Order order = new BO.Order();

        public Order(bool isClub, string? name)
        {
            InitializeComponent();
            this.isClub = isClub;
            this.name = name ?? null;
            if (name != null) { custName.Text = name; }
        }

        private void Order_Load(object sender, EventArgs e)
        {

        }

        private void add_product_Click(object sender, EventArgs e)
        {
            if (productId.Text != string.Empty)
                printList();
            productId.Text = string.Empty;
            productCount.Text = string.Empty;
        }

        private void endOrder_Click(object sender, EventArgs e)
        {
            if (productId.Text != string.Empty)
                printList();
            //הדפסת המחיר הסופי להזמנה לפני סגירת הזמנה
            MessageBox.Show($":המחיר הסופי לתשלום  {order.FinalPriceOrder} \n תודה שקניתם אצלינו!!");
            //מחכה קצת זמן לםני סגירת החלונית
            Thread.Sleep(2000);
            Close();
        }

        //פונצקיה המחשבת ומדפיסה את המוצר החדש שנוסף להזמנה
        private void printList()
        {

            //מפעיל את הפונקציה של הוספת מוצר להזמנה
            try
            {
                List<SaleInProduct> sales = new List<SaleInProduct>();
                sales = _bl.IOrder.AddProductToOrder(order, int.Parse(productId.Text), int.Parse(productCount.Text), isClub);
                //מראה על המסך את הסיכום של ההזמנה עד עכשיו
                productList.Items.Clear();
                productList.Items.AddRange(order.ProductInOrder.Select(o => $"שם מוצר: {o.NameProdduct}   כמות: {o.CountInOrder}  " +
                $" מחיר: {o.FinalPriceProduct}").ToArray());
                productList.Items.Add(":המבצעים שלנו על המוצר");
                productList.Items.AddRange(sales.Select(s => $"מזהה מבצע: {s.IdSale}   כמות: {s.CountSale}  " +
                $" מחיר: {s.Price}").ToArray());
            }

            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        private void productList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
