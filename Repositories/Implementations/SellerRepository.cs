using Microsoft.EntityFrameworkCore;
using ProminnoTask.Api.Data;
using ProminnoTask.Api.Models;
using ProminnoTask.Api.Repositories.Interfaces;
namespace ProminnoTask.Api.Repositories.Implementations;
public class SellerRepository(ApplicationDbContext db) : ISellerRepository
{
    public Task<bool> EmailExistsAsync(string email) => db.Sellers.AnyAsync(x => x.Email == email);
    public async Task<List<Skill>> GetSkillsAsync(IEnumerable<string> names)
    {
        var normalized = names.Select(x => x.Trim()).Where(x => x.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        return await db.Skills.Where(x => normalized.Contains(x.Name)).ToListAsync();
    }
    public async Task<Seller> AddAsync(Seller seller) { db.Sellers.Add(seller); await db.SaveChangesAsync(); return seller; }
    public async Task<(List<Seller> Items, int Total)> GetPagedAsync(int page, int size)
    {
        var query = db.Sellers.AsNoTracking().Include(x => x.Skills).OrderByDescending(x => x.CreatedAt);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * size).Take(size).ToListAsync();
        return (items, total);
    }
}
