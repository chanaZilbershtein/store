
using BO;
using DalApi;

namespace BlImplementation;

internal class CustomersImplementation : BlApi.ICustomer
{
    private DalApi.IDal _dal = DalApi.Factory.Get;
    public int Create(BO.Customer item)
    {
        try
        {
            return _dal.Customer.Create(item.ConvertCustomerToDO());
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
            _dal.Customer.Delete(id);
        }
        catch (Exception e)
        {
            throw e;
        }
    }
    public BO.Customer? Read(int id)
    {
        try
        {
            return _dal.Customer.Read(id).ConvertCustomerToBO();
        }
        catch (Exception e)
        {
            throw e;
        }
    }
    public List<BO.Customer?> ReadAll(Func<BO.Customer, bool?> filter = null)
    {
        try
        {
            return _dal.Customer.ReadAll(c => filter(c.ConvertCustomerToBO())).Select(c => c.ConvertCustomerToBO()).ToList();
        }
        catch (Exception e)
        {
            throw e;
        }
    }
    public void Update(BO.Customer item, int idCust)
    {
        try
        {
            _dal.Customer.Update(item.ConvertCustomerToDO(), idCust);
        }
        catch (Exception e)
        {
            throw e;
        }
    }
    public bool isCustomerExist(int id )
    {
        try
        {
            //לא קיים id הפונקציה זורקת שגיאה אם 
            //delegate לשלוח
            _dal.Customer.Read(id);
            return true;
        }
        catch (Exception e)
        {
            return false;//throw new BlDoesNotExistException("customer isn't exist");
        };
    }
}
