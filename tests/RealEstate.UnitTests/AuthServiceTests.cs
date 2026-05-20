using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Moq;
using RealEstate.Application.DTOs.Auth;
using RealEstate.Application.Interfaces.Services;
using RealEstate.Application.Services;
using RealEstate.Domain.Entities.User;
using Xunit;

namespace RealEstate.UnitTests;

public class AuthServiceTests
{
    private readonly Mock<UserManager<AppUser>> _userManagerMock;
    private readonly Mock<SignInManager<AppUser>> _signInManagerMock;
    private readonly Mock<IJwtTokenGenerator> _jwtMock;
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        var storeMock = new Mock<IUserStore<AppUser>>();
        _userManagerMock = new Mock<UserManager<AppUser>>(
            storeMock.Object, null, null, null, null, null, null, null, null);

        var contextAccessorMock = new Mock<IHttpContextAccessor>();
        var claimsFactoryMock = new Mock<IUserClaimsPrincipalFactory<AppUser>>();
        _signInManagerMock = new Mock<SignInManager<AppUser>>(
            _userManagerMock.Object, contextAccessorMock.Object, claimsFactoryMock.Object, null, null, null, null);

        _jwtMock = new Mock<IJwtTokenGenerator>();

        _service = new AuthService(
            _userManagerMock.Object,
            _signInManagerMock.Object,
            _jwtMock.Object
        );
    }

    [Fact]
    public async Task RegisterAsync_ShouldAssignSellerRole_WhenSellerRoleIsSelected()
    {
        // Arrange
        var registerDto = new RegisterDto
        {
            Email = "seller@example.com",
            Password = "Password123!",
            FirstName = "John",
            LastName = "Doe",
            Role = "Seller" // Select Seller role
        };

        _userManagerMock.Setup(m => m.CreateAsync(It.IsAny<AppUser>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock.Setup(m => m.AddToRoleAsync(It.IsAny<AppUser>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock.Setup(m => m.UpdateAsync(It.IsAny<AppUser>()))
            .ReturnsAsync(IdentityResult.Success);

        var tokenResponse = new TokenResponseDto
        {
            AccessToken = "mock-access-token",
            RefreshToken = "mock-refresh-token",
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        };

        _jwtMock.Setup(j => j.GenerateTokenAsync(It.IsAny<AppUser>(), It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync(tokenResponse);

        // Act
        var res = await _service.RegisterAsync(registerDto);

        // Assert
        res.IsSuccess.Should().BeTrue();
        res.StatusCode.Should().Be(201);
        _userManagerMock.Verify(m => m.AddToRoleAsync(It.IsAny<AppUser>(), "Seller"), Times.Once);
        _jwtMock.Verify(j => j.GenerateTokenAsync(It.IsAny<AppUser>(), It.Is<IEnumerable<string>>(roles => roles.Contains("Seller"))), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_ShouldDefaultToBuyerRole_WhenNoRoleOrInvalidRoleIsSelected()
    {
        // Arrange
        var registerDto = new RegisterDto
        {
            Email = "buyer@example.com",
            Password = "Password123!",
            FirstName = "Jane",
            LastName = "Doe",
            Role = "InvalidRole" // Invalid role, should default to Buyer
        };

        _userManagerMock.Setup(m => m.CreateAsync(It.IsAny<AppUser>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock.Setup(m => m.AddToRoleAsync(It.IsAny<AppUser>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock.Setup(m => m.UpdateAsync(It.IsAny<AppUser>()))
            .ReturnsAsync(IdentityResult.Success);

        var tokenResponse = new TokenResponseDto
        {
            AccessToken = "mock-access-token",
            RefreshToken = "mock-refresh-token",
            ExpiresAt = DateTime.UtcNow.AddHours(1)
        };

        _jwtMock.Setup(j => j.GenerateTokenAsync(It.IsAny<AppUser>(), It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync(tokenResponse);

        // Act
        var res = await _service.RegisterAsync(registerDto);

        // Assert
        res.IsSuccess.Should().BeTrue();
        res.StatusCode.Should().Be(201);
        _userManagerMock.Verify(m => m.AddToRoleAsync(It.IsAny<AppUser>(), "Buyer"), Times.Once);
        _jwtMock.Verify(j => j.GenerateTokenAsync(It.IsAny<AppUser>(), It.Is<IEnumerable<string>>(roles => roles.Contains("Buyer"))), Times.Once);
    }
}
