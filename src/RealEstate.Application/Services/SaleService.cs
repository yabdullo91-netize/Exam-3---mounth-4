using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using RealEstate.Application.DTOs.Sale;
using RealEstate.Application.Interfaces.Services;
using RealEstate.Domain.Common;
using RealEstate.Domain.Entities;
using RealEstate.Application.Interfaces.Repositories;
using RealEstate.Domain.Enums;

namespace RealEstate.Application.Services;

public class SaleService : ISaleService
{
    private readonly ISaleRepository _saleRepo;
    private readonly IHavliRepository _havliRepo;
    private readonly IDomApartmentRepository _domRepo;
    private readonly IApartmentRepository _aptRepo;
    private readonly ICacheService _cache;
    private readonly IMapper _mapper;

    public SaleService(
        ISaleRepository saleRepo,
        IHavliRepository havliRepo,
        IDomApartmentRepository domRepo,
        IApartmentRepository aptRepo,
        ICacheService cache,
        IMapper mapper)
    {
        _saleRepo = saleRepo;
        _havliRepo = havliRepo;
        _domRepo = domRepo;
        _aptRepo = aptRepo;
        _cache = cache;
        _mapper = mapper;
    }

    public async Task<GenericResponse<SaleDto>> CreateAsync(int propertyId, string buyerId)
    {
        var prop = await GetPropertyDetailsAsync(propertyId);
        if (!prop.Exists)
        {
            throw new NotFoundException("РќРµРґРІРёР¶РёРјРѕСЃС‚СЊ РЅРµ РЅР°Р№РґРµРЅР°");
        }

        if (prop.Status != PropertyStatus.Available)
        {
            throw new ValidationException("РќРµРґРІРёР¶РёРјРѕСЃС‚СЊ РЅРµ РґРѕСЃС‚СѓРїРЅР° РґР»СЏ РїСЂРѕРґР°Р¶Рё");
        }

        if (prop.ListingType != ListingType.ForSale)
        {
            throw new ValidationException("РќРµРґРІРёР¶РёРјРѕСЃС‚СЊ РЅРµ РІС‹СЃС‚Р°РІР»РµРЅР° РЅР° РїСЂРѕРґР°Р¶Сѓ");
        }

        if (prop.SellerId == buyerId)
        {
            throw new ValidationException("Р’С‹ РЅРµ РјРѕР¶РµС‚Рµ РєСѓРїРёС‚СЊ СЃРѕР±СЃС‚РІРµРЅРЅСѓСЋ РЅРµРґРІРёР¶РёРјРѕСЃС‚СЊ");
        }

        var sale = new Sale
        {
            PropertyId = propertyId,
            BuyerId = buyerId,
            SellerId = prop.SellerId ?? string.Empty,
            AgreePrice = prop.Price,
            Status = SaleStatus.Pending,
            Notes = "РџРѕРєСѓРїРєР° РЅРµРґРІРёР¶РёРјРѕСЃС‚Рё"
        };

        await _saleRepo.AddAsync(sale);

        // Update Property Status to Pending or keep Available?
        // Usually, in a sale booking it is nice to update status or keep available until completed.
        // Let's keep it Available (or we can change to Sold on complete).

        // Invalidate caching
        InvalidatePropertyCache(propertyId);

        return GenericResponse<SaleDto>.Success(_mapper.Map<SaleDto>(sale), 201);
    }

    public async Task<GenericResponse<bool>> CompleteAsync(int saleId, string sellerId)
    {
        var sale = await _saleRepo.GetByIdAsync(saleId);
        if (sale == null)
        {
            throw new NotFoundException("РЎРґРµР»РєР° РЅРµ РЅР°Р№РґРµРЅР°");
        }

        if (sale.SellerId != sellerId)
        {
            throw new ForbiddenException("Р”РѕСЃС‚СѓРї Р·Р°РїСЂРµС‰РµРЅ. Р’С‹ РЅРµ СЏРІР»СЏРµС‚РµСЃСЊ РїСЂРѕРґР°РІС†РѕРј РІ СЌС‚РѕР№ СЃРґРµР»РєРµ");
        }

        if (sale.Status == SaleStatus.Completed)
        {
            throw new ValidationException("РЎРґРµР»РєР° СѓР¶Рµ Р·Р°РІРµСЂС€РµРЅР°");
        }

        if (sale.Status == SaleStatus.Cancelled)
        {
            throw new ValidationException("РќРµР»СЊР·СЏ Р·Р°РІРµСЂС€РёС‚СЊ РѕС‚РјРµРЅРµРЅРЅСѓСЋ СЃРґРµР»РєСѓ");
        }

        sale.Status = SaleStatus.Completed;
        sale.SaleDate = DateTime.UtcNow;
        await _saleRepo.UpdateAsync(sale);

        // Update Property Status to Sold
        await UpdatePropertyStatusAsync(sale.PropertyId, PropertyStatus.Sold);

        // Invalidate cache
        InvalidatePropertyCache(sale.PropertyId);

        return GenericResponse<bool>.Success(true);
    }

