using Microsoft.AspNetCore.Http;

namespace ProminnoTask.Api.DTOs;

public record LoginRequest(string Email, string Password);
public record LoginResponse(string AccessToken, string Role);
public record CreateSellerRequest(string Name, string Email, string MobileNo, string Country, string State, List<string> Skills, string Password);
public record SellerResponse(int Id, string Name, string Email, string MobileNo, string Country, string State, List<string> Skills, string Role, DateTime CreatedAt);
public record CreateProductRequest(string ProductName, string ProductDescription, List<ProductBrandRequest> Brands);
public record ProductBrandRequest(string BrandName, string Detail, decimal Price, IFormFile? Image);
public record ProductBrandResponse(int Id, string BrandName, string Detail, string Image, decimal Price);
public record ProductResponse(int Id, string ProductName, string ProductDescription, List<ProductBrandResponse> Brands, decimal TotalPrice, DateTime CreatedAt);
public record PagedResponse<T>(IReadOnlyList<T> Items, int PageNumber, int PageSize, int TotalRecords, int TotalPages);
