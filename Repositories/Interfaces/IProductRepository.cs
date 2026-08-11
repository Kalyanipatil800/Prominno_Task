using ProminnoTask.Api.Models;
namespace ProminnoTask.Api.Repositories.Interfaces;
public interface IProductRepository
{
    Task<Product> AddAsync(Product product);
    Task<(List<Product> Items, int Total)> GetPagedBySellerAsync(int sellerId, int page, int size);
    Task<Product?> GetByIdForSellerAsync(int productId, int sellerId);
    Task DeleteAsync(Product product);
}
