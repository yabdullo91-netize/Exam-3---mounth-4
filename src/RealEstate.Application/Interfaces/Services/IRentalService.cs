using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RealEstate.Application.DTOs.Rental;
using RealEstate.Domain.Common;

namespace RealEstate.Application.Interfaces.Services;

public interface IRentalService
{
    Task<GenericResponse<RentalDto>> CreateAsync(int propertyId, string tenantId, DateTime start, DateTime? end, decimal monthlyPrice);
    Task<GenericResponse<bool>> EndAsync(int rentalId, string sellerId);
    Task<GenericResponse<List<RentalDto>>> GetAllRentalsAsync();
    Task<GenericResponse<RentalDto>> GetRentalByIdAsync(int id, string userId, bool isAdmin);
    Task<GenericResponse<List<RentalDto>>> GetMyTenanciesAsync(string tenantId);
    Task<GenericResponse<List<RentalDto>>> GetMyLandlordRentalsAsync(string landlordId);
}

