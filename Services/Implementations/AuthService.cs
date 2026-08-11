using ProminnoTask.Api.DTOs;
using ProminnoTask.Api.Helpers;
using ProminnoTask.Api.Repositories.Interfaces;
using ProminnoTask.Api.Services.Interfaces;
namespace ProminnoTask.Api.Services.Implementations;
public class AuthService(IAuthRepository repo, IJwtService jwt) : IAuthService
{
    public async Task<LoginResponse?> AdminLoginAsync(LoginRequest request)
    {
        var admin = await repo.GetAdminByEmailAsync(request.Email.Trim());
        if (admin is null || !PasswordHelper.Verify(request.Password, admin.PasswordHash)) return null;
        return new LoginResponse(jwt.GenerateToken(admin.Id, admin.Email, admin.Role), admin.Role);
    }
    public async Task<LoginResponse?> SellerLoginAsync(LoginRequest request)
    {
        var seller = await repo.GetSellerByEmailAsync(request.Email.Trim());
        if (seller is null || !PasswordHelper.Verify(request.Password, seller.PasswordHash)) return null;
        return new LoginResponse(jwt.GenerateToken(seller.Id, seller.Email, seller.Role), seller.Role);
    }
}
