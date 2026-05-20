using RealEstate.Domain.Entities.Property;

namespace RealEstate.Application.Interfaces.Repositories;

public interface IHavliRepository : IGenericRepository<Havli>
{
    Task<List<Havli>> GetFilteredAsync();
}
