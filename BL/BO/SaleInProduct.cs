
namespace BO;

public class SaleInProduct
{
    public int IdSale { get; init; }
    public int CountSale { get; set; }
    public double Price { get; set; }
    public bool? IsAllCustomers { get; set; }

    public SaleInProduct(int IdSale, int CountSale, double Price, bool IsAllCustomers)
    {
        this.IdSale = IdSale;
        this.CountSale = CountSale;
        this.Price = Price; 
        this.IsAllCustomers = IsAllCustomers;
    }
}
