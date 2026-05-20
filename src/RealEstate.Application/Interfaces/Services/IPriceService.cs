using RealEstate.Application.DTOs.Price;
using RealEstate.Domain.Common;

namespace RealEstate.Application.Interfaces.Services;

public interface IPriceService
{
    Task<GenericResponse<List<PriceDto>>> GetPriceHistoryAsync(Guid propertyId);
    Task<GenericResponse<PriceDto>> AddPriceRecordAsync(PriceCreateDto dto);
}
