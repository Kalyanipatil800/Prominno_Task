using Microsoft.EntityFrameworkCore;
using ProminnoTask.Api.Models;
using ProminnoTask.Api.Helpers;

namespace ProminnoTask.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<Seller> Sellers => Set<Seller>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductBrand> ProductBrands => Set<ProductBrand>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Seller>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Skill>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Product>().HasIndex(x => new { x.SellerId, x.CreatedAt });
        modelBuilder.Entity<ProductBrand>().Property(x => x.Price).HasPrecision(18, 2);

        modelBuilder.Entity<Seller>().HasMany(x => x.Skills).WithMany(x => x.Sellers);
        modelBuilder.Entity<Seller>().HasMany(x => x.Products).WithOne(x => x.Seller)
            .HasForeignKey(x => x.SellerId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Product>().HasMany(x => x.Brands).WithOne(x => x.Product)
            .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Cascade);

        var adminEmail = "admin@example.com";
        modelBuilder.Entity<Admin>().HasData(new Admin
        {
            Id = 1, Email = adminEmail, PasswordHash = PasswordHelper.Hash("Admin@123"), Role = "Admin",
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });

        var skills = new[] { "C#", ".NET Core", "SQL Server", "ASP.NET Core", "JavaScript" }
            .Select((name, i) => new Skill { Id = i + 1, Name = name }).ToArray();
        modelBuilder.Entity<Skill>().HasData(skills);
    }
}
