using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RealEstate.Application.Interfaces.Repositories;
using RealEstate.Domain.Enums;
using RealEstate.Application.Interfaces.Services;

namespace RealEstate.Infrastructure.BackgroundServices;

public class RentalExpirationService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RentalExpirationService> _logger;

    public RentalExpirationService(IServiceScopeFactory scopeFactory, ILogger<RentalExpirationService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Проверка истекших договоров аренды...");
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var rentalRepo = scope.ServiceProvider.GetRequiredService<IRentalRepository>();
                var havliRepo = scope.ServiceProvider.GetRequiredService<IHavliRepository>();
                var domRepo = scope.ServiceProvider.GetRequiredService<IDomApartmentRepository>();
                var aptRepo = scope.ServiceProvider.GetRequiredService<IApartmentRepository>();
                var cache = scope.ServiceProvider.GetRequiredService<ICacheService>();

                var expiredRentals = rentalRepo.Query()
                    .Where(x => x.IsActive && x.EndDate != null && x.EndDate <= DateTime.UtcNow)
                    .ToList();

                foreach (var rental in expiredRentals)
                {
                    _logger.LogInformation("Договор аренды {RentalId} истек. Освобождение недвижимости...", rental.Id);
                    rental.IsActive = false;
                    await rentalRepo.UpdateAsync(rental);

                    var havli = await havliRepo.GetByIdAsync(rental.PropertyId);
                    if (havli != null)
                    {
                        havli.Status = PropertyStatus.Available;
                        await havliRepo.UpdateAsync(havli);
                    }
                    else
                    {
                        var dom = await domRepo.GetByIdAsync(rental.PropertyId);
                        if (dom != null)
                        {
                            dom.Status = PropertyStatus.Available;
                            await domRepo.UpdateAsync(dom);
                        }
                        else
                        {
                            var apt = await aptRepo.GetByIdAsync(rental.PropertyId);
                            if (apt != null)
                            {
                                apt.Status = PropertyStatus.Available;
                                await aptRepo.UpdateAsync(apt);
                            }
                        }
                    }

                    cache.Remove($"havli:{rental.PropertyId}");
                    cache.Remove($"dom:{rental.PropertyId}");
                    cache.Remove($"apt:{rental.PropertyId}");
                }

                if (expiredRentals.Any())
                {
                    cache.RemoveByPrefix("havli:list");
                    cache.RemoveByPrefix("dom:list");
                    cache.RemoveByPrefix("apt:list");
                    cache.Remove("rentals:active");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при выполнении проверки истекших договоров аренды");
            }

            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
}
