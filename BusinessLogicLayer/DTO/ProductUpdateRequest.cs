namespace eCommerce.BusinessLogicLayer.DTO;

public record ProductUpdateRequest(
    Guid ProductId,
    string ProductName,
    CategoryOption Category,
    double? UnitPrice,
    int? QuantityInStock
);
