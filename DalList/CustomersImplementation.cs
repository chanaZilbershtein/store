namespace Dal;
using DO;
using DalApi;
using Tools;
using System.Reflection;
using System.Data.Common;

internal class CustomersImplementation : ICustomer
{
    private string _nameProject = MethodBase.GetCurrentMethod().DeclaringType.FullName;
    public int Create(Customer item)
    {
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "start create customer");
        //בדיקה האם כבר קיים כזה משתמש
        var cust = DataSourse.CustomerS.FirstOrDefault(c => c.Id == item.Id);
        if (cust != null)
        {
            LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "failed, customer is exists!!");
            throw new DalIsExist("customer is exists!!!");
        }
        //במקרה שלא מצא-ניתן להכניס את הלקוח החדש
        DataSourse.CustomerS.Add(item);
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "finish create customer");
        return item.Id;
    }
    public Customer? Read(int id)
    {
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "start read customer");
        var cust = DataSourse.CustomerS.FirstOrDefault(c => c.Id == id);
        //אם לא נמצא הלקוח המבוקש
        if (cust == null)
        {
            LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "faild, customer isn't exists!!");
            throw new DalNotExist("customer isn't exists!!!");
        }
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "finish read customer");
        return cust;
    }
    public Customer? Read(Func<Customer, bool> filter)
    {
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "start read customer");
        Customer? cust = DataSourse.CustomerS.FirstOrDefault(filter);
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "finish read customer");
        return cust ?? throw new DalNotExist("customer isn't exists!!!");

    }
    public List<Customer> ReadAll(Func<Customer, bool?> filter = null)
    {
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "start readAll customer");
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "finish readAll customer");
        return new List<Customer?>(DataSourse.CustomerS);
    }
    public void Delete(int id)
    {
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "start delete customer");
        DataSourse.CustomerS.Remove(Read(id));
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "finish delete customer");
    }
    public void Update(Customer item ,int idCust)
    {
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "start update customer");
        Delete(idCust);
        DataSourse.CustomerS.Add(item with { Id = idCust });
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "finish update customer");
    }
}
