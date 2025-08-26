using eCommerce.DataAccessLayer.Entities;
using eCommerce.BusinessLogicLayer.DTO;

namespace eCommerce.BusinessLogicLayer.DTO;
 
public static class ProductMapperExtension
{
    public static ProductResponse ToProductResponse(this Product product)
    {
        return new ProductResponse(
            product.ProductId,
            product.ProductName,
            Enum.Parse<CategoryOption>(product.Category),
            product.UnitPrice,
            product.QuantityInStock
        );
    }
}
