using DalApi;
using DO;
using System.Xml.Serialization;

namespace Dal;

internal class ProductImplementation : IProduct
{
    XmlSerializer serializer = new XmlSerializer(typeof(List<DO.Product>));
    public const string FILE_PRODUCT = @"..\..\..\..\xml\products.xml";
    List<DO.Product> products;
    public int Create(Product item)
    {
        products = Tools<DO.Product>.DeserializeList(serializer, FILE_PRODUCT);
        var prod = products.FirstOrDefault(p => p.ProductName == item.ProductName);
        if (prod != null)
        {
            throw new DalIsExist("product is exists!!!");
        }
        Product p = item with { Id = Config.productId };
        products.Add(p);
        Tools<DO.Product>.SerializeList(serializer, FILE_PRODUCT, products);
        return p.Id;
    }

    public void Delete(int id)
    {
        products = Tools<DO.Product>.DeserializeList(serializer, FILE_PRODUCT);
        Product p = Read(id);
        products.Remove(p);
        Tools<DO.Product>.SerializeList(serializer, FILE_PRODUCT, products);
    }

    public Product? Read(int id)
    {
        products = Tools<DO.Product>.DeserializeList(serializer, FILE_PRODUCT);
        var prod = products.FirstOrDefault(p => p.Id == id);
        if (prod == null)
        { 
            throw new DalNotExist("product isn't exists!!!");
        }
        return prod;
    }

    public List<Product?> ReadAll(Func<Product, bool?> filter = null)
    {
        products = Tools<DO.Product>.DeserializeList(serializer, FILE_PRODUCT);
        return new List<Product>(products);
    }

    public void Update(Product item, int idProd)
    {
        products = Tools<DO.Product>.DeserializeList(serializer, FILE_PRODUCT);
        Delete(idProd);
        products.Add(item with { Id = idProd });
        Tools<DO.Product>.SerializeList(serializer, FILE_PRODUCT, products);
    }
}
