
namespace Dal;
using DO;
using DalApi;
using System.Reflection;
using Tools;

internal class ProductImplementation : IProduct
{
    private string _nameProject = MethodBase.GetCurrentMethod().DeclaringType.FullName;
    public int Create(Product item)
    {
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "start create product");
        //בדיקה האם כבר קיים כזה משתמש
        var prod = DataSourse.ProductS.FirstOrDefault(p => p.ProductName == item.ProductName);
        if (prod != null)
        {
            LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "failed, product is exists!!");
            throw new DalIsExist("product is exists!!!");
        }
        //במקרה שלא מצא-ניתן להכניס את המוצר החדש
        
        Product p = item with { Id = DataSourse.Config.productId };
        DataSourse.ProductS.Add(p);
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "finish create product");
        return p.Id;
    }
    public Product? Read(int id)
    {
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "start read product");
        var prod = DataSourse.ProductS.FirstOrDefault(p => p.Id == id);
        //אם לא נמצא הלקוח המבוקש
        if (prod == null)
        {
            LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "failed, product isn't exists");
            throw new DalNotExist("product isn't exists!!!");
        }
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "finish read product");
        return prod;
    }
    public List<Product> ReadAll(Func<Product, bool?> filter = null)
    {
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "start readAll product");
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "finish readAll product");
        return new List<Product>(DataSourse.ProductS);
    }
    public void Delete(int id)
    {
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "start delete product");
        DataSourse.ProductS.Remove(Read(id));
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "finish delete product");
    }
    public void Update(Product item, int idProd)
    {
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "start updete product");
        Delete(idProd);
        DataSourse.ProductS.Add(item with { Id = idProd });
        LogManager.writeToLog(_nameProject, MethodBase.GetCurrentMethod().Name, "finish updete product");
    }
}
