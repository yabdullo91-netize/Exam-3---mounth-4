using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using RealEstate.Application.DTOs.Filter;
using RealEstate.Application.DTOs.Property;
using RealEstate.Application.Interfaces.Repositories;
using RealEstate.Application.Interfaces.Services;
using RealEstate.Domain.Common;
using RealEstate.Domain.Entities.Property;
using RealEstate.Domain.Enums;

namespace RealEstate.Application.Services;

public class HavliService : IHavliService
{
    private readonly IHavliRepository _repo;
    private readonly ICacheService _cache;
    private readonly IValidator<HavliCreateDto> _validator;
    private readonly IMapper _mapper;

    public HavliService(IHavliRepository repo, ICacheService cache, IValidator<HavliCreateDto> validator, IMapper mapper)
    {
        _repo = repo;
        _cache = cache;
        _validator = validator;
        _mapper = mapper;
    }

    private string ComputeHash(HavliFilterDto filter)
    {
        return $"{filter.MinPrice}_{filter.MaxPrice}_{filter.MinArea}_{filter.MaxArea}_{filter.MinLandArea}_{filter.MaxLandArea}_{filter.MinRooms}_{filter.MaxRooms}_{filter.HasGarage}_{filter.HasPool}_{filter.Region?.ToLower()}_{filter.District?.ToLower()}_{filter.Status}_{filter.SortBy}_{filter.PageNumber}_{filter.PageSize}";
    }

    public async Task<GenericResponse<PagedResult<HavliDto>>> GetFilteredAsync(HavliFilterDto filter)
    {
        var hash = ComputeHash(filter);
        var cacheKey = $"havli:list:{hash}";
        var cached = _cache.Get<PagedResult<HavliDto>>(cacheKey);
        if (cached != null)
        {
            return GenericResponse<PagedResult<HavliDto>>.Success(cached);
        }

        var query = _repo.Query();

        // Apply filters
        if (filter.MinPrice.HasValue) query = query.Where(x => x.Price >= filter.MinPrice.Value);
        if (filter.MaxPrice.HasValue) query = query.Where(x => x.Price <= filter.MaxPrice.Value);
        if (filter.MinArea.HasValue) query = query.Where(x => x.Area >= filter.MinArea.Value);
        if (filter.MaxArea.HasValue) query = query.Where(x => x.Area <= filter.MaxArea.Value);
        if (filter.MinLandArea.HasValue) query = query.Where(x => x.LandArea >= filter.MinLandArea.Value);
        if (filter.MaxLandArea.HasValue) query = query.Where(x => x.LandArea <= filter.MaxLandArea.Value);
        if (filter.MinRooms.HasValue) query = query.Where(x => x.Rooms >= filter.MinRooms.Value);
        if (filter.MaxRooms.HasValue) query = query.Where(x => x.Rooms <= filter.MaxRooms.Value);
        if (filter.HasGarage.HasValue) query = query.Where(x => x.HasGarage == filter.HasGarage.Value);
        if (filter.HasPool.HasValue) query = query.Where(x => x.HasPool == filter.HasPool.Value);
        if (!string.IsNullOrEmpty(filter.Region)) query = query.Where(x => x.Region.ToLower().Contains(filter.Region.ToLower()));
        if (!string.IsNullOrEmpty(filter.District)) query = query.Where(x => x.District.ToLower().Contains(filter.District.ToLower()));
        if (filter.Status.HasValue) query = query.Where(x => x.Status == filter.Status.Value);

        // Sorting
        query = filter.SortBy switch
        {
            "price_asc" => query.OrderBy(x => x.Price),
            "price_desc" => query.OrderByDescending(x => x.Price),
            "newest" => query.OrderByDescending(x => x.CreatedAt),
            "oldest" => query.OrderBy(x => x.CreatedAt),
            _ => query.OrderByDescending(x => x.CreatedAt)
        };

        var totalCount = await query.CountAsync();
        
        var pageNumber = filter.PageNumber > 0 ? filter.PageNumber : 1;
        var pageSize = filter.PageSize > 0 ? filter.PageSize : 10;

        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        var dtos = _mapper.Map<List<HavliDto>>(items);

        var result = new PagedResult<HavliDto>(dtos, totalCount, pageNumber, pageSize);

        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(10));

