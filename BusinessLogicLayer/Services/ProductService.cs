using System.Linq.Expressions;
using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.BusinessLogicLayer.Mappers;
using eCommerce.BusinessLogicLayer.ServiceContracts;
using eCommerce.DataAccessLayer.Entities;
using eCommerce.DataAccessLayer.RepositoryContracts;
using FluentValidation;
using FluentValidation.Results;
using MySqlX.XDevAPI.Common;

namespace eCommerce.BusinessLogicLayer.Services;

public class ProductService : IProductsService
{
    private readonly IValidator<ProductAddRequest> _addProductRequestValidator;
    private readonly IValidator<ProductUpdateRequest> _updateProductRequestValidator;
    private readonly IProductsRepository _productsRepository;

    public ProductService(IValidator<ProductAddRequest> addProductRequestValidator,
        IValidator<ProductUpdateRequest> updateProductRequestValidator, IProductsRepository productsRepository)
    {
        _addProductRequestValidator = addProductRequestValidator;
        _updateProductRequestValidator = updateProductRequestValidator;
        _productsRepository = productsRepository;
    }

    public async Task<ProductResponse?> AddProduct(ProductAddRequest productRequest)
    {
        if (productRequest == null)
        {
            throw new ArgumentNullException(nameof(productRequest));
        }

        // Validate productRequest using FluentValidation
        ValidationResult validationResult = await _addProductRequestValidator.ValidateAsync(productRequest);

        if (!validationResult.IsValid)
        {
            // Collect validation errors
            var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new ArgumentException(errors);
        }

        var addedProduct = await _productsRepository.AddProduct(productRequest.ToProduct());

        if (addedProduct == null)
        {
            return null;
        }

        return addedProduct.ToProductResponse();
    }

    public async Task<bool> DeleteProduct(Guid productID)
    {
        var product = await _productsRepository.GetProductById(productID);
        if (product == null)
        {
            return false;
        }

        return await _productsRepository.DeleteProduct(productID);
    }

    public async Task<ProductResponse?> GetProductByCondition(Expression<Func<Product, bool>> condition)
    {
        var result = await _productsRepository.GetProductByCondition(condition);
 
        if (result == null)
        {
            return null;
        }

        return result.ToProductResponse();
    }

    public async Task<ProductResponse?> GetProductById(Guid productID)
    {
        var result = await _productsRepository.GetProductById(productID);
        
        if (result == null)
        {
            return null;
        }

        return result.ToProductResponse();
    }

    public async Task<List<ProductResponse?>> GetProducts()
    {
        var results = await _productsRepository.GetProducts();

        if (results == null)
        {
            return new List<ProductResponse?>();
        }

        // Code below is equivalent to:
        // return results.Select(prod => prod?.ToProductResponse()).ToList()
        return [..results.Select(prod => prod?.ToProductResponse())];
    }

    public async Task<List<ProductResponse?>> GetProductsByCondition(Expression<Func<Product, bool>> condition)
    {
        var results = await _productsRepository.GetProductsByCondition(condition);

        if (results == null)
        {
            return new List<ProductResponse?>();
        }

        // Code below is equivalent to:
        // return results.Select(prod => prod?.ToProductResponse()).ToList()
        return [..results.Select(prod => prod?.ToProductResponse())];
    }

    public async Task<List<ProductResponse?>> GetProductsByIds(List<Guid> productIDs)
    {
        var results = await _productsRepository.GetProductsByIds(productIDs);

        if (results == null)
        {
            return new List<ProductResponse?>();
        }

        return [..results.Select(prod => prod?.ToProductResponse())];
    }

    public async Task<ProductResponse?> UpdateProduct(ProductUpdateRequest productRequest)
    {
        // Validate productRequest
        if (productRequest == null)
        {
            throw new ArgumentNullException(nameof(productRequest));
        }

        ValidationResult validationResult = await _updateProductRequestValidator.ValidateAsync(productRequest);

        if (!validationResult.IsValid)
        {

            var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new ArgumentException(errors);
        }

        // Verify that the product exists
        var product = await _productsRepository.GetProductById(productRequest.ProductID);

        if (product == null)
        {
            throw new ArgumentException($"Product with ID {productRequest.ProductID} does not exist.");
        }

        // Update the product
        var updatedProduct = await _productsRepository.UpdateProduct(productRequest.ToProduct());

        if (updatedProduct == null)
        {
            return null;
        }

        return updatedProduct.ToProductResponse();
    }
}