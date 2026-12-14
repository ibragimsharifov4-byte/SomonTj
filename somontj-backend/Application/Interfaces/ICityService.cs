using Application.DTOs.Cities;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface ICityService
{
    Task<PagedApiResponses<List<GetCityDto>>> GetCities(CityFilter filter);
}
