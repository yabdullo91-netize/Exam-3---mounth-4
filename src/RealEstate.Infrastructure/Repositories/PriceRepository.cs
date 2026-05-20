using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Interfaces.Repositories;
using RealEstate.Domain.Entities;
using RealEstate.Infrastructure.Data;

namespace RealEstate.Infrastructure.Repositories;

public class PriceRepository : GenericRepository<Price>, IPriceRepository
{
    public PriceRepository(AppDbContext db) : base(db) { }

    public async Task<List<Price>> GetHistoryAsync(Guid propertyId)
    {
        return await Query()
            .Where(x => x.PropertyId == propertyId)
            .OrderByDescending(x => x.RecordedAt)
            .ToListAsync();
    }
}
