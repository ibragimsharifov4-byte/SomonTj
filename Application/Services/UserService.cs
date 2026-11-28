using System.Net;
using Application.DTOs.Users;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;

namespace Application.Services;

public class UserService(IUserRepository repository) : IUserService
{
    private readonly IUserRepository _user = repository;

    public async Task<PagedApiResponses<List<GetUserDto>>> GetUsers(UserFilter filter)
    {
        var res = await _user.GetUsers(filter);
        var dtos = res.Items.Select(x => new GetUserDto
        {
            Id = x.Id,
            Name = x.Name,
            Phone = x.Phone,
            Email = x.Email
        }).ToList();
        return new PagedApiResponses<List<GetUserDto>>(HttpStatusCode.OK, "All Users", dtos, res.TotalRecords, filter.PageNumber, filter.PageSize);
    }

    public async Task<ApiResponses<GetUserDto>> GetUserById(int id)
    {
        var res = await _user.GetUserById(id);
        if (res == null)
            return new ApiResponses<GetUserDto>(HttpStatusCode.NotFound, "User not found", null);

        var dto = new GetUserDto
        {
            Id = res.Id,
            Name = res.Name,
            Phone = res.Phone,
            Email = res.Email
        };
        return new ApiResponses<GetUserDto>(HttpStatusCode.OK, "User found", dto);
    }

    public async Task<ApiResponses<bool>> AddUser(AddUserDto dto)
    {
        var user = new User
        {
            Name = dto.Name,
            Phone = dto.Phone,
            Email = dto.Email,
            PasswordHash = dto.PasswordHash
        };

        var res = await _user.AddUser(user);
        if (!res)
            return new ApiResponses<bool>(HttpStatusCode.BadRequest, "User not added", false);

        return new ApiResponses<bool>(HttpStatusCode.Created, "User added", true);
    }

    public async Task<ApiResponses<bool>> UpdateUser(UpdateUserDto dto)
    {
        // Берём пользователя из базы, чтобы не потерять PasswordHash
        var user = await _user.GetUserById(dto.Id);
        if (user == null)
            return new ApiResponses<bool>(HttpStatusCode.NotFound, "User not found", false);

        user.Name = dto.Name;
        user.Phone = dto.Phone;
        user.Email = dto.Email;

        var res = await _user.UpdateUser(user);
        if (!res)
            return new ApiResponses<bool>(HttpStatusCode.BadRequest, "User not updated", false);

        return new ApiResponses<bool>(HttpStatusCode.OK, "User updated", true);
    }

    public async Task<ApiResponses<bool>> DeleteUser(int id)
    {
        var res = await _user.DeleteUser(id);
        if (!res)
            return new ApiResponses<bool>(HttpStatusCode.NotFound, "User not found", false);

        return new ApiResponses<bool>(HttpStatusCode.OK, "User deleted", true);
    }
}
