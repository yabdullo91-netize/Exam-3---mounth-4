using System;
using System.Collections.Generic;
using System.Linq;
using RealEstate.Domain.Entities.Property;
using RealEstate.Domain.Enums;
using RealEstate.Application.DTOs.Property;

namespace RealEstate.Application.Mappings;

public static class HavliMappings
{
    public static HavliDto ToDto(this Havli entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        Description = entity.Description,
        Address = entity.Address,
        District = entity.District,
        Region = entity.Region,
        City = entity.City,
        Area = entity.Area,
        LandArea = entity.LandArea,
        Rooms = entity.Rooms,
        HasBathroom = entity.HasBathroom,
        HasToilet = entity.HasToilet,
        Price = entity.Price,
        Status = entity.Status.ToString(),
        Type = entity.Type.ToString(),
        ListingType = entity.ListingType.ToString(),
        HasGarage = entity.HasGarage,
        HasPool = entity.HasPool,
        HasBasement = entity.HasBasement,
        FenceType = entity.FenceType,
        ImageUrls = entity.ImageUrls,
        SellerId = entity.SellerId,
        CreatedAt = entity.CreatedAt,
        UpdatedAt = entity.UpdatedAt
    };

    public static Havli ToEntity(this HavliCreateDto dto, string sellerId) => new()
    {
        Title = dto.Title,
        Description = dto.Description,
        Address = dto.Address,
        District = dto.District,
        Region = dto.Region,
        City = dto.City,
        Area = dto.Area,
        LandArea = dto.LandArea,
        Rooms = dto.Rooms,
        HasBathroom = dto.HasBathroom,
        HasToilet = dto.HasToilet,
        Price = dto.Price,
        HasGarage = dto.HasGarage,
        HasPool = dto.HasPool,
        HasBasement = dto.HasBasement,
        FenceType = dto.FenceType,
        ImageUrls = dto.ImageUrls ?? new List<string>(),
        Status = PropertyStatus.Available,
        ListingType = ListingType.ForSale,
        Type = PropertyType.Havli,
        SellerId = sellerId
    };

    public static void ApplyUpdate(this Havli entity, HavliUpdateDto dto)
    {
        entity.Title = dto.Title;
        entity.Description = dto.Description;
        entity.Address = dto.Address;
        entity.District = dto.District;
        entity.Region = dto.Region;
        entity.City = dto.City;
        entity.Area = dto.Area;
        entity.LandArea = dto.LandArea;
        entity.Rooms = dto.Rooms;
        entity.HasBathroom = dto.HasBathroom;
        entity.HasToilet = dto.HasToilet;
        entity.Price = dto.Price;
        entity.HasGarage = dto.HasGarage;
        entity.HasPool = dto.HasPool;
        entity.HasBasement = dto.HasBasement;
        entity.FenceType = dto.FenceType;
        entity.ImageUrls = dto.ImageUrls ?? entity.ImageUrls;
        entity.UpdatedAt = DateTime.UtcNow;
    }

    public static List<HavliDto> ToDtoList(this IEnumerable<Havli> list)
        => list.Select(x => x.ToDto()).ToList();
}
