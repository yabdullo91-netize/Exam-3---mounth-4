using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using RealEstate.Application.Interfaces.Repositories;
using RealEstate.Application.Interfaces.Services;
using RealEstate.Application.Services;
using RealEstate.Domain.Common;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Entities.Property;
using RealEstate.Domain.Enums;
using Xunit;

namespace RealEstate.UnitTests;

public class RentalServiceTests
{
    private readonly Mock<IRentalRepository> _rentalRepoMock;
    private readonly Mock<IHavliRepository> _havliRepoMock;
    private readonly Mock<IDomApartmentRepository> _domRepoMock;
    private readonly Mock<IApartmentRepository> _aptRepoMock;
    private readonly Mock<ICacheService> _cacheMock;
    private readonly RentalService _service;

    public RentalServiceTests()
    {
        _rentalRepoMock = new Mock<IRentalRepository>();
        _havliRepoMock = new Mock<IHavliRepository>();
        _domRepoMock = new Mock<IDomApartmentRepository>();
        _aptRepoMock = new Mock<IApartmentRepository>();
        _cacheMock = new Mock<ICacheService>();

        _service = new RentalService(
            _rentalRepoMock.Object,
            _havliRepoMock.Object,
            _domRepoMock.Object,
            _aptRepoMock.Object,
            _cacheMock.Object
        );
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowValidationException_WhenTenantIsOwner()
    {
        // Arrange
        var propertyId = Guid.NewGuid();
        var landlordId = "owner-id";
        var tenantId = "owner-id"; // Same user

        var apt = new Apartment
        {
            Id = propertyId,
            SellerId = landlordId,
            MonthlyRent = 500,
            ListingType = ListingType.ForRent,
            Status = PropertyStatus.Available
        };

        _aptRepoMock.Setup(r => r.GetByIdAsync(propertyId)).ReturnsAsync(apt);

        // Act
        Func<Task> act = async () => await _service.CreateAsync(propertyId, tenantId, DateTime.UtcNow, null, 500);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("Вы не можете арендовать собственную недвижимость");
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowValidationException_WhenPropertyNotListedForRent()
    {
        // Arrange
        var propertyId = Guid.NewGuid();
        var landlordId = "owner-id";
        var tenantId = "tenant-id";

        var havli = new Havli
        {
            Id = propertyId,
            SellerId = landlordId,
            Price = 100000,
            ListingType = ListingType.ForSale, // Listed for sale, not rent!
            Status = PropertyStatus.Available
        };

        _havliRepoMock.Setup(r => r.GetByIdAsync(propertyId)).ReturnsAsync(havli);

        // Act
        Func<Task> act = async () => await _service.CreateAsync(propertyId, tenantId, DateTime.UtcNow, null, 500);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("Недвижимость не сдается в аренду");
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowValidationException_WhenAlreadyHasActiveRental()
    {
        // Arrange
        var propertyId = Guid.NewGuid();
        var landlordId = "owner-id";
        var tenantId = "tenant-id";

        var apt = new Apartment
        {
            Id = propertyId,
            SellerId = landlordId,
            MonthlyRent = 500,
            ListingType = ListingType.ForRent,
            Status = PropertyStatus.Available
        };

        _aptRepoMock.Setup(r => r.GetByIdAsync(propertyId)).ReturnsAsync(apt);

        var activeRentals = new List<Rental>
        {
            new Rental { PropertyId = propertyId, IsActive = true }
        }.AsQueryable();

        _rentalRepoMock.Setup(r => r.Query()).Returns(activeRentals);

        // Act
        Func<Task> act = async () => await _service.CreateAsync(propertyId, tenantId, DateTime.UtcNow, null, 500);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("У этой недвижимости уже есть активный договор аренды");
    }

    [Fact]
    public async Task CreateAsync_ShouldSucceed_WhenValidRequest()
    {
        // Arrange
        var propertyId = Guid.NewGuid();
        var landlordId = "owner-id";
        var tenantId = "tenant-id";

        var apt = new Apartment
        {
            Id = propertyId,
            Title = "Nice Flat",
            SellerId = landlordId,
            MonthlyRent = 450,
            ListingType = ListingType.ForRent,
            Status = PropertyStatus.Available
        };

        _aptRepoMock.Setup(r => r.GetByIdAsync(propertyId)).ReturnsAsync(apt);

        var activeRentals = new List<Rental>().AsQueryable();
        _rentalRepoMock.Setup(r => r.Query()).Returns(activeRentals);

        // Act
        var res = await _service.CreateAsync(propertyId, tenantId, DateTime.UtcNow, null, 450);

        // Assert
        res.IsSuccess.Should().BeTrue();
        res.Data.Should().NotBeNull();
        res.Data!.TenantId.Should().Be(tenantId);
        res.Data.LandlordId.Should().Be(landlordId);
        res.Data.MonthlyPrice.Should().Be(450);
        res.Data.IsActive.Should().BeTrue();
        res.StatusCode.Should().Be(201);
    }
}
