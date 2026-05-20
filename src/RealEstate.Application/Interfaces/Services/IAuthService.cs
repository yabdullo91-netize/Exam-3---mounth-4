using RealEstate.Application.DTOs.Auth;
using RealEstate.Domain.Common;

namespace RealEstate.Application.Interfaces.Services;

public interface IAuthService
{
    Task<GenericResponse<TokenResponseDto>> RegisterAsync(RegisterDto dto);
    Task<GenericResponse<TokenResponseDto>> LoginAsync(LoginDto dto);
    Task<GenericResponse<TokenResponseDto>> RefreshAsync(string accessToken, string refreshToken);
    Task<GenericResponse<bool>> LogoutAsync(string userId);
    Task<GenericResponse<AppUserDto>> GetMeAsync(string userId);
    Task<GenericResponse<bool>> UpdateProfileAsync(string userId, UpdateProfileDto dto);
    Task<GenericResponse<bool>> ChangePasswordAsync(string userId, ChangePasswordDto dto);
}
