using Domain.Common;
using Domain.Entities;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IProductRepository
{
    Task<PagedResult<Product>> GetProducts(ProductFilter filter);
    Task<Product?> GetProductById(int id);
    Task<bool> AddProduct(Product product);
    Task<bool> DeleteProduct(int id);
    Task<bool> UpdateProduct(Product product);
    Task<bool> AddLike(int id);
}
