namespace DalTest;
using DalApi;
using DO;


public static class Initialization
{
    private static IDal? s_dal;

    private static List<int> productCodes = new List<int>() { };

    private static void createCustomer()
    {
        s_dal.Customer.Create(new Customer(215110669, "chani", "mesilat yossef 46", "0583245620"));
        s_dal.Customer.Create(new Customer(328306904, "pnina", "kzhot hchoshen 3", "0548583569"));
        s_dal.Customer.Create(new Customer(031674658, "tzipi", null, "0548424097"));
        s_dal.Customer.Create(new Customer(546987123, "chaim", "Rashbi", null));
    }
    private static void createProduct()
    {
        productCodes.Add(s_dal.Product.Create(new Product(100, "אלי לומד להזהר", Categories.ילדים, 15, 50)));
        productCodes.Add(s_dal.Product.Create(new Product(100, "חלונות אור", Categories.נוער, 40, 10)));
        productCodes.Add(s_dal.Product.Create(new Product(100, "איסתרק", Categories.מבוגרים, 60, 45)));
        productCodes.Add(s_dal.Product.Create(new Product(100, "חומש בראשית", Categories.קודש, 20, 100)));
        productCodes.Add(s_dal.Product.Create(new Product(100, "שמך לא שכחנו", Categories.ביולוגיה, 60.9, 25)));
    }
    private static void createSAle()
    {
        s_dal.Sale.Create(new Sale(200, productCodes[0], 2, 100, true, new DateTime(2024, 01, 05), new DateTime(2024, 11, 12)));
        s_dal.Sale.Create(new Sale(200, productCodes[1], 3, 50, false, new DateTime(2024, 01, 12), new DateTime(2024, 06, 11)));
        s_dal.Sale.Create(new Sale(200, productCodes[2], 4, 200, false, new DateTime(2024, 10, 15), new DateTime(2025, 01, 01)));
        s_dal.Sale.Create(new Sale(200, productCodes[3], 3, 75, true, new DateTime(2024, 01, 15), new DateTime(2024, 02, 11)));
    }

    public static void Initialize()
    {
        s_dal = DalApi.Factory.Get;

        createCustomer();
        createProduct();
        createSAle();
    }
}
