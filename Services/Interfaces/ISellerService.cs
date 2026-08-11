using ProminnoTask.Api.DTOs;
namespace ProminnoTask.Api.Services.Interfaces;
public interface ISellerService { Task<SellerResponse> CreateAsync(CreateSellerRequest request); Task<PagedResponse<SellerResponse>> GetPagedAsync(int page, int size); }
