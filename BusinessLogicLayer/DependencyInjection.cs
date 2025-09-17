using eCommerce.BusinessLogicLayer.ServiceContracts;
using eCommerce.BusinessLogicLayer.Services;
using eCommerce.BusinessLogicLayer.Validators;
using eCommerce.ProductsMicroservice.BusinessLogicLayer.RabbitMQ;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.ProductsMicroservice.BusinessLogicLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
    {
        services.AddScoped<IProductsService, ProductService>();
        services.AddValidatorsFromAssemblyContaining<ProductAddRequestValidator>();
        services.AddTransient<IRabbitMQPublisher, RabbitMQPublisher>();
        return services;
    }
}
