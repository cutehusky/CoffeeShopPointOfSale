using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class AppDbContext : DbContext
{
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }
    public DbSet<Device> Devices { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<InvoiceDetail> InvoiceDetails { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<SalesPromotion> SalesPromotions { get; set; }
    public DbSet<Voucher> Vouchers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .HasMany(p => p.ProductDevices)
            .WithMany(d => d.Products)
            .UsingEntity(j => j.ToTable("Product_Device"));
        
        modelBuilder.Entity<Product_Ingredient>()
            .HasOne(pi => pi.Ingredient)
            .WithMany()
            .HasForeignKey(pi => pi.IngredientId);
        
        modelBuilder.Entity<SalesPromotion_Product>()
            .HasOne(pi => pi.Product)
            .WithMany()
            .HasForeignKey(pi => pi.ProductId);
        
        base.OnModelCreating(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseNpgsql("Host=localhost;Database=coffeeshop_pos;Username=postgres;Password=1234");
    }
}
