using Backend.Models;
using Backend.Services.Application;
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
        modelBuilder.Entity<LLmSearch.ChartData>().HasNoKey().ToView(null);

        modelBuilder.Entity<Product_Device>()
            .HasOne(pd => pd.Device)
            .WithMany()
            .HasForeignKey(pd => pd.DeviceId);
        
        modelBuilder.Entity<Product_Ingredient>()
            .HasOne(pi => pi.Ingredient)
            .WithMany()
            .HasForeignKey(pi => pi.IngredientId);
        
        modelBuilder.Entity<SalesPromotion_Product>()
            .HasOne(sp => sp.Product)
            .WithMany()
            .HasForeignKey(sp => sp.ProductId);

        modelBuilder.Entity<Voucher>()
            .HasIndex((voucher => voucher.Code))
            .IsUnique();
        
        modelBuilder.Entity<Order>()
            .HasOne(o => o.AppliedVoucher)
            .WithMany()
            .HasForeignKey(o => o.AppliedVoucherId)
            .OnDelete(DeleteBehavior.SetNull); 
        
        modelBuilder.Entity<OrderDetail>()
            .HasOne(o => o.Product)
            .WithMany()
            .HasForeignKey(o => o.ProductId)
            .OnDelete(DeleteBehavior.SetNull); 
        
        base.OnModelCreating(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.AddInterceptors(new TimestampInterceptor());
        options.UseNpgsql("Host=localhost;Database=coffeeshop_pos;Username=postgres;Password=1234");
    }
}
