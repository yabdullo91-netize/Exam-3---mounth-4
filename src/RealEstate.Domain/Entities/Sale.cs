using RealEstate.Domain.Enums;

namespace RealEstate.Domain.Entities;

public class Sale : BaseEntity
{
    public Guid PropertyId { get; set; }
    public string SellerId { get; set; } = string.Empty;
    public string BuyerId { get; set; } = string.Empty;
    public decimal AgreePrice { get; set; }
    public SaleStatus Status { get; set; } = SaleStatus.Pending;
    public DateTime? SaleDate { get; set; }
    public string? Notes { get; set; }
}
