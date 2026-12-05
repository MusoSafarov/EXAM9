
using Application.DTOs.AuthDTOs;
using Application.InterfacesService;
using Application.Responses;
using Infrastructure.Identity;
using Infrastructure.ServiceRepo;
using Microsoft.AspNetCore.Identity;
using System.Net;

namespace Infrastructure.ServiceRepo;

public class AuthService(
    UserManager<AppUser> userManager,
    TokenService tokenService) : IAuthService
{
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly TokenService _tokenService = tokenService;

    public async Task<AppiResponse<string>> RegisterAsync(RegisterDTO register)
    {
        var user = new AppUser
        {
            UserName = register.UserName,
            Email = register.Email
        };

        var res = await _userManager.CreateAsync(user, register.Password);

        if (!res.Succeeded)
        {
            var errors = string.Join(", ", res.Errors.Select(e => e.Description));

            return new AppiResponse<string>(
                HttpStatusCode.BadRequest, errors);
        }

        await _userManager.AddToRoleAsync(user, "User");

        var roles = await _userManager.GetRolesAsync(user);
        var token = _tokenService.CreateToken(user, roles);

        return new AppiResponse<string>(
            HttpStatusCode.OK, "Registered successfully", token);
    }

    public async Task<AppiResponse<string>> LoginAsync(LoginDTO login)
    {
        var user = await _userManager.FindByNameAsync(login.UserName);

        if (user == null)
            return new AppiResponse<string>(
                HttpStatusCode.NotFound, "User not found");

        var checkPassword = await _userManager.CheckPasswordAsync(
            user, login.Password);

        if (!checkPassword)
            return new AppiResponse<string>(
                HttpStatusCode.Unauthorized, "Invalid password");

        var roles = await _userManager.GetRolesAsync(user);
        var token = _tokenService.CreateToken(user, roles);

        return new AppiResponse<string>(
            HttpStatusCode.OK, "Login successful", token);
    }
}
