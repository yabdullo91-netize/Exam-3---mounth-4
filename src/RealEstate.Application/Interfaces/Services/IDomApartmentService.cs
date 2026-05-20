using System;
using System.Threading.Tasks;
using RealEstate.Application.DTOs.Filter;
using RealEstate.Application.DTOs.Property;
using RealEstate.Domain.Common;

namespace RealEstate.Application.Interfaces.Services;

public interface IDomApartmentService
{
    Task<GenericResponse<PagedResult<DomApartmentDto>>> GetFilteredAsync(DomFilterDto filter);
    Task<GenericResponse<DomApartmentDto>> GetByIdAsync(Guid id);
    Task<GenericResponse<DomApartmentDto>> CreateAsync(DomApartmentCreateDto dto, string sellerId);
    Task<GenericResponse<DomApartmentDto>> UpdateAsync(Guid id, DomApartmentUpdateDto dto, string sellerId);
    Task<GenericResponse<bool>> DeleteAsync(Guid id, string sellerId);
}
