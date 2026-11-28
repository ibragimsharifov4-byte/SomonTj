using Application.DTOs.Categories;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface ICategoryService
{
    Task<PagedApiResponses<List<GetCategoryDto>>> GetCategories(CategoryFilter filter);
}
