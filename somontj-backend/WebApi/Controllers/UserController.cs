using Application.DTOs.Users;
using Application.Interfaces;
using Application.Responses;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class UserController(IUserService service) : ControllerBase
{
    private readonly IUserService _service = service;

    [HttpGet]
    public async Task<PagedApiResponses<List<GetUserDto>>> GetUsers([FromQuery] UserFilter filter)
    {
        return await _service.GetUsers(filter);
    }

    [HttpGet("{id}")]
    public async Task<ApiResponses<GetUserDto>> GetUserById(int id)
    {
        return await _service.GetUserById(id);
    }

    [HttpPost]
    public async Task<ApiResponses<bool>> AddUser([FromBody] AddUserDto dto)
    {
        return await _service.AddUser(dto);
    }

    [HttpPut]
    public async Task<ApiResponses<bool>> UpdateUser([FromBody] UpdateUserDto dto)
    {
        return await _service.UpdateUser(dto);
    }

    [HttpDelete("{id}")]
    public async Task<ApiResponses<bool>> DeleteUser(int id)
    {
        return await _service.DeleteUser(id);
    }
}
