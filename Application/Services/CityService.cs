using System.Net;
using Application.DTOs.Cities;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class CityService(ICityRepository repository, IMemoryCache cache) : ICityService
{
    private readonly IMemoryCache _cache = cache;
    private readonly ICityRepository _city = repository;

    public async Task<PagedApiResponses<List<GetCityDto>>> GetCities(CityFilter filter)
    {
        var key = $"cities_{filter.Name}_{filter.PageNumber}_{filter.PageSize}";
        if (_cache.TryGetValue(key, out PagedApiResponses<List<GetCityDto>>? cached))
            return cached!;

        var res = await _city.GetCities(filter);
        var dtos = res.Items.Select(x => new GetCityDto
        {
            Id = x.Id,
            Name = x.Name
        }).ToList();
        var response = new PagedApiResponses<List<GetCityDto>>(HttpStatusCode.OK, "All Cities", dtos, res.TotalRecords, filter.PageNumber, filter.PageSize);
        _cache.Set(key, response, TimeSpan.FromMinutes(5));
        return response;
    }
}
