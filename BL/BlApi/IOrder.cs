
namespace BlApi;

public interface IOrder
{
    public List<BO.SaleInProduct> AddProductToOrder(BO.Order order, int id, int count,bool IsCustomerExists);
    public void CalcTotalPriceForProduct(BO.ProductInOrder product);
    public void CalcTotalPrice(BO.Order order);
    public void DoOrder(BO.Order order);
    public void SearchSaleForProduct(BO.ProductInOrder ProductInOrder, bool IsCustomerExists);

}
