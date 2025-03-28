using DTO;

namespace Backend.Models.DTOMapping;

public class IngredientDTOMapper : IDTOMapper<Ingredient, IngredientDTO>
{
    public Ingredient ConvertFrom(IngredientDTO obj)
    {
        return new Ingredient()
        {
            IngredientId = obj.IngredientId,
            Name = obj.Name ?? "",
            Unit = obj.Unit ?? "Kg",
            Quantity = obj.Quantity ?? 0f,
            WarningThreshold = obj.WarningThreshold ?? 0f,
        };
    }

    public IngredientDTO ConvertTo(Ingredient obj)
    {
        return new IngredientDTO()
        {
            IngredientId = obj.IngredientId,
            Name = obj.Name ?? "",
            Unit = obj.Unit ?? "Kg",
            Quantity = obj.Quantity,
            WarningThreshold = obj.WarningThreshold,
        };
    }

    public void CopyFrom(Ingredient from, IngredientDTO to)
    {
        from.IngredientId = to.IngredientId;
        from.Name = to.Name ?? "";
        from.Unit = to.Unit ?? "Kg";
        from.Quantity = to.Quantity ?? 0f;
        from.WarningThreshold = to.WarningThreshold ?? 0f;
    }

    public void CopyTo(Ingredient from, IngredientDTO to)
    {
        to.IngredientId = from.IngredientId;
        to.Name = from.Name ?? "";
        to.Unit = from.Unit ?? "Kg";
        to.Quantity = from.Quantity;
        to.WarningThreshold = from.WarningThreshold;
    }
}