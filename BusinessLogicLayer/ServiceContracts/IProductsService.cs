using System.Linq.Expressions;
using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.DataAccessLayer.Entities;

namespace eCommerce.BusinessLogicLayer.ServiceContracts;

public interface IProductsService
{
    /// <summary>
    /// Get a list of products from database
    /// </summary>
    /// <returns>Returns a list of ProductResponse object</returns>
    Task<List<ProductResponse?>> GetProducts();

    /// <summary>
    /// Get a product that matches filter conditions
    /// </summary>
    /// <param name="condition"></param>
    /// <returns>Returns a list of ProductResponse object that match the condition or null</returns>
    Task<List<ProductResponse?>> GetProductsByCondition(Expression<Func<Product, bool>> condition);

    /// <summary>
    /// Get a product that matches filter conditions
    /// </summary>
    /// <param name="condition"></param>
    /// <returns>Returns a ProductResponse object that match the condition or null</returns>
    Task<ProductResponse?> GetProductByCondition(Expression<Func<Product, bool>> condition);

    /// <summary>
    /// Get a product by its unique identifier
    /// </summary>
    /// <param name="productID"></param>
    /// <returns>Returns a ProductResponse object that matches the productID or null    </returns>
    Task<ProductResponse?> GetProductById(Guid productID);

    /// <summary>
    /// Get a list of products by their unique identifiers
    /// </summary>
    /// <param name="productIDs"></param>
    /// <returns>Returns a list of ProductResponse object</returns>
    Task<List<ProductResponse?>> GetProductsByIds(List<Guid> productIDs);

    /// <summary>
    /// Add a new product to the database
    /// </summary>
    /// <param name="productRequest"></param>
    /// <returns>Returns a ProductResponse object representing the added product or null</returns>
    Task<ProductResponse?> AddProduct(ProductAddRequest productRequest);

    /// <summary>
    /// Update an existing product in the database
    /// </summary>
    /// <param name="productRequest"></param>
    /// <returns>Returns a ProductResponse object representing the updated product or null</returns>
    Task<ProductResponse?> UpdateProduct(ProductUpdateRequest productRequest);

    /// <summary>
    /// Delete a product from the database by its unique identifier
    /// </summary>
    /// <param name="productID"></param>
    /// <returns>Returns true if the product was successfully deleted, otherwise false</returns>
    Task<bool> DeleteProduct(Guid productID);
}
