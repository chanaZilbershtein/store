
namespace DO;
/// <summary>
/// Customer-מחלקת לקוח  
/// </summary>
/// <param name="Id">תעודת זהות</param>
/// <param name="CustName">שם הלקוח</param>
/// <param name="Address">כתובת הלקוח</param>
/// <param name="Phone">טלפון</param>
public record Customer
    (int Id, string CustName, string? Address, string? Phone)
{
    public Customer() : this(0, "", "", "") { }
}
