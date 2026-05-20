namespace RealEstate.Application.DTOs.Price;

public class PriceDto
{
    public Guid Id { get; set; }
    public Guid PropertyId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTime RecordedAt { get; set; }
}
