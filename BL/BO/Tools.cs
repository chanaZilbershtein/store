
namespace BO;
using DalApi;
using System.Reflection;
using System.Text;




internal static class Tools
{
    //BO-ל DO המרה בשביל אוביקט לקוח מסוג 
    public static BO.Customer ConvertCustomerToBO(this DO.Customer cust)
    {
        BO.Customer c = new BO.Customer() { Id = cust.Id, CustName = cust.CustName, Address = cust.Address, Phone = cust.Phone };
        return c;
    }
    //DO-ל BO המרה בשביל אוביקט לקוח מסוג 
    public static DO.Customer ConvertCustomerToDO(this BO.Customer cust)
    {
        DO.Customer c = new DO.Customer() { Id = cust.Id, CustName = cust.CustName, Address = cust.Address, Phone = cust.Phone };
        return c;
    }
    //BO-ל DO המרה בשביל אוביקט מוצר מסוג 
    public static BO.Product ConvertProductToBO(this DO.Product pro)
    {
        BO.Product p = new BO.Product() { Id = pro.Id, ProductName = pro.ProductName, Category = (BO.Categories)pro.Category, Price = pro.Price, CountInStock = pro.CountInStock };
        return p;
    }
    //DO-ל BO המרה בשביל אוביקט מוצר מסוג 
    public static DO.Product ConvertProductToDO(this BO.Product pro)
    {
        DO.Product p = new DO.Product()
        {
            Id = 0,
            ProductName = pro.ProductName,
            Category = (DO.Categories)pro.Category,
            Price = pro.Price,
            CountInStock = pro.CountInStock
        };
        return p;
    }
    //BO-ל DO המרה בשביל אוביקט מבצע מסוג 
    public static BO.Sale ConvertSaleToBO(this DO.Sale sale)
    {
        BO.Sale s = new BO.Sale()
        {
            Id = sale.Id,
            ProductId = sale.ProductId,
            CountInSale = sale.CountInSale,
            SalePrice = sale.SalePrice,
            IsCustClub = sale.IsCustClub,
            BeginSale = sale.BeginSale,
            EndSale = sale.EndSale
        };
        return s;
    }
    //DO-ל BO המרה בשביל אוביקט מבצע מסוג 
    public static DO.Sale ConvertSaleToDO(this BO.Sale sale)
    {
        DO.Sale s = new DO.Sale()
        {
            Id = 0,
            ProductId = sale.ProductId,
            CountInSale = sale.CountInSale,
            SalePrice = sale.SalePrice,
            IsCustClub = sale.IsCustClub,
            BeginSale = sale.BeginSale,
            EndSale = sale.EndSale
        };
        return s;
    }

    //פונקצית העמסה של טו-סטרינג שמחזירה את מידע על האוביקט בזמן ריצה
    public static string ToStringProperty<T>(this T obj)
    {
        StringBuilder str = new StringBuilder();

        Type t = obj.GetType();
        foreach (PropertyInfo item in t.GetProperties())
        {
            str.AppendLine($"itemName: {item.Name}+ itemValue: {item.GetValue(obj)}");
        }

        return str.ToString();
    }

}