        return GenericResponse<PagedResult<HavliDto>>.Success(result);
    }

    public async Task<GenericResponse<HavliDto>> GetByIdAsync(int id)
    {
        var cacheKey = $"havli:{id}";
        var cached = _cache.Get<HavliDto>(cacheKey);
        if (cached != null)
        {
            return GenericResponse<HavliDto>.Success(cached);
        }

        var entity = await _repo.GetByIdAsync(id);
        if (entity is null) throw new NotFoundException("Havli СЃ С‚Р°РєРёРј ID РЅРµ РЅР°Р№РґРµРЅ");

        var dto = _mapper.Map<HavliDto>(entity);
        _cache.Set(cacheKey, dto, TimeSpan.FromMinutes(30));

        return GenericResponse<HavliDto>.Success(dto);
    }

    public async Task<GenericResponse<HavliDto>> CreateAsync(HavliCreateDto dto, string sellerId)
    {
        var valRes = await _validator.ValidateAsync(dto);
        if (!valRes.IsValid)
        {
            throw new RealEstate.Domain.Common.ValidationException(valRes.Errors.Select(x => x.ErrorMessage).ToList());
        }

        var entity = _mapper.Map<Havli>(dto);
        entity.SellerId = sellerId;
        await _repo.AddAsync(entity);

        // Invalidate lists
        _cache.RemoveByPrefix("havli:list");

        return GenericResponse<HavliDto>.Success(_mapper.Map<HavliDto>(entity), 201);
    }

    public async Task<GenericResponse<HavliDto>> UpdateAsync(int id, HavliUpdateDto dto, string sellerId)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null) throw new NotFoundException("Havli СЃ С‚Р°РєРёРј ID РЅРµ РЅР°Р№РґРµРЅ");
        if (entity.SellerId != sellerId) throw new ForbiddenException("Р”РѕСЃС‚СѓРї Р·Р°РїСЂРµС‰РµРЅ. Р’С‹ РЅРµ СЏРІР»СЏРµС‚РµСЃСЊ РІР»Р°РґРµР»СЊС†РµРј СЌС‚РѕРіРѕ РѕР±СЉСЏРІР»РµРЅРёСЏ");
        
        _mapper.Map(dto, entity);
        entity.UpdatedAt = DateTime.UtcNow;
        await _repo.UpdateAsync(entity);

        // Invalidate caches
        _cache.Remove($"havli:{id}");
        _cache.RemoveByPrefix("havli:list");

        return GenericResponse<HavliDto>.Success(_mapper.Map<HavliDto>(entity));
    }

    public async Task<GenericResponse<bool>> DeleteAsync(int id, string sellerId)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null) throw new NotFoundException("Havli СЃ С‚Р°РєРёРј ID РЅРµ РЅР°Р№РґРµРЅ");
        if (entity.SellerId != sellerId) throw new ForbiddenException("Р”РѕСЃС‚СѓРї Р·Р°РїСЂРµС‰РµРЅ. Р’С‹ РЅРµ СЏРІР»СЏРµС‚РµСЃСЊ РІР»Р°РґРµР»СЊС†РµРј СЌС‚РѕРіРѕ РѕР±СЉСЏРІР»РµРЅРёСЏ");
        
        await _repo.DeleteAsync(entity);

        // Invalidate caches
        _cache.Remove($"havli:{id}");
        _cache.RemoveByPrefix("havli:list");

        return GenericResponse<bool>.Success(true);
    }

    public async Task<GenericResponse<List<HavliDto>>> GetMyListingsAsync(string sellerId)
    {
        var items = await _repo.Query().Where(x => x.SellerId == sellerId).ToListAsync();
        var dtos = _mapper.Map<List<HavliDto>>(items);
        return GenericResponse<List<HavliDto>>.Success(dtos);
    }
}

