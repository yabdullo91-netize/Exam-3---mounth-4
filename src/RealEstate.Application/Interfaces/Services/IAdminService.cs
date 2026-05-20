using RealEstate.Application.DTOs.Admin;
using RealEstate.Application.DTOs.Property;
using RealEstate.Domain.Common;
using RealEstate.Domain.Enums;

namespace RealEstate.Application.Interfaces.Services;

public interface IAdminService
{
    Task<GenericResponse<AdminDashboardDto>> GetDashboardStatsAsync();
    Task<GenericResponse<bool>> UpdatePropertyStatusAsync(Guid propertyId, PropertyStatus status);
    Task<GenericResponse<bool>> DeletePropertyAsync(Guid propertyId);
    Task<GenericResponse<List<PropertySummaryDto>>> GetAllPropertiesAsync();
    Task<GenericResponse<List<UserManageDto>>> GetAllUsersAsync();
    Task<GenericResponse<bool>> BlockUserAsync(string userId, bool block);
    Task<GenericResponse<bool>> DeleteUserAsync(string userId);
}
