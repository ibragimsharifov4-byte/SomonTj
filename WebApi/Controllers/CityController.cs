using Application.DTOs.Cities;
using Application.Interfaces;
using Application.Responses;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class CityController(ICityService service) : ControllerBase
{
    private readonly ICityService _service = service;

    [HttpGet]
    public async Task<PagedApiResponses<List<GetCityDto>>> GetCities([FromQuery] CityFilter filter)
    {
        return await _service.GetCities(filter);
    }
}
