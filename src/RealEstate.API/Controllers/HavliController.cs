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
public class HavliController : ControllerBase
{
    private readonly IHavliService _service;

    public HavliController(IHavliService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] HavliFilterDto filter)
    {
        var res = await _service.GetFilteredAsync(filter);
        return StatusCode(res.StatusCode, res);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var res = await _service.GetByIdAsync(id);
        return StatusCode(res.StatusCode, res);
    }

    [Authorize(Roles = "Seller,Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] HavliCreateDto dto)
    {
        var sellerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(sellerId)) return Unauthorized();

        var res = await _service.CreateAsync(dto, sellerId);
        return StatusCode(res.StatusCode, res);
    }

    [Authorize(Roles = "Seller,Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] HavliUpdateDto dto)
    {
        var sellerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(sellerId)) return Unauthorized();

        var res = await _service.UpdateAsync(id, dto, sellerId);
        return StatusCode(res.StatusCode, res);
    }

    [Authorize(Roles = "Seller,Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var sellerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(sellerId)) return Unauthorized();

        var res = await _service.DeleteAsync(id, sellerId);
        return StatusCode(res.StatusCode, res);
    }

    [Authorize(Roles = "Seller")]
    [HttpGet("my-listings")]
    public async Task<IActionResult> GetMyListings()
    {
        var sellerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(sellerId)) return Unauthorized();

        var res = await _service.GetMyListingsAsync(sellerId);
        return StatusCode(res.StatusCode, res);
    }
}

