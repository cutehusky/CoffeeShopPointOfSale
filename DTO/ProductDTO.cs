using System.ComponentModel.DataAnnotations;

namespace DTO;

public class ProductDTO
{
    [Key]
    public Guid ProductId { get; set; } = Guid.NewGuid();
    public string? Category { get; set; }
    public string? Name { get; set; }
    public float? Price { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public int? EstimatedPrepTime { get; set; }
    /// <summary>
    /// key: IngredientId, value: quantity
    /// </summary>
    public ICollection<ProductIngredientDTO>? ProductIngredients { get; set; }
    /// <summary>
    /// device id
    /// </summary>
    public ICollection<Guid>? ProductDevices { get; set; }
}


public class ProductIngredientDTO
{
    public Guid IngredientId { get; set; }
    public float Quantity { get; set; }
}

