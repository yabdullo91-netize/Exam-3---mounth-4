using RealEstate.Application.DTOs.Price;
using RealEstate.Application.Interfaces.Repositories;
using RealEstate.Application.Interfaces.Services;
using RealEstate.Application.Mappings;
using RealEstate.Domain.Common;

namespace RealEstate.Application.Services;

public class PriceService : IPriceService
{
    private readonly IPriceRepository _priceRepo;
    private readonly ICacheService _cache;

    public PriceService(IPriceRepository priceRepo, ICacheService cache)
    {
        _priceRepo = priceRepo;
        _cache = cache;
    }

    public async Task<GenericResponse<List<PriceDto>>> GetPriceHistoryAsync(int propertyId)
    {
        var cacheKey = $"prices:{propertyId}";
        var cached = _cache.Get<List<PriceDto>>(cacheKey);
        if (cached != null)
        {
            return GenericResponse<List<PriceDto>>.Success(cached);
        }

        var prices = await _priceRepo.GetHistoryAsync(propertyId);
        var dtos = prices.Select(x => x.ToDto()).ToList();

        _cache.Set(cacheKey, dtos, TimeSpan.FromMinutes(15));

        return GenericResponse<List<PriceDto>>.Success(dtos);
    }

    public async Task<GenericResponse<PriceDto>> AddPriceRecordAsync(PriceCreateDto dto)
    {
        var entity = dto.ToEntity();
        await _priceRepo.AddAsync(entity);

        // Invalidate cache
        var cacheKey = $"prices:{dto.PropertyId}";
        _cache.Remove(cacheKey);

        return GenericResponse<PriceDto>.Success(entity.ToDto(), 201);
    }
}

