using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.DataAccessLayer.Entities;

namespace eCommerce.BusinessLogicLayer.Mappers;

public static class ProductUpdateRequestMapperExtension
{
    public static Product ToProduct(this ProductUpdateRequest request)
    {
        return new Product
        {
            ProductID = request.ProductID,
            ProductName = request.ProductName,
            Category = request.Category.ToString(),
            UnitPrice = request.UnitPrice,
            QuantityInStock = request.QuantityInStock
        };
    }
}
