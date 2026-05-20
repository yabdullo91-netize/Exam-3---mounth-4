using RealEstate.Domain.Entities;

namespace RealEstate.Application.Interfaces.Repositories;

public interface IPriceRepository : IGenericRepository<Price>
{
    Task<List<Price>> GetHistoryAsync(Guid propertyId);
}
