using Domain.Common;
using Domain.Entities;
using Domain.Filters;

namespace Domain.Interfaces;

public interface ICategoryRepository
{
    Task<PagedResult<Category>> GetCategories(CategoryFilter filter);
}
