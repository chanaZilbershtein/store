

using DalApi;
using System.Diagnostics;

namespace Dal;

internal sealed class DalXml : IDal
{
    
    public static readonly DalXml instance = new DalXml();
    public static DalXml Instance => instance;
    private DalXml() { }
    public ICustomer Customer => new CustomerImplementation();
    public IProduct Product => new ProductImplementation();
    public ISale Sale => new SaleImplementation();

}
