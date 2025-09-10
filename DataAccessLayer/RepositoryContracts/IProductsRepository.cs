using System.Linq.Expressions;
using eCommerce.DataAccessLayer.Entities;

namespace eCommerce.DataAccessLayer.RepositoryContracts;

public interface IProductsRepository
{
    /// <summary>
    /// Retrieves all products from the database.
    /// </summary>
    /// <returns>A collection of products.</returns>
    Task<IEnumerable<Product>> GetProducts();

    /// <summary>
    /// Retrieves products that match the specified condition.
    /// </summary>
    /// <param name="condition"></param>
    /// <returns>A collection of products that match the condition.</returns>
    Task<IEnumerable<Product?>> GetProductsByCondition(Expression<Func<Product, bool>> condition);

    /// <summary>
    /// Retrieves a product by its ID.
    /// </summary>
    /// <param name="productID"></param>
    /// <returns>The product with the specified ID.</returns>
    Task<Product?> GetProductById(Guid productID);

    /// <summary>
    /// Retrieves products by a list of IDs.
    /// </summary>
    /// <param name="productIDs"></param>
    /// <returns>A collection of products</returns>
    Task<IEnumerable<Product?>> GetProductsByIds(List<Guid> productIDs);

    /// <summary>
    /// Retrieves a product by its condition.
    /// This method is used to find a product based on its condition.
    /// </summary>
    /// <param name="condition"></param>
    /// <returns>The product that matches the specified condition condition.</returns>
    Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> condition);

    /// <summary>
    /// Adds a new product to the database.
    /// </summary>
    /// <param name="product"></param>
    /// <returns>The added product.</returns>
    Task<Product> AddProduct(Product product);

    /// <summary>
    /// Updates an existing product in the database.
    /// </summary>
    /// <param name="product"></param>
    /// <returns>The updated product.</returns>
    Task<Product?> UpdateProduct(Product product);

    /// <summary>
    /// Deletes a product from the database by its ID.
    /// This method is used to remove a product from the database.
    /// </summary>
    /// <param name="productID"></param>
    /// <returns>True if the product was successfully deleted; otherwise, false.</returns>
    Task<bool> DeleteProduct(Guid productID);
}