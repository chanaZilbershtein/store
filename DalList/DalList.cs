
using DalApi;
using System.Reflection.Metadata.Ecma335;

namespace Dal;

internal sealed class DalList: IDal
{
    private DalList() { }   
    public static DalList? Instance { get { return new DalList(); } }
    public ICustomer Customer => new CustomersImplementation();
    public IProduct Product => new ProductImplementation();
    public ISale Sale => new SaleImplementation();

}
