using System;
using System.Collections.Generic;

namespace RealEstate.Application.DTOs.Property;

public class HavliDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public double Area { get; set; }
    public double LandArea { get; set; }
    public int Rooms { get; set; }
    public bool HasBathroom { get; set; }
    public bool HasToilet { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string ListingType { get; set; } = string.Empty;
    public bool HasGarage { get; set; }
    public bool HasPool { get; set; }
    public bool HasBasement { get; set; }
    public string FenceType { get; set; } = string.Empty;
    public List<string> ImageUrls { get; set; } = new();
    public string SellerId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

