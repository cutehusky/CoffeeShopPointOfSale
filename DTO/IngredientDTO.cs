using System.ComponentModel.DataAnnotations;

namespace DTO;

public enum IngredientStatusFilter
{
    All = 0,
    Normal,
    Warning,
    OutOfStock
}

public class IngredientDTO
{
    public Guid IngredientId { get; set; } = Guid.NewGuid();
    public string? Name { get; set; }
    public string? Unit { get; set; }
    public float? Quantity { get; set; }
    public float? WarningThreshold { get; set; }

}