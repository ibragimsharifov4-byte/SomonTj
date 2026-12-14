using Application.DTOs.Users;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IUserService
{
    Task<PagedApiResponses<List<GetUserDto>>> GetUsers(UserFilter filter);
    Task<ApiResponses<GetUserDto>> GetUserById(int id);
    Task<ApiResponses<bool>> AddUser(AddUserDto dto);
    Task<ApiResponses<bool>> UpdateUser(UpdateUserDto dto);
    Task<ApiResponses<bool>> DeleteUser(int id);
}
