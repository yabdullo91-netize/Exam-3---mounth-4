using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RealEstate.Application.DTOs.Rental;
using RealEstate.Application.Interfaces.Services;
using RealEstate.Application.Mappings;
using RealEstate.Domain.Common;
using RealEstate.Domain.Entities;
using RealEstate.Application.Interfaces.Repositories;
using RealEstate.Domain.Enums;

namespace RealEstate.Application.Services;

public class RentalService : IRentalService
{
    private readonly IRentalRepository _rentalRepo;
    private readonly IHavliRepository _havliRepo;
    private readonly IDomApartmentRepository _domRepo;
    private readonly IApartmentRepository _aptRepo;
    private readonly ICacheService _cache;

    public RentalService(
        IRentalRepository rentalRepo,
        IHavliRepository havliRepo,
        IDomApartmentRepository domRepo,
        IApartmentRepository aptRepo,
        ICacheService cache)
    {
        _rentalRepo = rentalRepo;
        _havliRepo = havliRepo;
        _domRepo = domRepo;
        _aptRepo = aptRepo;
        _cache = cache;
    }

    public async Task<GenericResponse<RentalDto>> CreateAsync(Guid propertyId, string tenantId, DateTime start, DateTime? end, decimal monthlyPrice)
    {
        var prop = await GetPropertyDetailsAsync(propertyId);
        if (!prop.Exists)
        {
            throw new NotFoundException("Недвижимость не найдена");
        }

        if (prop.Status != PropertyStatus.Available)
        {
            throw new ValidationException("Недвижимость не доступна для аренды");
        }

        if (prop.ListingType != ListingType.ForRent)
        {
            throw new ValidationException("Недвижимость не сдается в аренду");
        }

        if (prop.SellerId == tenantId)
        {
            throw new ValidationException("Вы не можете арендовать собственную недвижимость");
        }

        // Check if there is an active rental on this property
        var hasActiveRental = _rentalRepo.Query().Any(x => x.PropertyId == propertyId && x.IsActive);
        if (hasActiveRental)
        {
            throw new ValidationException("У этой недвижимости уже есть активный договор аренды");
        }

        var rental = new Rental
        {
            PropertyId = propertyId,
            TenantId = tenantId,
            LandlordId = prop.SellerId ?? string.Empty,
            MonthlyPrice = monthlyPrice > 0 ? monthlyPrice : prop.Price,
            StartDate = start,
            EndDate = end,
            IsActive = true
        };

        await _rentalRepo.AddAsync(rental);

        // Update Property Status to Rented
        await UpdatePropertyStatusAsync(propertyId, PropertyStatus.Rented);

        // Invalidate cache
        InvalidatePropertyCache(propertyId);

        return GenericResponse<RentalDto>.Success(rental.ToDto(), 201);
    }

    public async Task<GenericResponse<bool>> EndAsync(Guid rentalId, string sellerId)
    {
        var rental = await _rentalRepo.GetByIdAsync(rentalId);
        if (rental == null)
        {
            throw new NotFoundException("Договор аренды не найден");
        }

        // Either landlord or tenant can terminate
        if (rental.LandlordId != sellerId && rental.TenantId != sellerId)
        {
            throw new ForbiddenException("Доступ запрещен. Только участники договора могут завершить его");
        }

        if (!rental.IsActive)
        {
            throw new ValidationException("Договор аренды уже расторгнут");
        }

        rental.IsActive = false;
        rental.EndDate = DateTime.UtcNow;
        await _rentalRepo.UpdateAsync(rental);

        // Reset property status back to Available
        await UpdatePropertyStatusAsync(rental.PropertyId, PropertyStatus.Available);

        // Invalidate cache
        InvalidatePropertyCache(rental.PropertyId);

        return GenericResponse<bool>.Success(true);
    }

    public async Task<GenericResponse<List<RentalDto>>> GetAllRentalsAsync()
    {
        var rentals = _rentalRepo.Query().ToList();
        var dtos = rentals.Select(r => r.ToDto()).ToList();
        return GenericResponse<List<RentalDto>>.Success(dtos);
    }

    public async Task<GenericResponse<RentalDto>> GetRentalByIdAsync(Guid id, string userId, bool isAdmin)
    {
        var rental = await _rentalRepo.GetByIdAsync(id);
        if (rental == null)
        {
            throw new NotFoundException("Договор аренды не найден");
        }

        if (!isAdmin && rental.TenantId != userId && rental.LandlordId != userId)
        {
            throw new ForbiddenException("Доступ запрещен. Вы не являетесь участником этого договора аренды");
        }

        return GenericResponse<RentalDto>.Success(rental.ToDto());
    }

    public async Task<GenericResponse<List<RentalDto>>> GetMyTenanciesAsync(string tenantId)
    {
        var rentals = _rentalRepo.Query().Where(r => r.TenantId == tenantId).ToList();
        var dtos = rentals.Select(r => r.ToDto()).ToList();
        return GenericResponse<List<RentalDto>>.Success(dtos);
    }

    public async Task<GenericResponse<List<RentalDto>>> GetMyLandlordRentalsAsync(string landlordId)
    {
        var rentals = _rentalRepo.Query().Where(r => r.LandlordId == landlordId).ToList();
        var dtos = rentals.Select(r => r.ToDto()).ToList();
        return GenericResponse<List<RentalDto>>.Success(dtos);
    }

    private async Task<(bool Exists, string? SellerId, decimal Price, ListingType ListingType, PropertyStatus Status)> GetPropertyDetailsAsync(Guid id)
    {
        var havli = await _havliRepo.GetByIdAsync(id);
        if (havli != null) return (true, havli.SellerId, havli.Price, havli.ListingType, havli.Status);

        var dom = await _domRepo.GetByIdAsync(id);
        if (dom != null) return (true, dom.SellerId, dom.Price, dom.ListingType, dom.Status);

        var apt = await _aptRepo.GetByIdAsync(id);
        if (apt != null) return (true, apt.SellerId, apt.Price, apt.ListingType, apt.Status);

        return (false, null, 0, ListingType.ForRent, PropertyStatus.Available);
    }

    private async Task UpdatePropertyStatusAsync(Guid id, PropertyStatus status)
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

    private void InvalidatePropertyCache(Guid propertyId)
    {
        _cache.Remove($"havli:{propertyId}");
        _cache.Remove($"dom:{propertyId}");
        _cache.Remove($"apt:{propertyId}");
        _cache.RemoveByPrefix("havli:list");
        _cache.RemoveByPrefix("dom:list");
        _cache.RemoveByPrefix("apt:list");
        _cache.Remove("rentals:active");
    }
}
