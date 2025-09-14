
namespace BlApi;

public interface ISale
{
    public int Create(BO.Sale item);
    public BO.Sale? Read(int id);
    public List<BO.Sale?> ReadAll(Func<BO.Sale, bool?> filter = null);
    public void Update(BO.Sale item,int idSale);
    public void Delete(int id);
}
