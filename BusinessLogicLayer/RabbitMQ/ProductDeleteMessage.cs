namespace eCommerce.ProductsMicroservice.BusinessLogicLayer.RabbitMQ;

public record ProductDeleteMessage(
    Guid ProductID,
    string ProductName
);
