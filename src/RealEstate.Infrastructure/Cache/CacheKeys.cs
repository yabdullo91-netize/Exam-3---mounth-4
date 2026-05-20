namespace RealEstate.Infrastructure.Cache;

public static class CacheKeys
{
    public static string HavliById(Guid id)      => $"havli:{id}";
    public static string HavliList(string hash)  => $"havli:list:{hash}";
    public static string DomById(Guid id)        => $"dom:{id}";
    public static string DomList(string hash)    => $"dom:list:{hash}";
    public static string AptById(Guid id)        => $"apt:{id}";
    public static string AptList(string hash)    => $"apt:list:{hash}";
    public static string Prices(Guid propertyId) => $"prices:{propertyId}";
    public static string MySales(string userId)  => $"sales:my:{userId}";
    public static string RentalsActive           => "rentals:active";
}
