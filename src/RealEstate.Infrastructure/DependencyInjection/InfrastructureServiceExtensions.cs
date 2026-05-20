using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Application.Interfaces.Repositories;
using RealEstate.Application.Interfaces.Services;
using RealEstate.Application.Services;
using RealEstate.Infrastructure.Data;
using RealEstate.Infrastructure.JWT;
using RealEstate.Infrastructure.Repositories;
using RealEstate.Infrastructure.Cache;
using FluentValidation;

namespace RealEstate.Infrastructure.DependencyInjection;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(opt => 
            opt.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        // Identity
        services.AddIdentity<RealEstate.Domain.Entities.User.AppUser, Microsoft.AspNetCore.Identity.IdentityRole>(opt =>
        {
            opt.Password.RequiredLength = 6;
            opt.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        // Auth/JWT
        services.AddSingleton<IJwtTokenGenerator, RealEstate.Infrastructure.JWT.JwtTokenGenerator>();
        services.AddSingleton<ICacheService, CacheService>();

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = false;
            options.SaveToken = true;
            var jwtKey = configuration["Jwt:Key"] ?? "ThisIsADevelopmentKey-ReplaceInProduction";
            var key = System.Text.Encoding.UTF8.GetBytes(jwtKey);
            options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key)
            };
        });

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IHavliRepository, HavliRepository>();
        services.AddScoped<IHavliService, HavliService>();
        services.AddScoped<IDomApartmentRepository, DomApartmentRepository>();
        services.AddScoped<IApartmentRepository, ApartmentRepository>();
        services.AddScoped<ISaleRepository, SaleRepository>();
        services.AddScoped<IRentalRepository, RentalRepository>();
        services.AddScoped<IPriceRepository, PriceRepository>();
        services.AddScoped<IDomApartmentService, RealEstate.Application.Services.DomApartmentService>();
        services.AddScoped<IApartmentService, RealEstate.Application.Services.ApartmentService>();
        services.AddScoped<ISaleService, RealEstate.Application.Services.SaleService>();
        services.AddScoped<IRentalService, RealEstate.Application.Services.RentalService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPriceService, PriceService>();
        services.AddScoped<IAdminService, AdminService>();

        services.AddValidatorsFromAssemblyContaining<RealEstate.Application.Validators.HavliCreateValidator>();

        services.AddHostedService<RealEstate.Infrastructure.BackgroundServices.RentalExpirationService>();
        services.AddHostedService<RealEstate.Infrastructure.BackgroundServices.PropertyStatusUpdaterService>();

        return services;
    }
}
