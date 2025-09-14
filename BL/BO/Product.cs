
namespace BO;

public class Product
{
    public int Id { get; init; } 
    public string ProductName { get; set; }
    public Categories? Category { get; set; }
    public double Price { get; set; }
    public int? CountInStock { get; set; }
    public List<SaleInProduct> SaleInProduct { get; set; }

}
