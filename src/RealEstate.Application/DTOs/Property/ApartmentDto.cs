using System;
using System.Collections.Generic;

namespace RealEstate.Application.DTOs.Property;

public class ApartmentDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public double Area { get; set; }
    public int Rooms { get; set; }
    public bool HasBathroom { get; set; }
    public bool HasToilet { get; set; }
    public List<string> ImageUrls { get; set; } = new();
    public decimal Price { get; set; } // Map base Price field
    public string Status { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string ListingType { get; set; } = string.Empty;
    public string SellerId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public int Floor { get; set; }
    public int TotalFloors { get; set; }
    public string Entrance { get; set; } = string.Empty;
    public bool HasElevator { get; set; }
    public bool HasBalcony { get; set; }
    public decimal MonthlyRent { get; set; }
    public bool UtilitiesIncluded { get; set; }
    public int MinRentalMonths { get; set; }
}
