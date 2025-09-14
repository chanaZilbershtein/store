

using DalApi;
using DO;
using System.Reflection;
using System.Xml.Serialization;

namespace Dal;

internal class CustomerImplementation : ICustomer
{
    XmlSerializer serializer = new XmlSerializer(typeof(List<DO.Customer>));
    public const string FILE_CUSTOMER = @"..\..\..\..\xml\customers.xml";//"../xml/customers.xml";
    List<DO.Customer> customer;
    public int Create(Customer item)
    {
        //xml שליפת הנתונים מקובץ 
        customer = Tools<DO.Customer>.DeserializeList(serializer,FILE_CUSTOMER);
        //בדיקה האם כבר קיים כזה משתמש
        var cust = customer.FirstOrDefault(c => c.Id == item.Id);
        if (cust != null)
        {
            throw new DalIsExist("customer is exists!!!");
        }
        //במקרה שלא מצא-ניתן להכניס את הלקוח החדש
        customer.Add(item);
        //xml שמירת הנתונים המעודכנים בקובץ 
        Tools<DO.Customer>.SerializeList(serializer, FILE_CUSTOMER, customer);
        return item.Id;
    }

    public void Delete(int id)
    {
        customer = Tools<DO.Customer>.DeserializeList(serializer, FILE_CUSTOMER);
        DO.Customer cust = Read(id);
        customer.Remove(cust);
        Tools<DO.Customer>.SerializeList(serializer, FILE_CUSTOMER, customer);
    }

    public Customer? Read(int id)
    {
        customer = Tools<DO.Customer>.DeserializeList(serializer, FILE_CUSTOMER);
        var cust = customer.FirstOrDefault(c => c.Id == id);
        //אם לא נמצא הלקוח המבוקש
        if (cust == null)
        {
            throw new DalNotExist("customer isn't exists!!!");
        }
        return cust;
    }

    public List<Customer?> ReadAll(Func<Customer, bool?> filter = null)
    {
        customer = Tools<DO.Customer>.DeserializeList(serializer, FILE_CUSTOMER);
        return new List<Customer?>(customer);
    }

    public void Update(Customer item, int idCust)
    {
        customer = Tools<DO.Customer>.DeserializeList(serializer, FILE_CUSTOMER);
        Delete(idCust);
        customer.Add(item with { Id = idCust });
        Tools<DO.Customer>.SerializeList(serializer, FILE_CUSTOMER, customer);
    }
}
