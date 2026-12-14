using Application.DTOs.Products;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IProductService
{
    Task<PagedApiResponses<List<GetProductDto>>> GetProducts(ProductFilter filter);
    Task<ApiResponses<GetProductDto>> GetProductById(int id);
    Task<PagedApiResponses<List<GetProductDto>>> GetProductsByCategory(int categoryId, PaginationFilter pagination);
    Task<PagedApiResponses<List<GetProductDto>>> GetProductsByUser(int userId, PaginationFilter pagination);
    Task<PagedApiResponses<List<GetProductDto>>> GetProductsByCity(int cityId, PaginationFilter pagination);
    Task<ApiResponses<bool>> AddProduct(AddProductDto dto);
    Task<ApiResponses<bool>> UpdateProduct(UpdateProductDto dto);
    Task<ApiResponses<bool>> DeleteProduct(int id);
    Task<ApiResponses<bool>> AddLike(int id);
    Task<ApiResponses<bool>> MarkAsSold(int id);
}
