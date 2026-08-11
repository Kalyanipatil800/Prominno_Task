using ProminnoTask.Api.Models;
namespace ProminnoTask.Api.Repositories.Interfaces;
public interface IAuthRepository
{
    Task<Admin?> GetAdminByEmailAsync(string email);
    Task<Seller?> GetSellerByEmailAsync(string email);
}
