using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Interfaces.Repositories;
using RealEstate.Infrastructure.Data;

namespace RealEstate.Infrastructure.Repositories;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
{
    private readonly AppDbContext _db;
    private readonly DbSet<TEntity> _set;

    public GenericRepository(AppDbContext db)
    {
        _db = db;
        _set = _db.Set<TEntity>();
    }

    public async Task AddAsync(TEntity entity)
    {
        await _set.AddAsync(entity);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(TEntity entity)
    {
        _set.Remove(entity);
        await _db.SaveChangesAsync();
    }

    public async Task<TEntity?> GetByIdAsync(Guid id)
    {
        return await _set.FindAsync(id);
    }

    public IQueryable<TEntity> Query() => _set.AsQueryable();

    public async Task UpdateAsync(TEntity entity)
    {
        _set.Update(entity);
        await _db.SaveChangesAsync();
    }
}
