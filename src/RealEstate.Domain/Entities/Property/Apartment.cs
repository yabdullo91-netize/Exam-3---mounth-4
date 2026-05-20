namespace RealEstate.Domain.Entities.Property;

public class Apartment : Property
{
    public int Floor { get; set; }
    public int TotalFloors { get; set; }
    public string Entrance { get; set; } = string.Empty;
    public bool HasElevator { get; set; }
    public bool HasBalcony { get; set; }
    public decimal MonthlyRent { get; set; }
    public bool UtilitiesIncluded { get; set; }
    public int MinRentalMonths { get; set; }

    public Apartment()
    {
        ListingType = RealEstate.Domain.Enums.ListingType.ForRent;
        Type = RealEstate.Domain.Enums.PropertyType.Apartment;
    }
}
