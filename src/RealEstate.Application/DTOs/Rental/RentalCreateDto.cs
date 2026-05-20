namespace RealEstate.Application.DTOs.Rental;

public class RentalCreateDto
{
    public Guid PropertyId { get; set; }
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime? EndDate { get; set; }
}
