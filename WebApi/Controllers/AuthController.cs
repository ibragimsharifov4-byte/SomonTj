using Application.DTOs.Auth;
using Infrastructure.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;

    public AuthController(UserManager<AppUser> userManager , SignInManager<AppUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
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
        var res = await _signInManager.PasswordSignInAsync(
            loginDto.Email , loginDto.Password , isPersistent : false , lockoutOnFailure : false
        );

        return res.Succeeded
        ? Ok("Вход выполнен!")
        : Unauthorized("Неверный логин или пароль");

    }
}
