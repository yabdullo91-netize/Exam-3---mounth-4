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

public class DomApartmentService : IDomApartmentService
{
    private readonly IDomApartmentRepository _repo;
    private readonly ICacheService _cache;
    private readonly IValidator<DomApartmentCreateDto> _validator;
    private readonly IMapper _mapper;

    public DomApartmentService(IDomApartmentRepository repo, ICacheService cache, IValidator<DomApartmentCreateDto> validator, IMapper mapper)
    {
        _repo = repo;
        _cache = cache;
        _validator = validator;
        _mapper = mapper;
    }

    private string ComputeHash(DomFilterDto filter)
    {
        return $"{filter.ListingType}_{filter.MinPrice}_{filter.MaxPrice}_{filter.MinArea}_{filter.MaxArea}_{filter.MinRooms}_{filter.MaxRooms}_{filter.MinFloor}_{filter.MaxFloor}_{filter.Entrance?.ToLower()}_{filter.HasBalcony}_{filter.HasElevator}_{filter.Region?.ToLower()}_{filter.District?.ToLower()}_{filter.Status}_{filter.SortBy}_{filter.PageNumber}_{filter.PageSize}";
    }

    public async Task<GenericResponse<PagedResult<DomApartmentDto>>> GetFilteredAsync(DomFilterDto filter)
    {
        var hash = ComputeHash(filter);
        var cacheKey = $"dom:list:{hash}";
        var cached = _cache.Get<PagedResult<DomApartmentDto>>(cacheKey);
        if (cached != null)
        {
            return GenericResponse<PagedResult<DomApartmentDto>>.Success(cached);
        }

        var query = _repo.Query();

        // Apply filters
        if (filter.ListingType.HasValue) query = query.Where(x => x.ListingType == filter.ListingType.Value);
        if (filter.MinPrice.HasValue) query = query.Where(x => x.Price >= filter.MinPrice.Value);
        if (filter.MaxPrice.HasValue) query = query.Where(x => x.Price <= filter.MaxPrice.Value);
        if (filter.MinArea.HasValue) query = query.Where(x => x.Area >= filter.MinArea.Value);
        if (filter.MaxArea.HasValue) query = query.Where(x => x.Area <= filter.MaxArea.Value);
        if (filter.MinRooms.HasValue) query = query.Where(x => x.Rooms >= filter.MinRooms.Value);
        if (filter.MaxRooms.HasValue) query = query.Where(x => x.Rooms <= filter.MaxRooms.Value);
        if (filter.MinFloor.HasValue) query = query.Where(x => x.Floor >= filter.MinFloor.Value);
        if (filter.MaxFloor.HasValue) query = query.Where(x => x.Floor <= filter.MaxFloor.Value);
        if (!string.IsNullOrEmpty(filter.Entrance)) query = query.Where(x => x.Entrance.ToLower().Contains(filter.Entrance.ToLower()));
        if (filter.HasBalcony.HasValue) query = query.Where(x => x.HasBalcony == filter.HasBalcony.Value);
        if (filter.HasElevator.HasValue) query = query.Where(x => x.HasElevator == filter.HasElevator.Value);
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
        var dtos = _mapper.Map<List<DomApartmentDto>>(items);

        var result = new PagedResult<DomApartmentDto>(dtos, totalCount, pageNumber, pageSize);

        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(10));

        return GenericResponse<PagedResult<DomApartmentDto>>.Success(result);
    }

    public async Task<GenericResponse<DomApartmentDto>> GetByIdAsync(int id)
    {
        var cacheKey = $"dom:{id}";
        var cached = _cache.Get<DomApartmentDto>(cacheKey);
        if (cached != null)
        {
            return GenericResponse<DomApartmentDto>.Success(cached);
        }

        var e = await _repo.GetByIdAsync(id);
        if (e == null) throw new NotFoundException("DomApartment СЃ С‚Р°РєРёРј ID РЅРµ РЅР°Р№РґРµРЅ");

        var dto = _mapper.Map<DomApartmentDto>(e);
        _cache.Set(cacheKey, dto, TimeSpan.FromMinutes(30));

        return GenericResponse<DomApartmentDto>.Success(dto);
    }

    public async Task<GenericResponse<DomApartmentDto>> CreateAsync(DomApartmentCreateDto dto, string sellerId)
    {
        var valRes = await _validator.ValidateAsync(dto);
        if (!valRes.IsValid)
        {
            throw new RealEstate.Domain.Common.ValidationException(valRes.Errors.Select(x => x.ErrorMessage).ToList());
        }

        var e = _mapper.Map<DomApartment>(dto);
        e.SellerId = sellerId;
        await _repo.AddAsync(e);

        // Invalidate lists
        _cache.RemoveByPrefix("dom:list");

        return GenericResponse<DomApartmentDto>.Success(_mapper.Map<DomApartmentDto>(e), 201);
    }

    public async Task<GenericResponse<DomApartmentDto>> UpdateAsync(int id, DomApartmentUpdateDto dto, string sellerId)
    {
        var e = await _repo.GetByIdAsync(id);
        if (e == null) throw new NotFoundException("DomApartment СЃ С‚Р°РєРёРј ID РЅРµ РЅР°Р№РґРµРЅ");
        if (e.SellerId != sellerId) throw new ForbiddenException("Р”РѕСЃС‚СѓРї Р·Р°РїСЂРµС‰РµРЅ. Р’С‹ РЅРµ СЏРІР»СЏРµС‚РµСЃСЊ РІР»Р°РґРµР»СЊС†РµРј СЌС‚РѕРіРѕ РѕР±СЉСЏРІР»РµРЅРёСЏ");
        
        _mapper.Map(dto, e);
        e.UpdatedAt = DateTime.UtcNow;
        await _repo.UpdateAsync(e);

        // Invalidate caches
        _cache.Remove($"dom:{id}");
        _cache.RemoveByPrefix("dom:list");

        return GenericResponse<DomApartmentDto>.Success(_mapper.Map<DomApartmentDto>(e));
    }

    public async Task<GenericResponse<bool>> DeleteAsync(int id, string sellerId)
    {
        var e = await _repo.GetByIdAsync(id);
        if (e == null) throw new NotFoundException("DomApartment СЃ С‚Р°РєРёРј ID РЅРµ РЅР°Р№РґРµРЅ");
        if (e.SellerId != sellerId) throw new ForbiddenException("Р”РѕСЃС‚СѓРї Р·Р°РїСЂРµС‰РµРЅ. Р’С‹ РЅРµ СЏРІР»СЏРµС‚РµСЃСЊ РІР»Р°РґРµР»СЊС†РµРј СЌС‚РѕРіРѕ РѕР±СЉСЏРІР»РµРЅРёСЏ");
        
        await _repo.DeleteAsync(e);

        // Invalidate caches
        _cache.Remove($"dom:{id}");
        _cache.RemoveByPrefix("dom:list");

        return GenericResponse<bool>.Success(true);
    }

    public async Task<GenericResponse<List<DomApartmentDto>>> GetMyListingsAsync(string sellerId)
    {
        var items = await _repo.Query().Where(x => x.SellerId == sellerId).ToListAsync();
        var dtos = _mapper.Map<List<DomApartmentDto>>(items);
        return GenericResponse<List<DomApartmentDto>>.Success(dtos);
    }
}

