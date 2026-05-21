using Microsoft.AspNetCore.Identity;
using RealEstate.Application.DTOs.Admin;
using RealEstate.Application.DTOs.Property;
using RealEstate.Application.Interfaces.Repositories;
using RealEstate.Application.Interfaces.Services;
using RealEstate.Domain.Common;
using RealEstate.Domain.Entities.User;
using RealEstate.Domain.Enums;

namespace RealEstate.Application.Services;

public class AdminService : IAdminService
{
    private readonly IHavliRepository _havliRepo;
    private readonly IDomApartmentRepository _domRepo;
    private readonly IApartmentRepository _aptRepo;
    private readonly ISaleRepository _saleRepo;
    private readonly IRentalRepository _rentalRepo;
    private readonly UserManager<AppUser> _userManager;
    private readonly ICacheService _cache;

    public AdminService(
        IHavliRepository havliRepo,
        IDomApartmentRepository domRepo,
        IApartmentRepository aptRepo,
        ISaleRepository saleRepo,
        IRentalRepository rentalRepo,
        UserManager<AppUser> userManager,
        ICacheService cache)
    {
        _havliRepo = havliRepo;
        _domRepo = domRepo;
        _aptRepo = aptRepo;
        _saleRepo = saleRepo;
        _rentalRepo = rentalRepo;
        _userManager = userManager;
        _cache = cache;
    }

    public async Task<GenericResponse<AdminDashboardDto>> GetDashboardStatsAsync()
    {
        var havliQuery = _havliRepo.Query();
        var domQuery = _domRepo.Query();
        var aptQuery = _aptRepo.Query();

        var totalHavli = havliQuery.Count();
        var totalDom = domQuery.Count();
        var totalApt = aptQuery.Count();

        var soldHavli = havliQuery.Count(x => x.Status == PropertyStatus.Sold);
        var soldDom = domQuery.Count(x => x.Status == PropertyStatus.Sold);
        var soldApt = aptQuery.Count(x => x.Status == PropertyStatus.Sold);

        var rentedHavli = havliQuery.Count(x => x.Status == PropertyStatus.Rented);
        var rentedDom = domQuery.Count(x => x.Status == PropertyStatus.Rented);
        var rentedApt = aptQuery.Count(x => x.Status == PropertyStatus.Rented);

        var availHavli = havliQuery.Count(x => x.Status == PropertyStatus.Available);
        var availDom = domQuery.Count(x => x.Status == PropertyStatus.Available);
        var availApt = aptQuery.Count(x => x.Status == PropertyStatus.Available);

        var stats = new AdminDashboardDto
        {
            TotalProperties = totalHavli + totalDom + totalApt,
            AvailableProperties = availHavli + availDom + availApt,
            SoldProperties = soldHavli + soldDom + soldApt,
            RentedProperties = rentedHavli + rentedDom + rentedApt,
            TotalSalesCount = _saleRepo.Query().Count(),
            TotalRentalsCount = _rentalRepo.Query().Count(),
            TotalUsersCount = _userManager.Users.Count()
        };

        return GenericResponse<AdminDashboardDto>.Success(stats);
    }

    public async Task<GenericResponse<bool>> UpdatePropertyStatusAsync(int propertyId, PropertyStatus status)
    {
        var havli = await _havliRepo.GetByIdAsync(propertyId);
        if (havli != null)
        {
            havli.Status = status;
            await _havliRepo.UpdateAsync(havli);
            _cache.Remove($"havli:{propertyId}");
            _cache.RemoveByPrefix("havli:list");
            return GenericResponse<bool>.Success(true);
        }

        var dom = await _domRepo.GetByIdAsync(propertyId);
        if (dom != null)
        {
            dom.Status = status;
            await _domRepo.UpdateAsync(dom);
            _cache.Remove($"dom:{propertyId}");
            _cache.RemoveByPrefix("dom:list");
            return GenericResponse<bool>.Success(true);
        }

        var apt = await _aptRepo.GetByIdAsync(propertyId);
        if (apt != null)
        {
            apt.Status = status;
            await _aptRepo.UpdateAsync(apt);
            _cache.Remove($"apt:{propertyId}");
            _cache.RemoveByPrefix("apt:list");
            return GenericResponse<bool>.Success(true);
        }

        return GenericResponse<bool>.NotFound("РћР±СЉРµРєС‚ РЅРµ РЅР°Р№РґРµРЅ");
    }

