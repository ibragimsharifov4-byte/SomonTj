using Application.DTOs.Categories;
using Application.Interfaces;
using Application.Responses;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class CategoryController(ICategoryService service) : ControllerBase
{
    private readonly ICategoryService _service = service;

    [HttpGet]
    public async Task<PagedApiResponses<List<GetCategoryDto>>> GetCategories([FromQuery] CategoryFilter filter)
    {
        return await _service.GetCategories(filter);
    }
}
