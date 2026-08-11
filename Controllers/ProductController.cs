using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProminnoTask.Api.DTOs;
using ProminnoTask.Api.Services.Interfaces;
using System.Security.Claims;
namespace ProminnoTask.Api.Controllers;
[ApiController]
[Route("api/seller/products")]
[Authorize(Roles = "Seller")]
public class ProductController(IProductService products, IPdfService pdf) : ControllerBase
{
    private int SellerId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create([FromForm] string productName, [FromForm] string productDescription, [FromForm] List<string> brandName, [FromForm] List<string> detail, [FromForm] List<decimal> price, [FromForm] List<IFormFile?> image)
    {
        if (string.IsNullOrWhiteSpace(productName) || string.IsNullOrWhiteSpace(productDescription)) return BadRequest(new { success = false, message = "Product name and description are required." });
        if (brandName.Count == 0 || brandName.Count != detail.Count || brandName.Count != price.Count || brandName.Count != image.Count) return BadRequest(new { success = false, message = "BrandName, Detail, Price and Image collections must have the same number of items and at least one brand." });
        var brands = brandName.Select((name, i) => new ProductBrandRequest(name, detail[i], price[i], image[i])).ToList();
        var result = await products.CreateAsync(SellerId, new CreateProductRequest(productName, productDescription, brands));
        return StatusCode(StatusCodes.Status201Created, new { success = true, message = "Product created successfully.", data = result });
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        if (pageNumber < 1 || pageSize is < 1 or > 100) return BadRequest(new { success = false, message = "Page number must be >= 1 and page size must be between 1 and 100." });
        return Ok(new { success = true, data = await products.GetPagedAsync(SellerId, pageNumber, pageSize) });
    }

    [HttpGet("{id}/pdf")]
    public async Task<IActionResult> Pdf(int id)
    {
        var product = await products.GetAsync(SellerId, id);
        if (product is null) return NotFound(new { success = false, message = "Product not found." });
        var entity = new ProminnoTask.Api.Models.Product
        {
            Id = product.Id, ProductName = product.ProductName, ProductDescription = product.ProductDescription,
            Brands = product.Brands.Select(b => new ProminnoTask.Api.Models.ProductBrand { Id = b.Id, BrandName = b.BrandName, Detail = b.Detail, Image = b.Image, Price = b.Price }).ToList()
        };
        return File(pdf.GenerateProductPdf(entity), "application/pdf", $"product-{id}.pdf");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await products.DeleteAsync(SellerId, id);
        return Ok(new { success = true, message = "Product deleted successfully." });
    }
}
