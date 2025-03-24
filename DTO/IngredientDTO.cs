using System.ComponentModel.DataAnnotations;

namespace DTO;

public class IngredientDTO
{
    public Guid IngredientId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";
    public float Quantity { get; set; }
    public float WarningThreshold { get; set; } = 0;
}