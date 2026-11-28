using System.Net;
using Application.DTOs.Cities;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;

namespace Application.Services;

public class CityService(ICityRepository repository) : ICityService
{
    private readonly ICityRepository _city = repository;

    public async Task<PagedApiResponses<List<GetCityDto>>> GetCities(CityFilter filter)
    {
        var res = await _city.GetCities(filter);
        var dtos = res.Items.Select(x => new GetCityDto
        {
            Id = x.Id,
            Name = x.Name
        }).ToList();
        return new PagedApiResponses<List<GetCityDto>>(HttpStatusCode.OK, "All Cities", dtos, res.TotalRecords, filter.PageNumber, filter.PageSize);
    }
}
