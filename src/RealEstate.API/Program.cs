using AutoMapper;
using RealEstate.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddCors();
builder.Services.AddMemoryCache();
// Infrastructure (PostgreSQL DB, repos, services)
builder.Services.AddInfrastructureServices(builder.Configuration);

// AutoMapper
builder.Services.AddAutoMapper(typeof(RealEstate.Application.Mappings.MappingProfile).Assembly);

// Add Swagger
builder.Services.AddSwaggerDocumentation();

var app = builder.Build();

// Seed Identity & Data
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<RealEstate.Domain.Entities.User.AppUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.RoleManager<Microsoft.AspNetCore.Identity.IdentityRole>>();
    await RealEstate.Infrastructure.Identity.IdentitySeeder.SeedAsync(userManager, roleManager);

    var dbContext = scope.ServiceProvider.GetRequiredService<RealEstate.Infrastructure.Data.AppDbContext>();
    await RealEstate.Infrastructure.Data.DataSeeder.SeedAsync(dbContext);
}

app.UseMiddleware<RealEstate.API.Middleware.ExceptionHandlingMiddleware>();
app.UseMiddleware<RealEstate.API.Middleware.RequestLoggingMiddleware>();

app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerDocumentation();
}


app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
