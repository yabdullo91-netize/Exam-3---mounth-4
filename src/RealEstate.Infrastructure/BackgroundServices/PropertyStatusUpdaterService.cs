using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RealEstate.Application.Interfaces.Repositories;
using RealEstate.Domain.Enums;
using RealEstate.Application.Interfaces.Services;

namespace RealEstate.Infrastructure.BackgroundServices;

public class PropertyStatusUpdaterService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PropertyStatusUpdaterService> _logger;

    public PropertyStatusUpdaterService(IServiceScopeFactory scopeFactory, ILogger<PropertyStatusUpdaterService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Проверка согласованности статусов недвижимости...");
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var rentalRepo = scope.ServiceProvider.GetRequiredService<IRentalRepository>();
                var saleRepo = scope.ServiceProvider.GetRequiredService<ISaleRepository>();
                var havliRepo = scope.ServiceProvider.GetRequiredService<IHavliRepository>();
                var domRepo = scope.ServiceProvider.GetRequiredService<IDomApartmentRepository>();
                var aptRepo = scope.ServiceProvider.GetRequiredService<IApartmentRepository>();
                var cache = scope.ServiceProvider.GetRequiredService<ICacheService>();

                var havlis = havliRepo.Query().ToList();
                foreach (var havli in havlis)
                {
                    var hasActiveRental = rentalRepo.Query().Any(r => r.PropertyId == havli.Id && r.IsActive);
                    var hasCompletedSale = saleRepo.Query().Any(s => s.PropertyId == havli.Id && s.Status == SaleStatus.Completed);

                    var expectedStatus = PropertyStatus.Available;
                    if (hasCompletedSale) expectedStatus = PropertyStatus.Sold;
                    else if (hasActiveRental) expectedStatus = PropertyStatus.Rented;

                    if (havli.Status != expectedStatus)
                    {
                        _logger.LogWarning("Корректировка статуса Havli {PropertyId} с {OldStatus} на {NewStatus}", havli.Id, havli.Status, expectedStatus);
                        havli.Status = expectedStatus;
                        await havliRepo.UpdateAsync(havli);
                        cache.Remove($"havli:{havli.Id}");
                        cache.RemoveByPrefix("havli:list");
                    }
                }

                var doms = domRepo.Query().ToList();
                foreach (var dom in doms)
                {
                    var hasActiveRental = rentalRepo.Query().Any(r => r.PropertyId == dom.Id && r.IsActive);
                    var hasCompletedSale = saleRepo.Query().Any(s => s.PropertyId == dom.Id && s.Status == SaleStatus.Completed);

                    var expectedStatus = PropertyStatus.Available;
                    if (hasCompletedSale) expectedStatus = PropertyStatus.Sold;
                    else if (hasActiveRental) expectedStatus = PropertyStatus.Rented;

                    if (dom.Status != expectedStatus)
                    {
                        _logger.LogWarning("Корректировка статуса DomApartment {PropertyId} с {OldStatus} на {NewStatus}", dom.Id, dom.Status, expectedStatus);
                        dom.Status = expectedStatus;
                        await domRepo.UpdateAsync(dom);
                        cache.Remove($"dom:{dom.Id}");
                        cache.RemoveByPrefix("dom:list");
                    }
                }

                var apts = aptRepo.Query().ToList();
                foreach (var apt in apts)
                {
                    var hasActiveRental = rentalRepo.Query().Any(r => r.PropertyId == apt.Id && r.IsActive);
                    var hasCompletedSale = saleRepo.Query().Any(s => s.PropertyId == apt.Id && s.Status == SaleStatus.Completed);

                    var expectedStatus = PropertyStatus.Available;
                    if (hasCompletedSale) expectedStatus = PropertyStatus.Sold;
                    else if (hasActiveRental) expectedStatus = PropertyStatus.Rented;

                    if (apt.Status != expectedStatus)
                    {
                        _logger.LogWarning("Корректировка статуса Apartment {PropertyId} с {OldStatus} на {NewStatus}", apt.Id, apt.Status, expectedStatus);
                        apt.Status = expectedStatus;
                        await aptRepo.UpdateAsync(apt);
                        cache.Remove($"apt:{apt.Id}");
                        cache.RemoveByPrefix("apt:list");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при проверке согласованности статусов недвижимости");
            }

            await Task.Delay(TimeSpan.FromHours(6), stoppingToken);
        }
    }
}
