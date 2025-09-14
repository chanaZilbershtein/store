

using BlApi;
using BO;
using DalApi;
using System.Data.Common;
using System.Diagnostics;

namespace BlImplementation;

internal class OrderImplementation : BlApi.IOrder
{
    private DalApi.IDal _dal = DalApi.Factory.Get;
    public List<SaleInProduct?> AddProductToOrder(Order order, int id, int count, bool IsCustomerExists)
    {
        ProductInOrder prod = null;
        int c = 0;
        prod = order.ProductInOrder.FirstOrDefault(p => p.IdProdduct == id);
        if (prod == null)
        {
            try
            {
                DO.Product p = _dal.Product.Read(id);
                if (count > p.CountInStock)
                    throw new BlNotEnughInStock($"במלאי קיים רק: {p.CountInStock}");

                //xml-עדכון הכמות שירדה המוצר בקובץ ה
                int temp = (int)(p.CountInStock - count);
                 _dal.Product.Update(p with { CountInStock = temp }, id);
                    
                prod = new ProductInOrder
                {
                    IdProdduct = id,
                    NameProdduct = p.ProductName,
                    BasicPrice = p.Price,
                    CountInOrder = count,
                    SaleThisProduct = null,
                    FinalPriceProduct = 0
                };
                order.ProductInOrder.Add(prod);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        else
        {
            c = prod.CountInOrder;
            prod.CountInOrder += count;
        }
        try
        {
            SearchSaleForProduct(prod, IsCustomerExists);
            CalcTotalPriceForProduct(prod);
            //prod.CountInOrder += c;
            CalcTotalPrice(order);
            return prod.SaleThisProduct;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    /// <summary>
    ///חישוב המחיר לכל ההזמנה
    /// </summary>
    /// <param name="order"></param>
    public void CalcTotalPrice(Order order)
    {
        try
        {
            order.FinalPriceOrder = order.ProductInOrder.Select(s => s.FinalPriceProduct).Sum();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    /// <summary>
    /// חישוב המחיר למוצר
    /// </summary>
    /// <param name="product"></param>
    public void CalcTotalPriceForProduct(ProductInOrder product)
    {
        ProductImplementation ProductImplementation = new ProductImplementation();
        product.FinalPriceProduct = 0;
        //אם אין מבצעים
        if (product.SaleThisProduct == null)
            product.FinalPriceProduct = ProductImplementation.Read(product.IdProdduct).Price * product.CountInOrder;
        //כשיש מבצעים-חישוב הסכום שצריך להוריד
        else
        {

            int count = product.CountInOrder;
            for (int i = 0; i < product.SaleThisProduct.Count && count > 0; i++)
            {
                Console.WriteLine("count: "+product.SaleThisProduct[i].CountSale+ "Price: "+ product.SaleThisProduct[i].Price);
                if (count >= product.SaleThisProduct[i].CountSale)
                {
                    product.FinalPriceProduct += (count / product.SaleThisProduct[i].CountSale) * product.SaleThisProduct[i].Price;
                    count = count % product.SaleThisProduct[i].CountSale;
                }
            }
            product.FinalPriceProduct += count * ProductImplementation.Read(product.IdProdduct).Price;
        }
    }

    public void DoOrder(Order order)
    {
        order.ProductInOrder.Select(s => new DO.Product
        {
            Id = s.IdProdduct,
            CountInStock = s.CountInOrder
        });
    }
    /// <summary>
    /// עדכון רשימת המבצעים המתאימים למוצר בהזמנה
    /// </summary>
    /// <param name="ProductInOrder">רשימת המוצרים להזמנה זו</param>

    public void SearchSaleForProduct(BO.ProductInOrder ProductInOrder, bool IsCustomerExists)
    {
        SaleImplementation SaleImplementation = new SaleImplementation();
        ProductInOrder.SaleThisProduct = (from s in SaleImplementation.ReadAll()
                                          where s.ProductId == ProductInOrder.IdProdduct &&
                                          s.BeginSale <= DateTime.Now && s.EndSale >= DateTime.Now
                                          && ProductInOrder.CountInOrder >= s.CountInSale
                                          && ((IsCustomerExists == s.IsCustClub) || (IsCustomerExists && !s.IsCustClub))//מחזיר את המצבעים שמתאימים לכל הלקוחות+המבצעים שמתאימים ללקוח הספציפי הזה בהתאה-אם יש לו מועדון או לא.
                                          orderby s.SalePrice / s.CountInSale descending
                                          select new BO.SaleInProduct(s.Id, s.CountInSale, s.SalePrice, s.IsCustClub)
                                        ).ToList();
    }
}

