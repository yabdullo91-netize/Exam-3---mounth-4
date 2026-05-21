using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RealEstate.Application.DTOs.Sale;
using RealEstate.Domain.Common;

namespace RealEstate.Application.Interfaces.Services;

public interface ISaleService
{
    Task<GenericResponse<SaleDto>> CreateAsync(int propertyId, string buyerId);
    Task<GenericResponse<bool>> CompleteAsync(int saleId, string sellerId);
    Task<GenericResponse<List<SaleDto>>> GetAllSalesAsync();
    Task<GenericResponse<SaleDto>> GetSaleByIdAsync(int id, string userId, bool isAdmin);
    Task<GenericResponse<bool>> CancelAsync(int saleId, string userId, bool isAdmin);
    Task<GenericResponse<List<SaleDto>>> GetMyPurchasesAsync(string buyerId);
    Task<GenericResponse<List<SaleDto>>> GetMySalesAsync(string sellerId);
}

