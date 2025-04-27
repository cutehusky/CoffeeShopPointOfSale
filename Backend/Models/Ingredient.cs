using System.ComponentModel.DataAnnotations;

namespace Backend.Models;

public class Ingredient: ITimestampedEntity
{
    [Key]
    public Guid IngredientId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";
    public float Quantity { get; set; }
    public float WarningThreshold { get; set; } = 0;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}