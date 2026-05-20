namespace RealEstate.Application.DTOs.Rental;

public class RentalDto
{
    public Guid Id { get; set; }
    public Guid PropertyId { get; set; }
    public string LandlordId { get; set; } = string.Empty;
    public string TenantId { get; set; } = string.Empty;
    public decimal MonthlyPrice { get; set; }
    public bool IsActive { get; set; }
}
