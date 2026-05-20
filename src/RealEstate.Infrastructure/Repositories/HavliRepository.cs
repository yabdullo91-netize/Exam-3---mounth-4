using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Interfaces.Repositories;
using RealEstate.Domain.Entities.Property;
using RealEstate.Infrastructure.Data;

namespace RealEstate.Infrastructure.Repositories;

public class HavliRepository : GenericRepository<Havli>, IHavliRepository
{
    public HavliRepository(AppDbContext db) : base(db)
    {
    }

    public async Task<List<Havli>> GetFilteredAsync()
    {
        // minimal implementation: return all
        return await Query().ToListAsync();
    }
}
