using System.Net;
using Application.DTOs.Products;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class ProductService(IProductRepository repository, IMemoryCache cache) : IProductService
{
    private readonly IMemoryCache _cache = cache;
    private readonly IProductRepository _product = repository;

    public async Task<PagedApiResponses<List<GetProductDto>>> GetProducts(ProductFilter filter)
    {
        var key = $"products_{filter.Name}_{filter.CategoryId}_{filter.CityId}_{filter.UserId}_{filter.IsSellible}_{filter.PageNumber}_{filter.PageSize}";
        if (_cache.TryGetValue(key, out PagedApiResponses<List<GetProductDto>>? cached))
            return cached!;

        var res = await _product.GetProducts(filter);
        var dtos = res.Items.Select(x => new GetProductDto
        {
            Id = x.Id,
            Name = x.Name,
            Views = x.Views,
            Likes = x.Likes,
            Direction = x.Direction,
            IsSellible = x.IsSellible,
            CreateAt = x.CreateAt,
            CategoryId = x.CategoryId,
            CityId = x.CityId,
            UserId = x.UserId
        }).ToList();
        var response = new PagedApiResponses<List<GetProductDto>>(HttpStatusCode.OK, "All Products", dtos, res.TotalRecords, filter.PageNumber, filter.PageSize);
        _cache.Set(key, response, TimeSpan.FromMinutes(5));
        return response;
    }

    public async Task<ApiResponses<GetProductDto>> GetProductById(int id)
    {
        var key = $"product_{id}";
        if (_cache.TryGetValue(key, out ApiResponses<GetProductDto>? cached))
            return cached!;

        var res = await _product.GetProductById(id);
        if (res == null)
            return new ApiResponses<GetProductDto>(HttpStatusCode.NotFound, "Product not found", null);

        var dto = new GetProductDto
        {
            Id = res.Id,
            Name = res.Name,
            Views = res.Views,
            Likes = res.Likes,
            Direction = res.Direction,
            IsSellible = res.IsSellible,
            CreateAt = res.CreateAt,
            CategoryId = res.CategoryId,
            CityId = res.CityId,
            UserId = res.UserId
        };
        var response = new ApiResponses<GetProductDto>(HttpStatusCode.OK, "Product found", dto);
        _cache.Set(key, response, TimeSpan.FromMinutes(5));
        return response;
    }

    public async Task<PagedApiResponses<List<GetProductDto>>> GetProductsByCategory(int categoryId, PaginationFilter pagination)
    {
        return await GetProducts(new ProductFilter
        {
            CategoryId = categoryId,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize
        });
    }

    public async Task<PagedApiResponses<List<GetProductDto>>> GetProductsByUser(int userId, PaginationFilter pagination)
    {
        return await GetProducts(new ProductFilter
        {
            UserId = userId,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize
        });
    }

    public async Task<PagedApiResponses<List<GetProductDto>>> GetProductsByCity(int cityId, PaginationFilter pagination)
    {
        return await GetProducts(new ProductFilter
        {
            CityId = cityId,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize
        });
    }

    public async Task<ApiResponses<bool>> AddProduct(AddProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Direction = dto.Direction,
            IsSellible = dto.IsSellible,
            CategoryId = dto.CategoryId,
            CityId = dto.CityId,
            UserId = dto.UserId
        };

        var res = await _product.AddProduct(product);
        if (!res)
            return new ApiResponses<bool>(HttpStatusCode.BadRequest, "Product not added", false);

        return new ApiResponses<bool>(HttpStatusCode.Created, "Product added", true);
    }

    public async Task<ApiResponses<bool>> UpdateProduct(UpdateProductDto dto)
    {
        var product = await _product.GetProductById(dto.Id);
        if (product == null)
            return new ApiResponses<bool>(HttpStatusCode.NotFound, "Product not found", false);

        product.Name = dto.Name;
        product.Direction = dto.Direction;
        product.IsSellible = dto.IsSellible;
        product.CategoryId = dto.CategoryId;
        product.CityId = dto.CityId;
        product.UserId = dto.UserId;

        var res = await _product.UpdateProduct(product);
        if (!res)
            return new ApiResponses<bool>(HttpStatusCode.BadRequest, "Product not updated", false);

        return new ApiResponses<bool>(HttpStatusCode.OK, "Product updated", true);
    }

    public async Task<ApiResponses<bool>> DeleteProduct(int id)
    {
        var res = await _product.DeleteProduct(id);
        if (!res)
            return new ApiResponses<bool>(HttpStatusCode.NotFound, "Product not found", false);

        return new ApiResponses<bool>(HttpStatusCode.OK, "Product deleted", true);
    }

    public async Task<ApiResponses<bool>> AddLike(int id)
    {
        var res = await _product.AddLike(id);
        if (!res)
            return new ApiResponses<bool>(HttpStatusCode.NotFound, "Product not found", false);

        return new ApiResponses<bool>(HttpStatusCode.OK, "Like added", true);
    }

    public async Task<ApiResponses<bool>> MarkAsSold(int id)
    {
        var product = await _product.GetProductById(id);
        if (product == null)
            return new ApiResponses<bool>(HttpStatusCode.NotFound, "Product not found", false);

        product.IsSellible = false;

        var res = await _product.UpdateProduct(product);
        if (!res)
            return new ApiResponses<bool>(HttpStatusCode.BadRequest, "Product not updated", false);

        return new ApiResponses<bool>(HttpStatusCode.OK, "Product sold", true);
    }
}
