using System.Net;
using Application.DTOs.Categories;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;

namespace Application.Services;

public class CategoryService(ICategoryRepository repository) : ICategoryService
{
    private readonly ICategoryRepository _category = repository;

    public async Task<PagedApiResponses<List<GetCategoryDto>>> GetCategories(CategoryFilter filter)
    {
        var res = await _category.GetCategories(filter);
        var dtos = res.Items.Select(x => new GetCategoryDto
        {
            Id = x.Id,
            Name = x.Name
        }).ToList();
        return new PagedApiResponses<List<GetCategoryDto>>(HttpStatusCode.OK, "All Categories", dtos, res.TotalRecords, filter.PageNumber, filter.PageSize);
    }
}
