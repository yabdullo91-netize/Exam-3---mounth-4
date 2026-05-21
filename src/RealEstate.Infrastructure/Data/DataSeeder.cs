using Microsoft.EntityFrameworkCore;
using RealEstate.Domain.Entities.Property;
using RealEstate.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RealEstate.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // Add 10 Havli (Houses/Yards)
        if (!await context.Havlis.AnyAsync())
        {
            var havlis = new List<Havli>();
            for (int i = 1; i <= 10; i++)
            {
                havlis.Add(new Havli
                {
                    Title = $"Уютный двор {i}",
                    Description = $"Просторный дом с большим двором, идеально подходит для семьи. Номер {i}.",
                    Address = $"Улица Мира {i}",
                    District = "Центральный",
                    Region = "Душанбе",
                    City = "Душанбе",
                    Area = 150 + (i * 10),
                    Rooms = 4 + (i % 3),
                    HasBathroom = true,
                    HasToilet = true,
                    Price = 50000 + (i * 5000),
                    Status = PropertyStatus.Available,
                    Type = PropertyType.Havli,
                    ListingType = ListingType.ForSale,
                    SellerId = "system",
                    LandArea = 300 + (i * 20),
                    HasGarage = i % 2 == 0,
                    HasPool = i % 3 == 0,
                    HasBasement = true,
                    FenceType = "Кирпичный",
                    ImageUrls = new List<string> { "https://example.com/house.jpg" }
                });
            }
            await context.Havlis.AddRangeAsync(havlis);
        }

        // Add 10 DomApartment (Apartments for Sale)
        if (!await context.DomApartments.AnyAsync())
        {
            var domApartments = new List<DomApartment>();
            for (int i = 1; i <= 10; i++)
            {
                domApartments.Add(new DomApartment
                {
                    Title = $"Элитная квартира {i}",
                    Description = $"Светлая и теплая квартира в новостройке на {i} этаже.",
                    Address = $"Проспект Сомони {i}",
                    District = "Исмоили Сомони",
                    Region = "Душанбе",
                    City = "Душанбе",
                    Area = 60 + (i * 5),
                    Rooms = 2 + (i % 2),
                    HasBathroom = true,
                    HasToilet = true,
                    Price = 30000 + (i * 2000),
                    Status = PropertyStatus.Available,
                    Type = PropertyType.DomApartment,
                    ListingType = ListingType.ForSale,
                    SellerId = "system",
                    Floor = i,
                    TotalFloors = 12,
                    Entrance = "1",
                    HasElevator = true,
                    HasBalcony = true,
                    ImageUrls = new List<string> { "https://example.com/apartment.jpg" }
                });
            }
            await context.DomApartments.AddRangeAsync(domApartments);
        }

        // Add 10 Apartment (Apartments for Rent)
        if (!await context.Apartments.AnyAsync())
        {
            var rentals = new List<Apartment>();
            for (int i = 1; i <= 10; i++)
            {
                rentals.Add(new Apartment
                {
                    Title = $"Арендная квартира {i}",
                    Description = $"Отличная квартира для долгосрочной аренды, всё включено.",
                    Address = $"Улица Рудаки {i}",
                    District = "Шохмансур",
                    Region = "Душанбе",
                    City = "Душанбе",
                    Area = 50 + (i * 4),
                    Rooms = 2,
                    HasBathroom = true,
                    HasToilet = true,
                    Price = 500 + (i * 50),
                    MonthlyRent = 500 + (i * 50),
                    Status = PropertyStatus.Available,
                    Type = PropertyType.Apartment,
                    ListingType = ListingType.ForRent,
                    SellerId = "system",
                    Floor = i % 5 + 1,
                    TotalFloors = 9,
                    Entrance = "2",
                    HasElevator = true,
                    HasBalcony = i % 2 == 0,
                    UtilitiesIncluded = true,
                    MinRentalMonths = 6,
                    ImageUrls = new List<string> { "https://example.com/rent.jpg" }
                });
            }
            await context.Apartments.AddRangeAsync(rentals);
        }

        await context.SaveChangesAsync();
    }
}
