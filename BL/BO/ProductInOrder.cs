
namespace BO;

public class ProductInOrder
{
    public int IdProdduct { get; init; }
    public string NameProdduct { get; set; }
    public double BasicPrice { get; set; }
    public int CountInOrder { get; set; }
    public List<BO.SaleInProduct> SaleThisProduct { get; set; }
    public double FinalPriceProduct { get; set; }
}