    public async Task<GenericResponse<bool>> DeletePropertyAsync(int propertyId)
    {
        var havli = await _havliRepo.GetByIdAsync(propertyId);
        if (havli != null)
        {
            await _havliRepo.DeleteAsync(havli);
            _cache.Remove($"havli:{propertyId}");
            _cache.RemoveByPrefix("havli:list");
            return GenericResponse<bool>.Success(true);
        }

        var dom = await _domRepo.GetByIdAsync(propertyId);
        if (dom != null)
        {
            await _domRepo.DeleteAsync(dom);
            _cache.Remove($"dom:{propertyId}");
            _cache.RemoveByPrefix("dom:list");
            return GenericResponse<bool>.Success(true);
        }

        var apt = await _aptRepo.GetByIdAsync(propertyId);
        if (apt != null)
        {
            await _aptRepo.DeleteAsync(apt);
            _cache.Remove($"apt:{propertyId}");
            _cache.RemoveByPrefix("apt:list");
            return GenericResponse<bool>.Success(true);
        }

        return GenericResponse<bool>.NotFound("РћР±СЉРµРєС‚ РЅРµ РЅР°Р№РґРµРЅ");
    }

    public async Task<GenericResponse<List<UserManageDto>>> GetAllUsersAsync()
    {
        var users = _userManager.Users.ToList();
        var list = new List<UserManageDto>();
        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            list.Add(new UserManageDto
            {
                Id = u.Id,
                Email = u.Email ?? string.Empty,
                FirstName = u.FirstName,
                LastName = u.LastName,
                IsActive = u.IsActive,
                Roles = roles,
                CreatedAt = u.CreatedAt
            });
        }
        return GenericResponse<List<UserManageDto>>.Success(list);
    }

    public async Task<GenericResponse<bool>> BlockUserAsync(string userId, bool block)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return GenericResponse<bool>.NotFound("РџРѕР»СЊР·РѕРІР°С‚РµР»СЊ РЅРµ РЅР°Р№РґРµРЅ");
        }

        user.IsActive = !block;
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return GenericResponse<bool>.Failure(result.Errors.Select(e => e.Description).ToList(), 400);
        }

        return GenericResponse<bool>.Success(true);
    }

    public async Task<GenericResponse<bool>> DeleteUserAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return GenericResponse<bool>.NotFound("РџРѕР»СЊР·РѕРІР°С‚РµР»СЊ РЅРµ РЅР°Р№РґРµРЅ");
        }

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            return GenericResponse<bool>.Failure(result.Errors.Select(e => e.Description).ToList(), 400);
        }

        return GenericResponse<bool>.Success(true);
    }

    public async Task<GenericResponse<List<PropertySummaryDto>>> GetAllPropertiesAsync()
    {
        var havliList = _havliRepo.Query().Select(x => new PropertySummaryDto
        {
            Id = x.Id,
            Title = x.Title,
            Address = x.Address,
            Price = x.Price,
            Status = x.Status.ToString(),
            Type = x.Type.ToString(),
            ListingType = x.ListingType.ToString(),
            SellerId = x.SellerId,
            CreatedAt = x.CreatedAt
        }).ToList();

        var domList = _domRepo.Query().Select(x => new PropertySummaryDto
        {
            Id = x.Id,
            Title = x.Title,
            Address = x.Address,
            Price = x.Price,
            Status = x.Status.ToString(),
            Type = x.Type.ToString(),
            ListingType = x.ListingType.ToString(),
            SellerId = x.SellerId,
            CreatedAt = x.CreatedAt
        }).ToList();

        var aptList = _aptRepo.Query().Select(x => new PropertySummaryDto
        {
            Id = x.Id,
            Title = x.Title,
            Address = x.Address,
            Price = x.Price, // In base entity it maps MonthlyRent to Price
            Status = x.Status.ToString(),
            Type = x.Type.ToString(),
            ListingType = x.ListingType.ToString(),
            SellerId = x.SellerId,
            CreatedAt = x.CreatedAt
        }).ToList();

        var all = havliList.Concat(domList).Concat(aptList).OrderByDescending(x => x.CreatedAt).ToList();
        return GenericResponse<List<PropertySummaryDto>>.Success(all);
    }
}

