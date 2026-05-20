namespace RealEstate.Application.DTOs.Sale;

public class SaleCreateDto
{
    public Guid PropertyId { get; set; }
    public string? Notes { get; set; }
}
