using BookStore.Business.Abstract;
using BookStore.Business.Constants;
using BookStore.Business.Dtos.Auth;
using BookStore.Core.Utilities.Results;
using BookStore.Entities.Concrete;
using Microsoft.AspNetCore.Identity;

namespace BookStore.Business.Concrete;

public sealed class AuthManager : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ITokenService _tokenService;
    public AuthManager(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, ITokenService tokenService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _tokenService = tokenService;
    }

    public async Task<IDataResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is null)
        {
            return new ErrorDataResult<AuthResponse>(
                message: "E-posta veya şifre hatalı.");
        }

        var isPasswordValid = await _userManager.CheckPasswordAsync(
            user,
            request.Password);

        if (!isPasswordValid)
        {
            return new ErrorDataResult<AuthResponse>(
                message: "E-posta veya şifre hatalı.");
        }

        var roles = await _userManager.GetRolesAsync(user);

        var token = _tokenService.GetToken(
            user,
            roles.ToList());

        return new SuccessDataResult<AuthResponse>(
            token,
            "Giriş başarılı.");
    }

    public async Task<IDataResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);

        if (existingUser is not null)
            return new ErrorDataResult<AuthResponse>(message:"Bu e-posta adresi zaten kayıtlı");;

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmailConfirmed = true
        };

        var createdResult = await _userManager.CreateAsync(user, request.Password);
        
        if (!createdResult.Succeeded)
        {
            var errors = string.Join(
                " | ",
                createdResult.Errors.Select(error => error.Description));

            return new ErrorDataResult<AuthResponse>(
                message: errors);
        }

        if(!await _roleManager.RoleExistsAsync(RoleConstant.User))
        {
            await _roleManager.CreateAsync(new IdentityRole(RoleConstant.User));
        }

        await _userManager.AddToRoleAsync(user, RoleConstant.User);

        var roles = await _userManager.GetRolesAsync(user);

        var token = _tokenService.GetToken(user, roles.ToList());

        return new SuccessDataResult<AuthResponse>(
            data: token,
            message: "Kayıt başarılı");

    }

}
