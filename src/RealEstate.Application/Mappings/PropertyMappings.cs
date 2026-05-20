using System;
using System.Collections.Generic;
using System.Linq;
using RealEstate.Application.DTOs.Property;
using RealEstate.Domain.Entities.Property;
using RealEstate.Domain.Enums;

namespace RealEstate.Application.Mappings;

public static class PropertyMappings
{
    public static DomApartmentDto ToDto(this DomApartment e) => new()
    {
        Id = e.Id,
        Title = e.Title,
        Description = e.Description,
        Address = e.Address,
        District = e.District,
        Region = e.Region,
        City = e.City,
        Area = e.Area,
        Rooms = e.Rooms,
        HasBathroom = e.HasBathroom,
        HasToilet = e.HasToilet,
        ImageUrls = e.ImageUrls,
        Price = e.Price,
        Status = e.Status.ToString(),
        Type = e.Type.ToString(),
        ListingType = e.ListingType.ToString(),
        SellerId = e.SellerId,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt,
        Floor = e.Floor,
        TotalFloors = e.TotalFloors,
        Entrance = e.Entrance,
        HasElevator = e.HasElevator,
        HasBalcony = e.HasBalcony
    };

    public static ApartmentDto ToDto(this Apartment e) => new()
    {
        Id = e.Id,
        Title = e.Title,
        Description = e.Description,
        Address = e.Address,
        District = e.District,
        Region = e.Region,
        City = e.City,
        Area = e.Area,
        Rooms = e.Rooms,
        HasBathroom = e.HasBathroom,
        HasToilet = e.HasToilet,
        ImageUrls = e.ImageUrls,
        Price = e.Price,
        Status = e.Status.ToString(),
        Type = e.Type.ToString(),
        ListingType = e.ListingType.ToString(),
        SellerId = e.SellerId,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt,
        Floor = e.Floor,
        TotalFloors = e.TotalFloors,
        Entrance = e.Entrance,
        HasElevator = e.HasElevator,
        HasBalcony = e.HasBalcony,
        MonthlyRent = e.MonthlyRent,
        UtilitiesIncluded = e.UtilitiesIncluded,
        MinRentalMonths = e.MinRentalMonths
    };

    public static DomApartment ToEntity(this DomApartmentCreateDto dto, string sellerId) => new()
    {
        Title = dto.Title,
        Description = dto.Description,
        Address = dto.Address,
        District = dto.District,
        Region = dto.Region,
        City = dto.City,
        Area = dto.Area,
        Rooms = dto.Rooms,
        HasBathroom = dto.HasBathroom,
        HasToilet = dto.HasToilet,
        Floor = dto.Floor,
        TotalFloors = dto.TotalFloors,
        Entrance = dto.Entrance,
        HasElevator = dto.HasElevator,
        HasBalcony = dto.HasBalcony,
        Price = dto.Price,
        ImageUrls = dto.ImageUrls ?? new List<string>(),
        ListingType = ListingType.ForSale,
        Type = PropertyType.DomApartment,
        SellerId = sellerId,
        Status = PropertyStatus.Available
    };

    public static void ApplyUpdate(this DomApartment entity, DomApartmentUpdateDto dto)
    {
        entity.Title = dto.Title;
        entity.Description = dto.Description;
        entity.Address = dto.Address;
        entity.District = dto.District;
        entity.Region = dto.Region;
        entity.City = dto.City;
        entity.Area = dto.Area;
        entity.Rooms = dto.Rooms;
        entity.HasBathroom = dto.HasBathroom;
        entity.HasToilet = dto.HasToilet;
        entity.Floor = dto.Floor;
        entity.TotalFloors = dto.TotalFloors;
        entity.Entrance = dto.Entrance;
        entity.HasElevator = dto.HasElevator;
        entity.HasBalcony = dto.HasBalcony;
        entity.Price = dto.Price;
        entity.ImageUrls = dto.ImageUrls ?? entity.ImageUrls;
        entity.UpdatedAt = DateTime.UtcNow;
    }

    public static Apartment ToEntity(this ApartmentCreateDto dto, string sellerId) => new()
    {
        Title = dto.Title,
        Description = dto.Description,
        Address = dto.Address,
        District = dto.District,
        Region = dto.Region,
        City = dto.City,
        Area = dto.Area,
        Rooms = dto.Rooms,
        HasBathroom = dto.HasBathroom,
        HasToilet = dto.HasToilet,
        Floor = dto.Floor,
        TotalFloors = dto.TotalFloors,
        Entrance = dto.Entrance,
        HasElevator = dto.HasElevator,
        HasBalcony = dto.HasBalcony,
        MonthlyRent = dto.MonthlyRent,
        Price = dto.MonthlyRent, // Use rent as base price field
        UtilitiesIncluded = dto.UtilitiesIncluded,
        MinRentalMonths = dto.MinRentalMonths,
        ImageUrls = dto.ImageUrls ?? new List<string>(),
        ListingType = ListingType.ForRent,
        Type = PropertyType.Apartment,
        SellerId = sellerId,
        Status = PropertyStatus.Available
    };

    public static void ApplyUpdate(this Apartment entity, ApartmentUpdateDto dto)
    {
        entity.Title = dto.Title;
        entity.Description = dto.Description;
        entity.Address = dto.Address;
        entity.District = dto.District;
        entity.Region = dto.Region;
        entity.City = dto.City;
        entity.Area = dto.Area;
        entity.Rooms = dto.Rooms;
        entity.HasBathroom = dto.HasBathroom;
        entity.HasToilet = dto.HasToilet;
        entity.Floor = dto.Floor;
        entity.TotalFloors = dto.TotalFloors;
        entity.Entrance = dto.Entrance;
        entity.HasElevator = dto.HasElevator;
        entity.HasBalcony = dto.HasBalcony;
        entity.MonthlyRent = dto.MonthlyRent;
        entity.Price = dto.MonthlyRent; // Use rent as base price field
        entity.UtilitiesIncluded = dto.UtilitiesIncluded;
        entity.MinRentalMonths = dto.MinRentalMonths;
        entity.ImageUrls = dto.ImageUrls ?? entity.ImageUrls;
        entity.UpdatedAt = DateTime.UtcNow;
    }
}
