
namespace BlApi;

public interface ICustomer
{
    public int Create(BO.Customer item);
    public BO.Customer? Read(int id);
    public List<BO.Customer?> ReadAll(Func<BO.Customer, bool?> filter = null);
    public void Update(BO.Customer item, int idCust);
    public void Delete(int id);
    public bool isCustomerExist(int id);
}
