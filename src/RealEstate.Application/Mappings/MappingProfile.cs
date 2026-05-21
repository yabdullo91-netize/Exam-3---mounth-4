using AutoMapper;
using RealEstate.Application.DTOs.Price;
using RealEstate.Application.DTOs.Property;
using RealEstate.Application.DTOs.Rental;
using RealEstate.Application.DTOs.Sale;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Entities.Property;
using RealEstate.Domain.Enums;

namespace RealEstate.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<DomApartment, DomApartmentDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
            .ForMember(dest => dest.ListingType, opt => opt.MapFrom(src => src.ListingType.ToString()));

        CreateMap<Apartment, ApartmentDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
            .ForMember(dest => dest.ListingType, opt => opt.MapFrom(src => src.ListingType.ToString()));

        CreateMap<Havli, HavliDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
            .ForMember(dest => dest.ListingType, opt => opt.MapFrom(src => src.ListingType.ToString()));

        CreateMap<Sale, SaleDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

        CreateMap<Rental, RentalDto>();
        CreateMap<Price, PriceDto>();

        CreateMap<DomApartmentCreateDto, DomApartment>()
            .ForMember(dest => dest.ImageUrls, opt => opt.MapFrom(src => src.ImageUrls ?? new List<string>()))
            .ForMember(dest => dest.ListingType, opt => opt.MapFrom(_ => ListingType.ForSale))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(_ => PropertyType.DomApartment))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => PropertyStatus.Available));

        CreateMap<DomApartmentUpdateDto, DomApartment>()
            .ForMember(dest => dest.ImageUrls, opt =>
            {
                opt.Condition(src => src.ImageUrls != null);
                opt.MapFrom(src => src.ImageUrls);
            });

        CreateMap<ApartmentCreateDto, Apartment>()
            .ForMember(dest => dest.ImageUrls, opt => opt.MapFrom(src => src.ImageUrls ?? new List<string>()))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.MonthlyRent))
            .ForMember(dest => dest.ListingType, opt => opt.MapFrom(_ => ListingType.ForRent))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(_ => PropertyType.Apartment))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => PropertyStatus.Available));

        CreateMap<ApartmentUpdateDto, Apartment>()
            .ForMember(dest => dest.ImageUrls, opt =>
            {
                opt.Condition(src => src.ImageUrls != null);
                opt.MapFrom(src => src.ImageUrls);
            })
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.MonthlyRent));

        CreateMap<HavliCreateDto, Havli>()
            .ForMember(dest => dest.ImageUrls, opt => opt.MapFrom(src => src.ImageUrls ?? new List<string>()))
            .ForMember(dest => dest.ListingType, opt => opt.MapFrom(_ => ListingType.ForSale))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(_ => PropertyType.Havli))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => PropertyStatus.Available));

        CreateMap<HavliUpdateDto, Havli>()
            .ForMember(dest => dest.ImageUrls, opt =>
            {
                opt.Condition(src => src.ImageUrls != null);
                opt.MapFrom(src => src.ImageUrls);
            });

        CreateMap<PriceCreateDto, Price>()
            .ForMember(dest => dest.ListingType, opt => opt.MapFrom(src => src.ListingType.ToString()))
            .ForMember(dest => dest.RecordedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

        CreateMap<SaleCreateDto, Sale>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => SaleStatus.Pending));

        CreateMap<RentalCreateDto, Rental>()
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true));
    }
}
