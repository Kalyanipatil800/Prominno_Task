using ProminnoTask.Api.DTOs;
namespace ProminnoTask.Api.Services.Interfaces;
public interface IAuthService { Task<LoginResponse?> AdminLoginAsync(LoginRequest request); Task<LoginResponse?> SellerLoginAsync(LoginRequest request); }
