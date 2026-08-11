using ProminnoTask.Api.DTOs;
namespace ProminnoTask.Api.Services.Interfaces;
public interface IProductService { Task<ProductResponse> CreateAsync(int sellerId, CreateProductRequest request); Task<PagedResponse<ProductResponse>> GetPagedAsync(int sellerId, int page, int size); Task<ProductResponse?> GetAsync(int sellerId, int productId); Task DeleteAsync(int sellerId, int productId); }
