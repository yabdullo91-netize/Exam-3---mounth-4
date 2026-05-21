using System;
using System.Threading.Tasks;
using RealEstate.Application.DTOs.Filter;
using RealEstate.Application.DTOs.Property;
using RealEstate.Domain.Common;

namespace RealEstate.Application.Interfaces.Services;

public interface IApartmentService
{
    Task<GenericResponse<PagedResult<ApartmentDto>>> GetFilteredAsync(RentalFilterDto filter);
    Task<GenericResponse<ApartmentDto>> GetByIdAsync(int id);
    Task<GenericResponse<ApartmentDto>> CreateAsync(ApartmentCreateDto dto, string sellerId);
    Task<GenericResponse<ApartmentDto>> UpdateAsync(int id, ApartmentUpdateDto dto, string sellerId);
    Task<GenericResponse<bool>> DeleteAsync(int id, string sellerId);
    Task<GenericResponse<List<ApartmentDto>>> GetMyListingsAsync(string sellerId);
}

