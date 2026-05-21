using AutoMapper;
using RealEstate.Application.DTOs.Price;
using RealEstate.Application.Interfaces.Repositories;
using RealEstate.Application.Interfaces.Services;
using RealEstate.Domain.Common;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Services;

public class PriceService : IPriceService
{
    private readonly IPriceRepository _priceRepo;
    private readonly ICacheService _cache;
    private readonly IMapper _mapper;

    public PriceService(IPriceRepository priceRepo, ICacheService cache, IMapper mapper)
    {
        _priceRepo = priceRepo;
        _cache = cache;
        _mapper = mapper;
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
        var dtos = _mapper.Map<List<PriceDto>>(prices);

        _cache.Set(cacheKey, dtos, TimeSpan.FromMinutes(15));

        return GenericResponse<List<PriceDto>>.Success(dtos);
    }

    public async Task<GenericResponse<PriceDto>> AddPriceRecordAsync(PriceCreateDto dto)
    {
        var entity = _mapper.Map<Price>(dto);
        await _priceRepo.AddAsync(entity);

        // Invalidate cache
        var cacheKey = $"prices:{dto.PropertyId}";
        _cache.Remove(cacheKey);

        return GenericResponse<PriceDto>.Success(_mapper.Map<PriceDto>(entity), 201);
    }
}

