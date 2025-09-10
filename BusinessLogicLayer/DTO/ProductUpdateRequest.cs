namespace eCommerce.BusinessLogicLayer.DTO;

public record ProductUpdateRequest(
    Guid ProductID,
    string ProductName,
    CategoryOption Category,
    double? UnitPrice,
    int? QuantityInStock
);
