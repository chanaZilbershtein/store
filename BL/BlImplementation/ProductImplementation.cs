using BO;
using System.Linq;

namespace BlImplementation;

internal class ProductImplementation : BlApi.IProduct
{
    private DalApi.IDal _dal = DalApi.Factory.Get;
    public int Create(Product item)
    {
        try
        {
            return _dal.Product.Create(item.ConvertProductToDO());
        }
        catch (Exception e)
        {
            throw e;
        }

    }
    public Product? Read(int id)
    {
        try
        {
            return _dal.Product.Read(id).ConvertProductToBO();
        }
        catch (Exception e)
        {
            throw e;
        }
    }
    public List<Product?> ReadAll(Func<Product, bool?> filter = null)
    {

        try
        {
            return _dal.Product.ReadAll(prod => filter(prod.ConvertProductToBO())).Select(p => p.ConvertProductToBO()).ToList();
        }
        catch (Exception e)
        {
            throw e;
        }
    }
    public void Update(Product item, int idProd)
    {
        try
        {
            _dal.Product.Update(item.ConvertProductToDO(), idProd);
        }
        catch (Exception e)
        {
            throw e;
        }
    }
    public void Delete(int id)
    {
        try
        {
            _dal.Product.Delete(id);
        }
        catch (Exception e)
        {
            throw e;
        }

    }
    public List<SaleInProduct> SalesInValidity(int id, bool isPrefer)
    {
        try
        {
            return _dal.Sale.ReadAll(s => s.Id == id && s.IsCustClub == isPrefer && s.BeginSale <= DateTime.Now && s.EndSale >= DateTime.Now)
                .Select(s => new SaleInProduct(s.Id, s.CountInSale, s.SalePrice, s.IsCustClub)).ToList();
        }
        catch (Exception e)
        {
            throw e;
        }

    }
}
