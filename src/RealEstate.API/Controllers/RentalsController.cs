using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.Interfaces.Services;

namespace RealEstate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RentalsController : ControllerBase
{
    private readonly IRentalService _service;

    public RentalsController(IRentalService service)
    {
        _service = service;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var res = await _service.GetAllRentalsAsync();
        return StatusCode(res.StatusCode, res);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var isAdmin = User.IsInRole("Admin");

        var res = await _service.GetRentalByIdAsync(id, userId, isAdmin);
        return StatusCode(res.StatusCode, res);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromQuery] Guid propertyId, [FromQuery] decimal monthlyPrice)
    {
        var tenantId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(tenantId)) return Unauthorized();

        var res = await _service.CreateAsync(propertyId, tenantId, DateTime.UtcNow, null, monthlyPrice);
        return StatusCode(res.StatusCode, res);
    }

    [HttpPut("{id}/end")]
    public async Task<IActionResult> End(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var res = await _service.EndAsync(id, userId);
        return StatusCode(res.StatusCode, res);
    }

    [HttpGet("my-tenancies")]
    public async Task<IActionResult> GetMyTenancies()
    {
        var tenantId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(tenantId)) return Unauthorized();

        var res = await _service.GetMyTenanciesAsync(tenantId);
        return StatusCode(res.StatusCode, res);
    }

    [HttpGet("my-landlord-rentals")]
    public async Task<IActionResult> GetMyLandlordRentals()
    {
        var landlordId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(landlordId)) return Unauthorized();

        var res = await _service.GetMyLandlordRentalsAsync(landlordId);
        return StatusCode(res.StatusCode, res);
    }
}
