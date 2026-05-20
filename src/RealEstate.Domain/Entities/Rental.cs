namespace RealEstate.Domain.Entities;

public class Rental : BaseEntity
{
    public Guid PropertyId { get; set; }
    public string LandlordId { get; set; } = string.Empty;
    public string TenantId { get; set; } = string.Empty;
    public decimal MonthlyPrice { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsActive { get; set; } = true;
    public bool UtilitiesIncluded { get; set; }
}
