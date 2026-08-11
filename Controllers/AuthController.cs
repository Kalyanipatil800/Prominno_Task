using Microsoft.AspNetCore.Mvc;
using ProminnoTask.Api.DTOs;
using ProminnoTask.Api.Services.Interfaces;
namespace ProminnoTask.Api.Controllers;
[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("admin/login")]
    public async Task<IActionResult> AdminLogin(LoginRequest request)
    {
        var result = await auth.AdminLoginAsync(request);
        return result is null ? Unauthorized(new { success = false, message = "Invalid email or password." }) : Ok(new { success = true, message = "Login successful.", data = result });
    }
    [HttpPost("seller/login")]
    public async Task<IActionResult> SellerLogin(LoginRequest request)
    {
        var result = await auth.SellerLoginAsync(request);
        return result is null ? Unauthorized(new { success = false, message = "Invalid email or password." }) : Ok(new { success = true, message = "Login successful.", data = result });
    }
}
