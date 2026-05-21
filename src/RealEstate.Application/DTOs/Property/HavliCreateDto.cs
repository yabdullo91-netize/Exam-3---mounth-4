using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace RealEstate.Application.DTOs.Property;

public class HavliCreateDto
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
    
    [JsonPropertyName("площадь_участка")]
    public double LandArea { get; set; }
    
    [JsonPropertyName("комнаты")]
    public int Rooms { get; set; }
    
    [JsonPropertyName("есть_ванная")]
    public bool HasBathroom { get; set; }
    
    [JsonPropertyName("есть_туалет")]
    public bool HasToilet { get; set; }
    
    [JsonPropertyName("цена")]
    public decimal Price { get; set; }
    
    [JsonPropertyName("есть_гараж")]
    public bool HasGarage { get; set; }
    
    [JsonPropertyName("есть_бассейн")]
    public bool HasPool { get; set; }
    
    [JsonPropertyName("есть_подвал")]
    public bool HasBasement { get; set; }
    
    [JsonPropertyName("тип_забора")]
    public string FenceType { get; set; } = string.Empty;
    
    [JsonPropertyName("фотографии")]
    public List<string>? ImageUrls { get; set; }
}
