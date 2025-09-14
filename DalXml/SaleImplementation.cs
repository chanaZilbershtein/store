
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using DalApi;
using DO;

namespace Dal;

internal class SaleImplementation : ISale
{
    private const string ARRAYOFSALE = "ArrayOfSale";
    private const string SALE = "Sale";
    private const string ID = "Id";
    private const string PRODUCTID = "ProductId";
    private const string COUNTINSALE = "CountInSale";
    private const string SALEPRICE = "SalePrice";
    private const string ISCUSTCLUB = "IsCustClub";
    private const string BEGINSALE = "BeginSale";
    private const string ENDSALE = "EndSale";

    public const string FILE_SALE = @"..\..\..\..\xml\sales.xml";
    //xml-טעינת הקובץ של ה
    XElement mySale = XElement.Load(FILE_SALE);
    public int Create(Sale item)
    {
        //יצירת sale חדש
        Sale s = item with { Id = Config.saleId };
        // xml- לקובץ ה sale-הוספת אלמנטים של תכונות ה
        XElement sale = new XElement(SALE,
            new XElement(ID, s.Id),
            new XElement(PRODUCTID, s.ProductId),
            new XElement(COUNTINSALE, s.CountInSale),
            new XElement(SALEPRICE, s.SalePrice),
            new XElement(ISCUSTCLUB, s.IsCustClub),
            new XElement(BEGINSALE, s.BeginSale),
           new XElement(ENDSALE, s.EndSale)
         );

        //לקובץ sale-הוספת ה
        mySale.Add(sale);
        //שמירה בקובץ
        mySale.Save(FILE_SALE);
        return s.Id;
    }
    public void Delete(int id)
    {
        //xml שליפת האוביקט מה
        mySale.Elements();
        //זריקת שגיאה במקרה שהמזהה מבצע לא קיים במערכת
        if (mySale.Descendants(SALE).FirstOrDefault(s => int.Parse((string)s.Element(ID)) == id) == null)
            throw new DalNotExist("המבצע לא קיים!!");
        //מחיקת המבצע קובץ
        mySale.Descendants(SALE).Where(s => int.Parse((string)s.Element(ID)) == id).Remove();
        //שמירת השינויים לקובץ
        mySale.Save(FILE_SALE);
    }

    public Sale? Read(int id)
    {
        //זריקת שגיאה במקרה שהמזהה מבצע לא קיים במערכת
        if (mySale.Descendants(SALE).FirstOrDefault(s => int.Parse((string)s.Element(ID)) == id) == null)
            throw new DalNotExist("המבצע לא קיים!!");
        Sale? sale = (Sale)mySale.Descendants(SALE).Where(s => int.Parse((string)s.Element(ID)) == id).Select(s => new Sale()
        {
            Id = int.Parse(s.Element(ID).Value),
            ProductId = int.Parse(s.Element(PRODUCTID).Value),
            CountInSale = int.Parse(s.Element(COUNTINSALE).Value),
            SalePrice = int.Parse(s.Element(SALEPRICE).Value),
            IsCustClub = bool.Parse(s.Element(ISCUSTCLUB).Value),
            BeginSale = DateTime.Parse(s.Element(BEGINSALE).Value),
            EndSale = DateTime.Parse(s.Element(ENDSALE).Value)
        }).FirstOrDefault();
        return sale;
    }
    public List<Sale?> ReadAll(Func<Sale, bool?> filter = null)
    {
        List<Sale?> sales = mySale.Elements(SALE).Select(s => new Sale()
        {
            Id = int.Parse(s.Element(ID).Value),
            ProductId = int.Parse(s.Element(PRODUCTID).Value),
            CountInSale = int.Parse(s.Element(COUNTINSALE).Value),
            SalePrice = int.Parse(s.Element(SALEPRICE).Value),
            IsCustClub = bool.Parse(s.Element(ISCUSTCLUB).Value),
            BeginSale = DateTime.Parse(s.Element(BEGINSALE).Value),
            EndSale = DateTime.Parse(s.Element(ENDSALE).Value)
        }).ToList();

        return sales;
    }

    public void Update(Sale item, int idSale)
    {
        Delete(idSale);
        mySale.Add(new XElement(SALE,
                      new XElement(ID, idSale),
                      new XElement(PRODUCTID, item.ProductId),
                      new XElement(COUNTINSALE, item.CountInSale),
                      new XElement(SALEPRICE, item.SalePrice),
                      new XElement(ISCUSTCLUB, item.IsCustClub),
                      new XElement(BEGINSALE, item.BeginSale),
                      new XElement(ENDSALE, item.EndSale)));
        mySale.Save(FILE_SALE);
    }
}

