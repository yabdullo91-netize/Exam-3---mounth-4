using System;
using System.Threading.Tasks;
using RealEstate.Application.DTOs.Filter;
using RealEstate.Application.DTOs.Property;
using RealEstate.Domain.Common;

namespace RealEstate.Application.Interfaces.Services;

public interface IHavliService
{
    Task<GenericResponse<PagedResult<HavliDto>>> GetFilteredAsync(HavliFilterDto filter);
    Task<GenericResponse<HavliDto>> GetByIdAsync(int id);
    Task<GenericResponse<HavliDto>> CreateAsync(HavliCreateDto dto, string sellerId);
    Task<GenericResponse<HavliDto>> UpdateAsync(int id, HavliUpdateDto dto, string sellerId);
    Task<GenericResponse<bool>> DeleteAsync(int id, string sellerId);
    Task<GenericResponse<List<HavliDto>>> GetMyListingsAsync(string sellerId);
}

