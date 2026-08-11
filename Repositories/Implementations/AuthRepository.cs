using Microsoft.EntityFrameworkCore;
using ProminnoTask.Api.Data;
using ProminnoTask.Api.Models;
using ProminnoTask.Api.Repositories.Interfaces;
namespace ProminnoTask.Api.Repositories.Implementations;
public class AuthRepository(ApplicationDbContext db) : IAuthRepository
{
    public Task<Admin?> GetAdminByEmailAsync(string email) => db.Admins.FirstOrDefaultAsync(x => x.Email == email);
    public Task<Seller?> GetSellerByEmailAsync(string email) => db.Sellers.FirstOrDefaultAsync(x => x.Email == email);
}
