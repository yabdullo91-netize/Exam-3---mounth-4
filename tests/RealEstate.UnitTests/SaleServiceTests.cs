using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using RealEstate.Application.DTOs.Sale;
using RealEstate.Application.Interfaces.Repositories;
using RealEstate.Application.Interfaces.Services;
using RealEstate.Application.Services;
using RealEstate.Domain.Common;
using RealEstate.Domain.Entities.Property;
using RealEstate.Domain.Enums;
using Xunit;

namespace RealEstate.UnitTests;

public class SaleServiceTests
{
    private readonly Mock<ISaleRepository> _saleRepoMock;
    private readonly Mock<IHavliRepository> _havliRepoMock;
    private readonly Mock<IDomApartmentRepository> _domRepoMock;
    private readonly Mock<IApartmentRepository> _aptRepoMock;
    private readonly Mock<ICacheService> _cacheMock;
    private readonly SaleService _service;

    public SaleServiceTests()
    {
        _saleRepoMock = new Mock<ISaleRepository>();
        _havliRepoMock = new Mock<IHavliRepository>();
        _domRepoMock = new Mock<IDomApartmentRepository>();
        _aptRepoMock = new Mock<IApartmentRepository>();
        _cacheMock = new Mock<ICacheService>();

        _service = new SaleService(
            _saleRepoMock.Object,
            _havliRepoMock.Object,
            _domRepoMock.Object,
            _aptRepoMock.Object,
            _cacheMock.Object
        );
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowValidationException_WhenBuyerIsOwner()
    {
        // Arrange
        var propertyId = Guid.NewGuid();
        var sellerId = "owner-id";
        var buyerId = "owner-id"; // Same user

        var havli = new Havli
        {
            Id = propertyId,
            SellerId = sellerId,
            Price = 100000,
            ListingType = ListingType.ForSale,
            Status = PropertyStatus.Available
        };

        _havliRepoMock.Setup(r => r.GetByIdAsync(propertyId)).ReturnsAsync(havli);

        // Act
        Func<Task> act = async () => await _service.CreateAsync(propertyId, buyerId);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("Вы не можете купить собственную недвижимость");
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowValidationException_WhenPropertyNotAvailable()
    {
        // Arrange
        var propertyId = Guid.NewGuid();
        var sellerId = "owner-id";
        var buyerId = "buyer-id";

        var havli = new Havli
        {
            Id = propertyId,
            SellerId = sellerId,
            Price = 100000,
            ListingType = ListingType.ForSale,
            Status = PropertyStatus.Sold // Already sold
        };

        _havliRepoMock.Setup(r => r.GetByIdAsync(propertyId)).ReturnsAsync(havli);

        // Act
        Func<Task> act = async () => await _service.CreateAsync(propertyId, buyerId);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("Недвижимость не доступна для продажи");
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowValidationException_WhenListingTypeIsNotForSale()
    {
        // Arrange
        var propertyId = Guid.NewGuid();
        var sellerId = "owner-id";
        var buyerId = "buyer-id";

        var apt = new Apartment
        {
            Id = propertyId,
            SellerId = sellerId,
            Price = 500,
            ListingType = ListingType.ForRent, // Listed for rent, not sale!
            Status = PropertyStatus.Available
        };

        _aptRepoMock.Setup(r => r.GetByIdAsync(propertyId)).ReturnsAsync(apt);

        // Act
        Func<Task> act = async () => await _service.CreateAsync(propertyId, buyerId);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("Недвижимость не выставлена на продажу");
    }

    [Fact]
    public async Task CreateAsync_ShouldSucceed_WhenValidRequest()
    {
        // Arrange
        var propertyId = Guid.NewGuid();
        var sellerId = "owner-id";
        var buyerId = "buyer-id";

        var havli = new Havli
        {
            Id = propertyId,
            Title = "Nice House",
            SellerId = sellerId,
            Price = 150000,
            ListingType = ListingType.ForSale,
            Status = PropertyStatus.Available
        };

        _havliRepoMock.Setup(r => r.GetByIdAsync(propertyId)).ReturnsAsync(havli);

        // Act
        var res = await _service.CreateAsync(propertyId, buyerId);

        // Assert
        res.IsSuccess.Should().BeTrue();
        res.Data.Should().NotBeNull();
        res.Data!.BuyerId.Should().Be(buyerId);
        res.Data.SellerId.Should().Be(sellerId);
        res.Data.AgreePrice.Should().Be(150000);
        res.StatusCode.Should().Be(201);
    }
}
