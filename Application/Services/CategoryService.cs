using System.Net;
using Application.DTOs.Categories;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class CategoryService(ICategoryRepository repository , IMemoryCache cache) : ICategoryService
{
    private readonly IMemoryCache _cache = cache;
    private readonly ICategoryRepository _category = repository;

    public async Task<PagedApiResponses<List<GetCategoryDto>>> GetCategories(CategoryFilter filter)
    {
        var key = $"categories_{filter.Name}_{filter.PageNumber}_{filter.PageSize}";
        if (_cache.TryGetValue(key, out PagedApiResponses<List<GetCategoryDto>>? cached))
            return cached!;

        var res = await _category.GetCategories(filter);
        var dtos = res.Items.Select(x => new GetCategoryDto
        {
            Id = x.Id,
            Name = x.Name
        }).ToList();

        var response = new PagedApiResponses<List<GetCategoryDto>>(HttpStatusCode.OK, "All Categories", dtos, res.TotalRecords, filter.PageNumber, filter.PageSize);
        _cache.Set(key, response, TimeSpan.FromMinutes(5));
        return response;
    }
}
