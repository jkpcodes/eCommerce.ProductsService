namespace eCommerce.BusinessLogicLayer.DTO;

public record ProductResponse(
    Guid ProductID,
    string ProductName,
    CategoryOption Category,
    double? UnitPrice,
    int? QuantityInStock
);
