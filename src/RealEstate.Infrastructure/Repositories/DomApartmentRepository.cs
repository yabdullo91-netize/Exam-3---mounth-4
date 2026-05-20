using RealEstate.Application.Interfaces.Repositories;
using RealEstate.Domain.Entities.Property;
using RealEstate.Infrastructure.Data;

namespace RealEstate.Infrastructure.Repositories;

public class DomApartmentRepository : GenericRepository<DomApartment>, IDomApartmentRepository
{
    public DomApartmentRepository(AppDbContext db) : base(db) { }
}
