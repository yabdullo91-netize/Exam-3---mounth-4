namespace RealEstate.Application.DTOs.Sale;

public class SaleDto
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string SellerId { get; set; } = string.Empty;
    public string BuyerId { get; set; } = string.Empty;
    public decimal AgreePrice { get; set; }
    public string Status { get; set; } = string.Empty;
}

