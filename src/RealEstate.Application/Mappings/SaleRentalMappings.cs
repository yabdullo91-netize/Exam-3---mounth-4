using RealEstate.Application.DTOs.Sale;
using RealEstate.Application.DTOs.Rental;
using RealEstate.Application.DTOs.Price;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Mappings;

public static class SaleRentalMappings
{
    public static SaleDto ToDto(this Sale e) => new()
    {
        Id = e.Id,
        PropertyId = e.PropertyId,
        SellerId = e.SellerId,
        BuyerId = e.BuyerId,
        AgreePrice = e.AgreePrice,
        Status = e.Status.ToString()
    };

    public static RentalDto ToDto(this Rental e) => new()
    {
        Id = e.Id,
        PropertyId = e.PropertyId,
        LandlordId = e.LandlordId,
        TenantId = e.TenantId,
        MonthlyPrice = e.MonthlyPrice,
        IsActive = e.IsActive
    };

    public static PriceDto ToDto(this Price e) => new()
    {
        Id = e.Id,
        PropertyId = e.PropertyId,
        Amount = e.Amount,
        Currency = e.Currency,
        RecordedAt = e.RecordedAt
    };

    public static Sale ToEntity(this SaleCreateDto dto, string buyerId, string sellerId, decimal agreePrice) => new()
    {
        PropertyId = dto.PropertyId,
        BuyerId = buyerId,
        SellerId = sellerId,
        AgreePrice = agreePrice,
        Status = RealEstate.Domain.Enums.SaleStatus.Pending,
        Notes = dto.Notes
    };

    public static Rental ToEntity(this RentalCreateDto dto, string tenantId, string landlordId, decimal monthlyPrice, bool utilitiesIncluded) => new()
    {
        PropertyId = dto.PropertyId,
        TenantId = tenantId,
        LandlordId = landlordId,
        MonthlyPrice = monthlyPrice,
        StartDate = dto.StartDate,
        EndDate = dto.EndDate,
        IsActive = true,
        UtilitiesIncluded = utilitiesIncluded
    };

    public static Price ToEntity(this PriceCreateDto dto) => new()
    {
        PropertyId = dto.PropertyId,
        Amount = dto.Amount,
        Currency = dto.Currency,
        ListingType = dto.ListingType.ToString(),
        RecordedAt = DateTime.UtcNow
    };
}

