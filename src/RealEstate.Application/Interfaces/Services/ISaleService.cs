using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RealEstate.Application.DTOs.Sale;
using RealEstate.Domain.Common;

namespace RealEstate.Application.Interfaces.Services;

public interface ISaleService
{
    Task<GenericResponse<SaleDto>> CreateAsync(Guid propertyId, string buyerId);
    Task<GenericResponse<bool>> CompleteAsync(Guid saleId, string sellerId);
    Task<GenericResponse<List<SaleDto>>> GetAllSalesAsync();
    Task<GenericResponse<SaleDto>> GetSaleByIdAsync(Guid id, string userId, bool isAdmin);
    Task<GenericResponse<bool>> CancelAsync(Guid saleId, string userId, bool isAdmin);
    Task<GenericResponse<List<SaleDto>>> GetMyPurchasesAsync(string buyerId);
    Task<GenericResponse<List<SaleDto>>> GetMySalesAsync(string sellerId);
}
