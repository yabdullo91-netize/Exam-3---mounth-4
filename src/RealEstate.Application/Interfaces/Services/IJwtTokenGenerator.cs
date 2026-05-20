using System.Security.Claims;
using RealEstate.Application.DTOs.Auth;
using RealEstate.Domain.Entities.User;

namespace RealEstate.Application.Interfaces.Services;

public interface IJwtTokenGenerator
{
    Task<TokenResponseDto> GenerateTokenAsync(AppUser user, IEnumerable<string> roles);
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
