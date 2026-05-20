using Microsoft.AspNetCore.Identity;
using RealEstate.Application.DTOs.Auth;
using RealEstate.Application.Interfaces.Services;
using RealEstate.Domain.Common;
using RealEstate.Domain.Entities.User;
using System.Security.Claims;

namespace RealEstate.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly IJwtTokenGenerator _jwt;

    public AuthService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IJwtTokenGenerator jwt)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwt = jwt;
    }

    public async Task<GenericResponse<TokenResponseDto>> RegisterAsync(RegisterDto dto)
    {
        var user = new AppUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            return GenericResponse<TokenResponseDto>.Failure(result.Errors.Select(e => e.Description).ToList(), 400);
        }

        var role = "Buyer";
        if (!string.IsNullOrEmpty(dto.Role) && 
            (dto.Role.Equals("Seller", StringComparison.OrdinalIgnoreCase) || 
             dto.Role.Equals("Buyer", StringComparison.OrdinalIgnoreCase)))
        {
            role = dto.Role.Equals("Seller", StringComparison.OrdinalIgnoreCase) ? "Seller" : "Buyer";
        }

        await _userManager.AddToRoleAsync(user, role);

        var tokenRes = await _jwt.GenerateTokenAsync(user, new[] { role });
        user.RefreshToken = tokenRes.RefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userManager.UpdateAsync(user);

        return GenericResponse<TokenResponseDto>.Success(tokenRes, 201);
    }

    public async Task<GenericResponse<TokenResponseDto>> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || !user.IsActive)
        {
            return GenericResponse<TokenResponseDto>.Failure("Неверный логин или пароль", 401);
        }

        var checkResult = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
        if (!checkResult.Succeeded)
        {
            return GenericResponse<TokenResponseDto>.Failure("Неверный логин или пароль", 401);
        }

        var roles = await _userManager.GetRolesAsync(user);
        var tokenRes = await _jwt.GenerateTokenAsync(user, roles);

        user.RefreshToken = tokenRes.RefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userManager.UpdateAsync(user);

        return GenericResponse<TokenResponseDto>.Success(tokenRes, 200);
    }

    public async Task<GenericResponse<TokenResponseDto>> RefreshAsync(string accessToken, string refreshToken)
    {
        var principal = _jwt.GetPrincipalFromExpiredToken(accessToken);
        if (principal == null)
        {
            return GenericResponse<TokenResponseDto>.Failure("Невалидный токен доступа", 400);
        }

        var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                     ?? principal.FindFirst("sub")?.Value;
        
        if (string.IsNullOrEmpty(userId))
        {
            return GenericResponse<TokenResponseDto>.Failure("Неверный токен", 400);
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.RefreshToken != refreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            return GenericResponse<TokenResponseDto>.Failure("Невалидный или истекший токен обновления", 400);
        }

        var roles = await _userManager.GetRolesAsync(user);
        var newTokens = await _jwt.GenerateTokenAsync(user, roles);

        user.RefreshToken = newTokens.RefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userManager.UpdateAsync(user);

        return GenericResponse<TokenResponseDto>.Success(newTokens, 200);
    }

    public async Task<GenericResponse<bool>> LogoutAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return GenericResponse<bool>.NotFound("Пользователь не найден");
        }

        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        await _userManager.UpdateAsync(user);

        return GenericResponse<bool>.Success(true, 200);
    }

    public async Task<GenericResponse<AppUserDto>> GetMeAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return GenericResponse<AppUserDto>.NotFound("Пользователь не найден");
        }

        var dto = new AppUserDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FirstName = user.FirstName,
            LastName = user.LastName,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };

        return GenericResponse<AppUserDto>.Success(dto, 200);
    }

    public async Task<GenericResponse<bool>> UpdateProfileAsync(string userId, UpdateProfileDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return GenericResponse<bool>.NotFound("Пользователь не найден");
        }

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        if (!string.IsNullOrEmpty(dto.PhoneNumber))
        {
            user.PhoneNumber = dto.PhoneNumber;
        }

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return GenericResponse<bool>.Failure(result.Errors.Select(e => e.Description).ToList(), 400);
        }

        return GenericResponse<bool>.Success(true, 200);
    }

    public async Task<GenericResponse<bool>> ChangePasswordAsync(string userId, ChangePasswordDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return GenericResponse<bool>.NotFound("Пользователь не найден");
        }

        var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        if (!result.Succeeded)
        {
            return GenericResponse<bool>.Failure(result.Errors.Select(e => e.Description).ToList(), 400);
        }

        return GenericResponse<bool>.Success(true, 200);
    }
}
