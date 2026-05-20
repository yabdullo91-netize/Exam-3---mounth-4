using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.DTOs.Filter;
using RealEstate.Application.DTOs.Property;
using RealEstate.Application.Interfaces.Services;

namespace RealEstate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DomApartmentController : ControllerBase
{
    private readonly IDomApartmentService _service;

    public DomApartmentController(IDomApartmentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] DomFilterDto filter)
    {
        var res = await _service.GetFilteredAsync(filter);
        return StatusCode(res.StatusCode, res);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var res = await _service.GetByIdAsync(id);
        return StatusCode(res.StatusCode, res);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DomApartmentCreateDto dto)
    {
        var sellerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(sellerId)) return Unauthorized();

        var res = await _service.CreateAsync(dto, sellerId);
        return StatusCode(res.StatusCode, res);
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] DomApartmentUpdateDto dto)
    {
        var sellerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(sellerId)) return Unauthorized();

        var res = await _service.UpdateAsync(id, dto, sellerId);
        return StatusCode(res.StatusCode, res);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var sellerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(sellerId)) return Unauthorized();

        var res = await _service.DeleteAsync(id, sellerId);
        return StatusCode(res.StatusCode, res);
    }
}
