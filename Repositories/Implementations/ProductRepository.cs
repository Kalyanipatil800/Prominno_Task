using Microsoft.EntityFrameworkCore;
using ProminnoTask.Api.Data;
using ProminnoTask.Api.Models;
using ProminnoTask.Api.Repositories.Interfaces;
namespace ProminnoTask.Api.Repositories.Implementations;
public class ProductRepository(ApplicationDbContext db) : IProductRepository
{
    public async Task<Product> AddAsync(Product product) { db.Products.Add(product); await db.SaveChangesAsync(); return product; }
    public async Task<(List<Product> Items, int Total)> GetPagedBySellerAsync(int sellerId, int page, int size)
    {
        var query = db.Products.AsNoTracking().Where(x => x.SellerId == sellerId).Include(x => x.Brands).OrderByDescending(x => x.CreatedAt);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * size).Take(size).ToListAsync();
        return (items, total);
    }
    public Task<Product?> GetByIdForSellerAsync(int productId, int sellerId) => db.Products.Include(x => x.Brands).FirstOrDefaultAsync(x => x.Id == productId && x.SellerId == sellerId);
    public async Task DeleteAsync(Product product) { db.Products.Remove(product); await db.SaveChangesAsync(); }
}
