using System;
using System.Threading.Tasks;
using RealEstate.Application.DTOs.Filter;
using RealEstate.Application.DTOs.Property;
using RealEstate.Domain.Common;

namespace RealEstate.Application.Interfaces.Services;

public interface IHavliService
{
    Task<GenericResponse<PagedResult<HavliDto>>> GetFilteredAsync(HavliFilterDto filter);
    Task<GenericResponse<HavliDto>> GetByIdAsync(Guid id);
    Task<GenericResponse<HavliDto>> CreateAsync(HavliCreateDto dto, string sellerId);
    Task<GenericResponse<HavliDto>> UpdateAsync(Guid id, HavliUpdateDto dto, string sellerId);
    Task<GenericResponse<bool>> DeleteAsync(Guid id, string sellerId);
}
