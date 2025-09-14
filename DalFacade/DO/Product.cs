namespace DO;
/// <summary>
/// Product - מחלקת מוצר
/// </summary>
/// <param name="Id">ברקוד</param>
/// <param name="ProductName">שם המוצר</param>
/// <param name="Category">קטגוריה</param>
/// <param name="Price">מחיר</param>
/// <param name="CountInStock">כמות במלאי</param>
public record Product
    (int Id, string ProductName, Categories? Category, double Price, int? CountInStock)
{
    public Product() : this(0, "", Categories.ילדים, 0, 0) { }  
}
