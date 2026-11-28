using Domain.Common;
using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CategoryRepository(AppDbContext dbContext) : ICategoryRepository
{
    private readonly AppDbContext _context = dbContext;

    public async Task<PagedResult<Category>> GetCategories(CategoryFilter filter)
    {
        var categories = _context.Categories.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Name))
            categories = categories.Where(x => x.Name.ToLower().Contains(filter.Name.ToLower()));

        var total = await categories.CountAsync();
        var items = await categories.OrderBy(x => x.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Category> { Items = items, TotalRecords = total };
    }
}
