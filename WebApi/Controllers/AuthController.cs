using System.Net;
using System.Text;
using Application.DTOs.Auth;
using Asp.Versioning;
using Infrastructure.Services;
using Infrastructure.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly TokenService _tokenService;
    public AuthController(UserManager<AppUser> userManager , TokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto registerDto)
    {
        var user = new AppUser{Fullname = registerDto.Fullname , UserName = registerDto.UserName , Email = registerDto.Email};
        var res = await _userManager.CreateAsync(user , registerDto.Password);
        return res.Succeeded
        ? Ok("Пользователь создан!")
        : BadRequest(res.Errors);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto loginDto)
    {
        var user = await _userManager.FindByNameAsync(loginDto.UserName!);
        if(user == null)
        {
            return Unauthorized("Неверный логин или пароль");
        }

        var passwordValid = await _userManager.CheckPasswordAsync(user , loginDto.Password!);

        if(!passwordValid)
        {
            return Unauthorized("Неверный логин или пароль");
        }

        var token = _tokenService.GenerateToken(user);

        return Ok(new
        {
            Token = token
        });
    }

    [HttpPost("Forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        var encoded = WebUtility.UrlEncode(token);
        return Ok(new
        {
            Message = "Password reset token generated",
            Email = user.Email,
            Token = encoded
        });
    }

    [HttpPost("reset - password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);

        if(user is null)
        {
            return BadRequest("Invalid request");
        }

        var token = WebUtility.UrlDecode(dto.Token);

        var result = await _userManager.ResetPasswordAsync(
            user,
            token,
            dto.NewPassword
        );

        return result.Succeeded
            ? Ok("Password successfully changed!")
            : BadRequest(result.Errors);
    }
}
