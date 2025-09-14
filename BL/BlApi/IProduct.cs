using BO;

namespace BlApi;

public interface IProduct
{
    public int Create(BO.Product item);
    public BO.Product? Read(int id);
    public List<BO.Product?> ReadAll(Func<BO.Product, bool?> filter = null);
    public void Update(BO.Product item, int idProd);
    public void Delete(int id);
    public List<SaleInProduct> SalesInValidity(int id, bool isPrefer);
}
