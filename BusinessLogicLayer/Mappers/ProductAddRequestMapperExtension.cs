using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.DataAccessLayer.Entities;

namespace eCommerce.BusinessLogicLayer.Mappers;

public static class ProductAddRequestMapperExtension
{
    public static Product ToProduct(this ProductAddRequest request)
    {
        return new Product
        {
            ProductName = request.ProductName,
            Category = request.Category.ToString(),
            UnitPrice = request.UnitPrice,
            QuantityInStock = request.QuantityInStock
        };
    }
}
