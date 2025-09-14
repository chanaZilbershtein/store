
using System;

namespace BO;

public class Sale
{
    public int Id { get; init; }
    public int ProductId { get; set; }
    public int CountInSale { get; set; }
    public double SalePrice { get; set; }
    public bool IsCustClub { get; set; }
    public DateTime BeginSale { get; set; }
    public DateTime EndSale { get; set; }
}
