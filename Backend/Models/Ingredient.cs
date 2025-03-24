using System.ComponentModel.DataAnnotations;

namespace Backend.Models;

public class Ingredient
{
    [Key]
    public Guid IngredientId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";
    public float Quantity { get; set; }
    public float WarningThreshold { get; set; } = 0;
}