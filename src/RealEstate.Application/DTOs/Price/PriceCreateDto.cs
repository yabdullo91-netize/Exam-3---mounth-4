using RealEstate.Domain.Enums;

namespace RealEstate.Application.DTOs.Price;

public class PriceCreateDto
{
    public int PropertyId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "TJS";
    public ListingType ListingType { get; set; }
}

