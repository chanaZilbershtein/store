

namespace DO;
/// <summary>
/// Sale - מחלקת מבצע
/// </summary>
/// <param name="Id">מםפר מזהה ייחודי</param>
/// <param name="ProductId">מספר מזהה של מוצר</param>
/// <param name="CountInSale">כמות המוצרים לקבלת המבצע</param>
/// <param name="SalePrice">מחיר מבצע</param>
/// <param name="IsCustClub">האם המבצע רק ללקוחות שבמועדון</param>
/// <param name="BeginSale">תאריך תחילת מבצע</param>
/// <param name="EndSale">תאריך סיום המבצע</param>
public record Sale
    (int Id, int ProductId, int CountInSale, double SalePrice, bool IsCustClub, DateTime BeginSale,
    DateTime EndSale)

{
    public Sale() : this(0, 0, 0, 0, false, DateTime.Now, DateTime.Now) { }
}
