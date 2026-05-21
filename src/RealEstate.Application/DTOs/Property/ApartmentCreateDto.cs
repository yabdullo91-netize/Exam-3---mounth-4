using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace RealEstate.Application.DTOs.Property;

public class ApartmentCreateDto
{
    [JsonPropertyName("заголовок")]
    public string Title { get; set; } = string.Empty;
    
    [JsonPropertyName("описание")]
    public string Description { get; set; } = string.Empty;
    
    [JsonPropertyName("адрес")]
    public string Address { get; set; } = string.Empty;
    
    [JsonPropertyName("район")]
    public string District { get; set; } = string.Empty;
    
    [JsonPropertyName("область")]
    public string Region { get; set; } = string.Empty;
    
    [JsonPropertyName("город")]
    public string City { get; set; } = string.Empty;
    
    [JsonPropertyName("площадь")]
    public double Area { get; set; }
    
    [JsonPropertyName("комнаты")]
    public int Rooms { get; set; }
    
    [JsonPropertyName("есть_ванная")]
    public bool HasBathroom { get; set; }
    
    [JsonPropertyName("есть_туалет")]
    public bool HasToilet { get; set; }
    
    [JsonPropertyName("этаж")]
    public int Floor { get; set; }
    
    [JsonPropertyName("всего_этажей")]
    public int TotalFloors { get; set; }
    
    [JsonPropertyName("подъезд")]
    public string Entrance { get; set; } = string.Empty;
    
    [JsonPropertyName("есть_лифт")]
    public bool HasElevator { get; set; }
    
    [JsonPropertyName("есть_балкон")]
    public bool HasBalcony { get; set; }
    
    [JsonPropertyName("месячная_аренда")]
    public decimal MonthlyRent { get; set; }
    
    [JsonPropertyName("коммунальные_включены")]
    public bool UtilitiesIncluded { get; set; }
    
    [JsonPropertyName("мин_месяцев_аренды")]
    public int MinRentalMonths { get; set; }
    
    [JsonPropertyName("фотографии")]
    public List<string>? ImageUrls { get; set; }
}
