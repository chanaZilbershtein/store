
namespace Dal;
using DO;
/// <summary>
/// בסיס נתונים
/// </summary>
internal static class DataSourse
{
    /// <summary>
    /// רשימות של הפניות לישיות
    /// </summary>
    internal static List<Product?> ProductS = new List<Product?>();
    internal static List<Sale?> SaleS = new List<Sale?>();
    internal static List<Customer?> CustomerS = new List<Customer?>();


    internal static class Config
    {
        internal const int productMInId = 100;
        internal const int saleMInId = 200;
        private static int productindex = productMInId;
        private static int saleindex = saleMInId;
        public static int productId
        {
            get { return productindex++; }
        }

        public static int saleId
        {
            get { return saleindex++; }
        }
    }
}