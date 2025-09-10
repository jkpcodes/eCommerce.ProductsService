using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.BusinessLogicLayer.ServiceContracts;
using eCommerce.BusinessLogicLayer.Validators;
using FluentValidation;
using FluentValidation.Results;

namespace ProductsMicroservice.API.APIEndpoints;

public static class ProductAPIEndpoints
{
    public static IEndpointRouteBuilder MapProductAPIEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/products", async (IProductsService productsService) =>
        {
            var products = await productsService.GetProducts();
            return Results.Ok(products);
        });

        app.MapGet("/api/products/search/product-id/{id:guid}",
            async (IProductsService productsService, Guid id) =>
        {
            var product = await productsService.GetProductById(id);

            if (product == null)
            {
                return Results.NotFound();
            }
            
            return Results.Ok(product);
        });

        app.MapGet("/api/products/search/product-ids",
            async (IProductsService productsService, string ids) =>
        {
            if(string.IsNullOrWhiteSpace(ids))
            {
                return Results.BadRequest("No IDs provided.");
            }

            var productIDs = ids.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(id => Guid.TryParse(id, out var guid) ? guid : (Guid?)null)
                .Where(guid => guid.HasValue)
                .Select(guid => guid.Value)
                .ToList();

            var products = await productsService.GetProductsByIds(productIDs);

            if (products == null || (products.Count != productIDs.Count))
            {
                return Results.NotFound();
            }

            return Results.Ok(products);
        });

        app.MapGet("/api/products/search/{searchString}",
            async (IProductsService productsService, string searchString) =>
        {
            var searchStringToLower = searchString.ToLower();
            List<ProductResponse?> product = await productsService.GetProductsByCondition(
                p => (p.ProductName != null && p.ProductName.Contains(searchStringToLower)) ||
                    (p.Category != null && p.Category.Contains(searchStringToLower))
            );

            return Results.Ok(product);
        });

        app.MapPost("/api/products", async (IProductsService productsService,
            IValidator<ProductAddRequest> validator, ProductAddRequest addRequest) =>
        {
            ValidationResult validationResult = await validator.ValidateAsync(addRequest);

            if (!validationResult.IsValid)
            {
                Dictionary<string, string[]> errors = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(grp => grp.Key, grp => grp.Select(err => err.ErrorMessage).ToArray());

                return Results.ValidationProblem(errors);
            }

            var product = await productsService.AddProduct(addRequest);

            if (product == null)
            {
                return Results.Problem("Failed to add product.");
            }

            return Results.Created($"/api/products/search/product-id/{product.ProductID}", product);
        });

        app.MapPut("/api/products", async (IProductsService productsService,
            IValidator<ProductUpdateRequest> validator, ProductUpdateRequest updateRequest) =>
        {
            ValidationResult validationResult = await validator.ValidateAsync(updateRequest);

            if (!validationResult.IsValid)
            {
                Dictionary<string, string[]> errors = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(grp => grp.Key, grp => grp.Select(err => err.ErrorMessage).ToArray());

                return Results.ValidationProblem(errors);
            }

            var product = await productsService.UpdateProduct(updateRequest);

            if (product == null)
            {
                return Results.Problem("Failed to update product.");
            }

            return Results.Ok(product);
        });

        app.MapDelete("/api/products/{id:guid}", async (IProductsService productsService, Guid id) =>
        {
            var result = await productsService.DeleteProduct(id);

            if (!result)
            {
                return Results.Problem("Failed to delete product.");
            }

            return Results.Ok(true);
        });

        return app;
    }
}