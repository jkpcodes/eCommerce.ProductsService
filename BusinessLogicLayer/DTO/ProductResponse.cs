namespace eCommerce.BusinessLogicLayer.DTO;

public record ProductResponse(
    Guid ProductId,
    string ProductName,
    CategoryOption Category,
    double? UnitPrice,
    int? QuantityInStock
);
