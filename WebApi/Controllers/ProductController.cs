using Application.DTOs.Products;
using Application.Interfaces;
using Application.Responses;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]public class ProductController(IProductService service) : ControllerBase
{
    private readonly IProductService _service = service;

    [HttpGet]
    public async Task<PagedApiResponses<List<GetProductDto>>> GetProducts([FromQuery] ProductFilter filter)
    {
        return await _service.GetProducts(filter);
    }

    [HttpGet("{id}")]
    public async Task<ApiResponses<GetProductDto>> GetProductById(int id)
    {
        return await _service.GetProductById(id);
    }

    [HttpGet("by-category/{categoryId}")]
    public async Task<PagedApiResponses<List<GetProductDto>>> GetProductsByCategory(int categoryId, [FromQuery] PaginationFilter pagination)
    {
        return await _service.GetProductsByCategory(categoryId, pagination);
    }

    [HttpGet("by-user/{userId}")]
    public async Task<PagedApiResponses<List<GetProductDto>>> GetProductsByUser(int userId, [FromQuery] PaginationFilter pagination)
    {
        return await _service.GetProductsByUser(userId, pagination);
    }

    [HttpGet("by-city/{cityId}")]
    public async Task<PagedApiResponses<List<GetProductDto>>> GetProductsByCity(int cityId, [FromQuery] PaginationFilter pagination)
    {
        return await _service.GetProductsByCity(cityId, pagination);
    }

    [HttpPost]
    public async Task<ApiResponses<bool>> AddProduct([FromBody] AddProductDto dto)
    {
        return await _service.AddProduct(dto);
    }

    [HttpPut]
    public async Task<ApiResponses<bool>> UpdateProduct([FromBody] UpdateProductDto dto)
    {
        return await _service.UpdateProduct(dto);
    }

    [HttpPut("add-like/{id}")]
    public async Task<ApiResponses<bool>> AddLike(int id)
    {
        return await _service.AddLike(id);
    }

    [HttpPut("mark-as-sold/{id}")]
    public async Task<ApiResponses<bool>> MarkAsSold(int id)
    {
        return await _service.MarkAsSold(id);
    }

    [HttpDelete("{id}")]
    public async Task<ApiResponses<bool>> DeleteProduct(int id)
    {
        return await _service.DeleteProduct(id);
    }
}
