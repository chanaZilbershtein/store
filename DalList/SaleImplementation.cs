namespace Dal;
using DO;
using DalApi;
using System.Reflection;
using Tools;

internal class SaleImplementation : ISale
{
    private string _nameProject = MethodBase.GetCurrentMethod().DeclaringType.FullName;
    public int Create(Sale item)
    {
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "start creat sale");
        Sale s = item with { Id = DataSourse.Config.saleId };
        try
        {
            //אם המוצר קיים-הוספה
            DataSourse.SaleS.Add(s);
            LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "finish creat sale");
            return s.Id;
        }
        //אם המוצר לא קיים לא ניתן לעשות עליו מבצע
        catch (Exception e)
        {
            throw e;
        }
    }
    public Sale? Read(int id)
    {
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "start read sale");
        var sale = DataSourse.SaleS.FirstOrDefault(s => s.Id == id);
        //אם לא נמצא המבצע המבוקש
        if (sale == null)
        {
            LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "failed,  sale isn't exists!!!");
            throw new DalNotExist("sale isn't exists!!!");
        }
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "finish read sale");
        return sale;
    }
    public List<Sale> ReadAll(Func<Sale, bool?> filter = null)
    {
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "start readAll sale");
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "finish readAll sale");
        return new List<Sale>(DataSourse.SaleS);
    }
    public void Delete(int id)
    {
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "start delete sale");
        DataSourse.SaleS.Remove(Read(id));
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "finish delete sale");
    }
    public void Update(Sale item, int idSale)
    {
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "start updete sale");
        Delete(idSale);
        DataSourse.SaleS.Add(item with { Id = idSale });
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "finish updete sale");
    }

}
