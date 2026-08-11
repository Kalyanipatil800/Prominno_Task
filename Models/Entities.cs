namespace ProminnoTask.Api.Models;

public class Admin
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Admin";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Seller
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string MobileNo { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Seller";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Skill> Skills { get; set; } = new List<Skill>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

public class Skill
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<Seller> Sellers { get; set; } = new List<Seller>();
}

public class Product
{
    public int Id { get; set; }
    public int SellerId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public Seller Seller { get; set; } = null!;
    public ICollection<ProductBrand> Brands { get; set; } = new List<ProductBrand>();
}

public class ProductBrand
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public Product Product { get; set; } = null!;
}
