using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.DTOs.Price;
using RealEstate.Application.Interfaces.Services;

namespace RealEstate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PriceController : ControllerBase
{
    private readonly IPriceService _priceService;

    public PriceController(IPriceService priceService)
    {
        _priceService = priceService;
    }

    [HttpGet("property/{propertyId}")]
    public async Task<IActionResult> GetPriceHistory(Guid propertyId)
    {
        var res = await _priceService.GetPriceHistoryAsync(propertyId);
        return StatusCode(res.StatusCode, res);
    }

    [Authorize(Roles = "Admin,Seller")]
    [HttpPost]
    public async Task<IActionResult> AddPriceRecord([FromBody] PriceCreateDto dto)
    {
        var res = await _priceService.AddPriceRecordAsync(dto);
        return StatusCode(res.StatusCode, res);
    }
}
