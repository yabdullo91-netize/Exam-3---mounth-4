namespace RealEstate.Domain.Entities;

public class Price : BaseEntity
{
    public int PropertyId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "TJS";
    public string ListingType { get; set; } = string.Empty;
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
}

