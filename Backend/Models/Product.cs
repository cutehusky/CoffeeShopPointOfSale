using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

public class Product: ITimestampedEntity
{
    [Key]
    public Guid ProductId { get; set; } = Guid.NewGuid();
    public string? Category { get; set; }
    public string Name { get; set; } = "";
    public float Price { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public int EstimatedPrepTime { get; set; }
    public ICollection<Product_Ingredient> ProductIngredients { get; set; } = new List<Product_Ingredient>();
    public ICollection<Product_Device> ProductDevices { get; set; } = new List<Product_Device>();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[PrimaryKey(nameof(ProductId), nameof(DeviceId))]
public class Product_Device
{
    public Guid ProductId { get; set; }
    public Product? Product { get; set; }
    public Guid DeviceId { get; set; }
    public Device? Device { get; set; }
}

[PrimaryKey(nameof(ProductId), nameof(IngredientId))]
public class Product_Ingredient
{
    public Guid ProductId { get; set; }
    public Product? Product { get; set; }
    public Guid IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }
    public float Quantity { get; set; }
}