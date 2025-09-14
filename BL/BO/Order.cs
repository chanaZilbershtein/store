
using System.Collections.Generic;

namespace BO;
/// <summary>
/// <param name="IsPreferred">מועדון</param>
/// <param name="ProductInOrder">רשימת המוצרים בהזמנה</param>
/// <param name="FinalPriceOrder">מחיר סופי לתשלום</param>
/// </summary>
public class Order
{
    public bool IsPreferred { get; set; }
    public List<BO.ProductInOrder> ProductInOrder { get; set; }
    public double FinalPriceOrder { get; set; }

    public Order()
    {
        IsPreferred = false;
        ProductInOrder = new List<ProductInOrder>();
        FinalPriceOrder = 0;
    }
}
