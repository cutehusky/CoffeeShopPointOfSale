using System.ComponentModel.DataAnnotations;

namespace DTO;

public enum ProductStatusFilter
{
    All = 0,
    Available,
    Unavailable,
}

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
    /// Used to set
    /// key: IngredientId, value: quantity
    /// </summary>
    public ICollection<Tuple<Guid, float>>? ProductIngredients { get; set; }
    
    /// <summary>
    /// Used to get
    /// key: Ingredient object, value: quantity
    /// </summary>
    public ICollection<Tuple<IngredientDTO, float>>? ProductIngredientInstances { get; set; }

    /// <summary>
    /// device id (used to set)
    /// </summary>
    public ICollection<Guid>? ProductDevices { get; set; }
    
    /// <summary>
    /// device object
    /// </summary>
    public ICollection<DeviceDTO>? ProductDeviceInstances { get; set; }
}


public class ProductAndTotal
{
    public string Name { get; set; } = "";
    public float Total { get; set; } = 0;
}
    
public class ProductAndCount
{
    public string Name { get; set; } = "";
    public int Quantity { get; set; } = 0;
}