    public async Task<GenericResponse<List<SaleDto>>> GetAllSalesAsync()
    {
        var sales = _saleRepo.Query().ToList();
        var dtos = _mapper.Map<List<SaleDto>>(sales);
        return GenericResponse<List<SaleDto>>.Success(dtos);
    }

    public async Task<GenericResponse<SaleDto>> GetSaleByIdAsync(int id, string userId, bool isAdmin)
    {
        var sale = await _saleRepo.GetByIdAsync(id);
        if (sale == null)
        {
            throw new NotFoundException("РЎРґРµР»РєР° РЅРµ РЅР°Р№РґРµРЅР°");
        }

        if (!isAdmin && sale.BuyerId != userId && sale.SellerId != userId)
        {
            throw new ForbiddenException("Р”РѕСЃС‚СѓРї Р·Р°РїСЂРµС‰РµРЅ. Р’С‹ РЅРµ СЏРІР»СЏРµС‚РµСЃСЊ СѓС‡Р°СЃС‚РЅРёРєРѕРј СЌС‚РѕР№ СЃРґРµР»РєРё");
        }

        return GenericResponse<SaleDto>.Success(_mapper.Map<SaleDto>(sale));
    }

    public async Task<GenericResponse<bool>> CancelAsync(int saleId, string userId, bool isAdmin)
    {
        var sale = await _saleRepo.GetByIdAsync(saleId);
        if (sale == null)
        {
            throw new NotFoundException("РЎРґРµР»РєР° РЅРµ РЅР°Р№РґРµРЅР°");
        }

        if (!isAdmin && sale.BuyerId != userId && sale.SellerId != userId)
        {
            throw new ForbiddenException("Р”РѕСЃС‚СѓРї Р·Р°РїСЂРµС‰РµРЅ. РўРѕР»СЊРєРѕ СѓС‡Р°СЃС‚РЅРёРєРё СЃРґРµР»РєРё РёР»Рё Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ РјРѕРіСѓС‚ РѕС‚РјРµРЅРёС‚СЊ РµС‘");
        }

        if (sale.Status == SaleStatus.Cancelled)
        {
            throw new ValidationException("РЎРґРµР»РєР° СѓР¶Рµ РѕС‚РјРµРЅРµРЅР°");
        }

        sale.Status = SaleStatus.Cancelled;
        await _saleRepo.UpdateAsync(sale);

        // Revert property status to Available
        await UpdatePropertyStatusAsync(sale.PropertyId, PropertyStatus.Available);

        InvalidatePropertyCache(sale.PropertyId);

        return GenericResponse<bool>.Success(true);
    }

    public async Task<GenericResponse<List<SaleDto>>> GetMyPurchasesAsync(string buyerId)
    {
        var sales = _saleRepo.Query().Where(s => s.BuyerId == buyerId).ToList();
        var dtos = _mapper.Map<List<SaleDto>>(sales);
        return GenericResponse<List<SaleDto>>.Success(dtos);
    }

    public async Task<GenericResponse<List<SaleDto>>> GetMySalesAsync(string sellerId)
    {
        var sales = _saleRepo.Query().Where(s => s.SellerId == sellerId).ToList();
        var dtos = _mapper.Map<List<SaleDto>>(sales);
        return GenericResponse<List<SaleDto>>.Success(dtos);
    }

    private async Task<(bool Exists, string? SellerId, decimal Price, ListingType ListingType, PropertyStatus Status)> GetPropertyDetailsAsync(int id)
    {
        var havli = await _havliRepo.GetByIdAsync(id);
        if (havli != null) return (true, havli.SellerId, havli.Price, havli.ListingType, havli.Status);

        var dom = await _domRepo.GetByIdAsync(id);
        if (dom != null) return (true, dom.SellerId, dom.Price, dom.ListingType, dom.Status);

        var apt = await _aptRepo.GetByIdAsync(id);
        if (apt != null) return (true, apt.SellerId, apt.Price, apt.ListingType, apt.Status);

        return (false, null, 0, ListingType.ForSale, PropertyStatus.Available);
    }

    private async Task UpdatePropertyStatusAsync(int id, PropertyStatus status)
    {
        var havli = await _havliRepo.GetByIdAsync(id);
        if (havli != null)
        {
            havli.Status = status;
            await _havliRepo.UpdateAsync(havli);
            return;
        }

        var dom = await _domRepo.GetByIdAsync(id);
        if (dom != null)
        {
            dom.Status = status;
            await _domRepo.UpdateAsync(dom);
            return;
        }

        var apt = await _aptRepo.GetByIdAsync(id);
        if (apt != null)
        {
            apt.Status = status;
            await _aptRepo.UpdateAsync(apt);
            return;
        }
    }

    private void InvalidatePropertyCache(int propertyId)
    {
        _cache.Remove($"havli:{propertyId}");
        _cache.Remove($"dom:{propertyId}");
        _cache.Remove($"apt:{propertyId}");
        _cache.RemoveByPrefix("havli:list");
        _cache.RemoveByPrefix("dom:list");
        _cache.RemoveByPrefix("apt:list");
    }
}

