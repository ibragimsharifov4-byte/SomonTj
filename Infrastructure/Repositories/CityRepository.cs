using Domain.Common;
using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CityRepository(AppDbContext dbContext) : ICityRepository
{
    private readonly AppDbContext _context = dbContext;

    public async Task<PagedResult<City>> GetCities(CityFilter filter)
    {
        var cities = _context.Cities.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Name))
            cities = cities.Where(x => x.Name.ToLower().Contains(filter.Name.ToLower()));

        var total = await cities.CountAsync();
        var items = await cities.OrderBy(x => x.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<City> { Items = items, TotalRecords = total };
    }
}
