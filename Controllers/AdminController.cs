using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProminnoTask.Api.DTOs;
using ProminnoTask.Api.Services.Interfaces;
namespace ProminnoTask.Api.Controllers;
[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController(ISellerService service) : ControllerBase
{
    [HttpPost("sellers")]
    public async Task<IActionResult> CreateSeller(CreateSellerRequest request)
    {
        var result = await service.CreateAsync(request);
        return StatusCode(StatusCodes.Status201Created, new { success = true, message = "Seller created successfully.", data = result });
    }
    [HttpGet("sellers")]
    public async Task<IActionResult> GetSellers([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        if (pageNumber < 1 || pageSize is < 1 or > 100) return BadRequest(new { success = false, message = "Page number must be >= 1 and page size must be between 1 and 100." });
        var result = await service.GetPagedAsync(pageNumber, pageSize);
        return Ok(new { success = true, data = result });
    }
}
