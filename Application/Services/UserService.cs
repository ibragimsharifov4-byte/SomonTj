using System.Net;
using Application.DTOs.Users;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class UserService(IUserRepository repository, IMemoryCache cache) : IUserService
{
    private readonly IMemoryCache _cache = cache;
    private readonly IUserRepository _user = repository;

    public async Task<PagedApiResponses<List<GetUserDto>>> GetUsers(UserFilter filter)
    {
        var key = $"users_{filter.Name}_{filter.Phone}_{filter.Email}_{filter.PageNumber}_{filter.PageSize}";
        if (_cache.TryGetValue(key, out PagedApiResponses<List<GetUserDto>>? cached))
            return cached!;

        var res = await _user.GetUsers(filter);
        var dtos = res.Items.Select(x => new GetUserDto
        {
            Id = x.Id,
            Name = x.Name,
            Phone = x.Phone,
            Email = x.Email
        }).ToList();
        var response = new PagedApiResponses<List<GetUserDto>>(HttpStatusCode.OK, "All Users", dtos, res.TotalRecords, filter.PageNumber, filter.PageSize);
        _cache.Set(key, response, TimeSpan.FromMinutes(5));
        return response;
    }

    public async Task<ApiResponses<GetUserDto>> GetUserById(int id)
    {
        var key = $"user_{id}";
        if (_cache.TryGetValue(key, out ApiResponses<GetUserDto>? cached))
            return cached!;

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
        var response = new ApiResponses<GetUserDto>(HttpStatusCode.OK, "User found", dto);
        _cache.Set(key, response, TimeSpan.FromMinutes(5));
        return response;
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
