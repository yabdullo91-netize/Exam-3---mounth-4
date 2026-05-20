using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.Interfaces.Services;
using RealEstate.Domain.Enums;

namespace RealEstate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var res = await _adminService.GetDashboardStatsAsync();
        return StatusCode(res.StatusCode, res);
    }

    [HttpPut("property/{id}/status")]
    public async Task<IActionResult> UpdatePropertyStatus(Guid id, [FromQuery] PropertyStatus status)
    {
        var res = await _adminService.UpdatePropertyStatusAsync(id, status);
        return StatusCode(res.StatusCode, res);
    }

    [HttpDelete("property/{id}")]
    public async Task<IActionResult> DeleteProperty(Guid id)
    {
        var res = await _adminService.DeletePropertyAsync(id);
        return StatusCode(res.StatusCode, res);
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers()
    {
        var res = await _adminService.GetAllUsersAsync();
        return StatusCode(res.StatusCode, res);
    }

    [HttpPut("users/{id}/block")]
    public async Task<IActionResult> BlockUser(string id, [FromQuery] bool block)
    {
        var res = await _adminService.BlockUserAsync(id, block);
        return StatusCode(res.StatusCode, res);
    }

    [HttpDelete("users/{id}")]
    public async Task<IActionResult> DeleteUser(string id)
    {
        var res = await _adminService.DeleteUserAsync(id);
        return StatusCode(res.StatusCode, res);
    }

    [HttpGet("properties")]
    public async Task<IActionResult> GetAllProperties()
    {
        var res = await _adminService.GetAllPropertiesAsync();
        return StatusCode(res.StatusCode, res);
    }
}
