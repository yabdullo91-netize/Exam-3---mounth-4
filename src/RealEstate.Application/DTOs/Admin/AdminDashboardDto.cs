namespace RealEstate.Application.DTOs.Admin;

public class AdminDashboardDto
{
    public int TotalProperties { get; set; }
    public int AvailableProperties { get; set; }
    public int SoldProperties { get; set; }
    public int RentedProperties { get; set; }
    public int TotalSalesCount { get; set; }
    public int TotalRentalsCount { get; set; }
    public int TotalUsersCount { get; set; }
}
