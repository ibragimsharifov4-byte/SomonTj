using Domain.Common;
using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductRepository(AppDbContext dbContext) : IProductRepository
{
    private readonly AppDbContext _context = dbContext;

    public async Task<PagedResult<Product>> GetProducts(ProductFilter filter)
    {
        var products = _context.Products.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Name))
            products = products.Where(x => x.Name.ToLower().Contains(filter.Name.ToLower()));

        if (filter.CategoryId.HasValue)
            products = products.Where(x => x.CategoryId == filter.CategoryId);

        if (filter.CityId.HasValue)
            products = products.Where(x => x.CityId == filter.CityId);

        if (filter.UserId.HasValue)
            products = products.Where(x => x.UserId == filter.UserId);

        if (filter.IsSellible.HasValue)
            products = products.Where(x => x.IsSellible == filter.IsSellible);

        var total = await products.CountAsync();
        var items = await products.OrderBy(x => x.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Product> { Items = items, TotalRecords = total };
    }

    public async Task<Product?> GetProductById(int id)
        => await _context.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AddProduct(Product product)
    {
        await _context.Products.AddAsync(product);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateProduct(Product product)
    {
        _context.Products.Update(product);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> AddLike(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null) return false;
        product.Likes++;
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null) return false;
        _context.Products.Remove(product);
        return await _context.SaveChangesAsync() > 0;
    }
}
