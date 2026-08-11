using ProminnoTask.Api.DTOs;
using ProminnoTask.Api.Models;
using ProminnoTask.Api.Repositories.Interfaces;
using ProminnoTask.Api.Services.Interfaces;
namespace ProminnoTask.Api.Services.Implementations;
public class ProductService(IProductRepository repo, IWebHostEnvironment env) : IProductService
{
    private static readonly string[] Allowed = [".jpg", ".jpeg", ".png", ".webp"];
    public async Task<ProductResponse> CreateAsync(int sellerId, CreateProductRequest request)
    {
        if (request.Brands is null || request.Brands.Count == 0) throw new ArgumentException("At least one brand is required.");
        var upload = Path.Combine(env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot"), "uploads", "brands");
        Directory.CreateDirectory(upload);
        var product = new Product { SellerId = sellerId, ProductName = request.ProductName.Trim(), ProductDescription = request.ProductDescription.Trim() };
        foreach (var b in request.Brands)
        {
            if (b.Price <= 0) throw new ArgumentException("Brand price must be greater than zero.");
            var imagePath = string.Empty;
            if (b.Image is not null)
            {
                if (b.Image.Length == 0 || b.Image.Length > 5 * 1024 * 1024) throw new ArgumentException("Image must be between 1 byte and 5 MB.");
                var ext = Path.GetExtension(b.Image.FileName).ToLowerInvariant();
                if (!Allowed.Contains(ext)) throw new ArgumentException("Only JPG, JPEG, PNG and WEBP images are allowed.");
                var fileName = $"{Guid.NewGuid():N}{ext}";
                var fullPath = Path.Combine(upload, fileName);
                await using var stream = File.Create(fullPath);
                await b.Image.CopyToAsync(stream);
                imagePath = $"/uploads/brands/{fileName}";
            }
            product.Brands.Add(new ProductBrand { BrandName = b.BrandName.Trim(), Detail = b.Detail.Trim(), Price = b.Price, Image = imagePath });
        }
        await repo.AddAsync(product);
        return Map(product);
    }
    public async Task<PagedResponse<ProductResponse>> GetPagedAsync(int sellerId, int page, int size)
    {
        var (items, total) = await repo.GetPagedBySellerAsync(sellerId, page, size);
        var data = items.Select(Map).ToList();
        return new PagedResponse<ProductResponse>(data, page, size, total, (int)Math.Ceiling(total / (double)size));
    }
    public async Task<ProductResponse?> GetAsync(int sellerId, int productId)
    {
        var product = await repo.GetByIdForSellerAsync(productId, sellerId);
        return product is null ? null : Map(product);
    }
    public async Task DeleteAsync(int sellerId, int productId)
    {
        var product = await repo.GetByIdForSellerAsync(productId, sellerId) ?? throw new KeyNotFoundException("Product not found.");
        await repo.DeleteAsync(product);
    }
    private static ProductResponse Map(Product x) => new(x.Id, x.ProductName, x.ProductDescription, x.Brands.Select(b => new ProductBrandResponse(b.Id, b.BrandName, b.Detail, b.Image, b.Price)).ToList(), x.Brands.Sum(b => b.Price), x.CreatedAt);
}
