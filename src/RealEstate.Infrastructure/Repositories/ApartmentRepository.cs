using RealEstate.Application.Interfaces.Repositories;
using RealEstate.Domain.Entities.Property;
using RealEstate.Infrastructure.Data;

namespace RealEstate.Infrastructure.Repositories;

public class ApartmentRepository : GenericRepository<Apartment>, IApartmentRepository
{
    public ApartmentRepository(AppDbContext db) : base(db) { }
}
