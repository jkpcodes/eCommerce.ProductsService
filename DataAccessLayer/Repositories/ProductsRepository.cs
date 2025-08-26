using System.Linq.Expressions;
using eCommerce.DataAccessLayer.Context;
using eCommerce.DataAccessLayer.Entities;
using eCommerce.DataAccessLayer.RepositoryContracts;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.DataAccessLayer.Repositories;

public class ProductsRepository : IProductsRepository
{
    private readonly ApplicationDbContext _context;

    public ProductsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Product> AddProduct(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<bool> DeleteProduct(Guid productId)
    {
        Product? productToDelete = await _context.Products.FirstOrDefaultAsync(prod => prod.ProductId == productId);

        if (productToDelete == null)
        {
            return false;
        }

        _context.Products.Remove(productToDelete);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> condition)
    {
        return await _context.Products.FirstOrDefaultAsync(condition);
    }

    public async Task<Product?> GetProductById(Guid productId)
    {
        return await _context.Products.SingleOrDefaultAsync(prod => prod.ProductId == productId);
    }

    public async Task<IEnumerable<Product>> GetProducts()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task<IEnumerable<Product?>> GetProductsByCondition(Expression<Func<Product, bool>> condition)
    {
        return await _context.Products.Where(condition).ToListAsync();
    }

    public async Task<Product?> UpdateProduct(Product product)
    {
        Product? productToUpdate = await _context.Products.FirstOrDefaultAsync(prod => prod.ProductId == product.ProductId);

        if (productToUpdate == null)
        {
            return null;
        }

        productToUpdate.ProductName = product.ProductName;
        productToUpdate.Category = product.Category;
        productToUpdate.UnitPrice = product.UnitPrice;
        productToUpdate.QuantityInStock = product.QuantityInStock;

        await _context.SaveChangesAsync();
        return productToUpdate;
    }
}