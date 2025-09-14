
using BlApi;

namespace BlImplementation;

public class Bl : IBl
{
    public ICustomer ICustomer => new CustomersImplementation();

    public IProduct IProduct => new ProductImplementation();

    public ISale ISale =>  new SaleImplementation();

    public IOrder IOrder =>  new OrderImplementation();
}
