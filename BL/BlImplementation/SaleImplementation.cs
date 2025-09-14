

using BO;

namespace BlImplementation;

internal class SaleImplementation : BlApi.ISale
{
    private DalApi.IDal _dal = DalApi.Factory.Get;
    public int Create(Sale item)
    {
        try
        {
            return _dal.Sale.Create(item.ConvertSaleToDO());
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
            _dal.Sale.Delete(id);
        }
        catch (Exception e)
        {
            throw e;
        }
    }
    public BO.Sale? Read(int id)
    {
        try
        {
            return _dal.Sale.Read(id).ConvertSaleToBO();
        }
        catch (Exception e)
        {
            throw e;
        }
    }
    public List<Sale?> ReadAll(Func<Sale, bool?> filter = null)
    {
        try
        {
            return _dal.Sale.ReadAll(s => filter(s.ConvertSaleToBO())).Select(s => s.ConvertSaleToBO()).ToList();
        }
        catch (Exception e)
        {
            throw e;
        }

    }
    public void Update(Sale item, int idSale)
    {
        try
        {
            _dal.Sale.Update(item.ConvertSaleToDO(), idSale);
        }
        catch (Exception e)
        {
            throw e;
        }
    }
}
