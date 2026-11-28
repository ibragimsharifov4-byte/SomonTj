using Domain.Common;
using Domain.Entities;
using Domain.Filters;

namespace Domain.Interfaces;

public interface ICityRepository
{
    Task<PagedResult<City>> GetCities(CityFilter filter);
}