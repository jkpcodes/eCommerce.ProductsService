namespace eCommerce.BusinessLogicLayer.DTO;

public record ProductAddRequest(
    string ProductName,
    CategoryOption Category,
    double? UnitPrice,
    int? QuantityInStock
);
