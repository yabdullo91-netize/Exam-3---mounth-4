namespace RealEstate.Application.DTOs.Sale;

public class SaleDto
{
    public Guid Id { get; set; }
    public Guid PropertyId { get; set; }
    public string SellerId { get; set; } = string.Empty;
    public string BuyerId { get; set; } = string.Empty;
    public decimal AgreePrice { get; set; }
    public string Status { get; set; } = string.Empty;
}
