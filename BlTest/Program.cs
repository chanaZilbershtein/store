using BO;
using DalTest;
using System;

namespace BlTest
{
    class Program
    {
        public static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        //פונקציה המדפיסה את כל הפרטים של המוצרים שבהזמנה
        public static void printProducts(List<ProductInOrder> productInOrder)
        {
            foreach (var p in productInOrder)
            {
                Console.WriteLine($"name:{p.NameProdduct}  price:{p.FinalPriceProduct}  count:{p.CountInOrder}");
            }
        }
        //הוספת לקוח חדש
        public static void createCustomer()
        {
            Console.WriteLine("insert ID");
            int Id = int.Parse(Console.ReadLine());
            Console.WriteLine("insert CustName");
            string CustName = Console.ReadLine();
            Console.WriteLine("insert Address");
            string Address = Console.ReadLine();
            Console.WriteLine("insert Phone");
            string Phone = Console.ReadLine();
            BO.Customer cust = new BO.Customer() { Id = Id, CustName = CustName, Address = Address, Phone = Phone };
            try
            {
                s_bl.ICustomer.Create(cust);
                Console.WriteLine("wellcome to the store!!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                createCustomer();
            }
        }

        static void Main(string[] args)
        {
            //Initialization.Initialize(); //xml-לאתחול הנתונים בקובץ ה
            int press1, press2;
            List<SaleInProduct> sales = new List<SaleInProduct>();
            do
            {
                Order order = new Order();
                //קליטת מזהה המשתמש מהלקוח
                Console.WriteLine("insert Id (for customer) ");
                int id = int.Parse(Console.ReadLine()); //לטפל בהכנה של מזהה לא קיים בלקוחות שלא יקרוס-כלומר או יציע להוסיף או שיכתוב שלא טוב-זריקת שגיאה
                //order.IsPreferred = s_bl.ICustomer.isCustomerExist(id);
                bool IsCustomerExists = s_bl.ICustomer.isCustomerExist(id);
                if (!IsCustomerExists)
                { //בודק שקיים כזה לקוח
                    Console.WriteLine("to add customer press 1 | to order press 0");
                    //אם לקוח חדש רוצה להירשם למערכת
                    int answer = int.Parse(Console.ReadLine());
                    if (answer == 1)
                        createCustomer();
                }
                do
                {
                    //קליטת מזהה מוצר מהלקוח
                    Console.WriteLine("insert id of product");
                    int idProduct = int.Parse(Console.ReadLine());
                    //קליטת כמות מוצר מהלקוח
                    Console.WriteLine("insert count");
                    int count = int.Parse(Console.ReadLine());
                    try
                    {
                        sales = s_bl.IOrder.AddProductToOrder(order, idProduct, count, IsCustomerExists);
                    }
                    catch (BlNotEnughInStock ex)
                    { 
                        Console.WriteLine(ex.Message);
                    }
                    catch (Exception ex) { Console.WriteLine(ex.Message); }
                    Console.WriteLine(string.Join("\n", sales));
                    Console.WriteLine("FinalPriceOrder: " + order.FinalPriceOrder);
                    Console.WriteLine("more product press 1 | finish press 0");
                    press1 = int.Parse(Console.ReadLine());
                } while (press1 == 1);
                s_bl.IOrder.CalcTotalPrice(order);
                Console.WriteLine($"total price: {order.FinalPriceOrder}");
                printProducts(order.ProductInOrder);
                Console.WriteLine("Thank you for shopping with us :)\n");
                Console.WriteLine("more order press 1 | finish press 0");
                press2 = int.Parse(Console.ReadLine());
            } while (press2 == 1);
        }
    }
}
