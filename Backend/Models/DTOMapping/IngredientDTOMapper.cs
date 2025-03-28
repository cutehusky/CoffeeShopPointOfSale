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
            Name = obj.Name,
            Unit = obj.Unit,
            Quantity = obj.Quantity,
            WarningThreshold = obj.WarningThreshold,
        };
    }

    public void CopyFrom(Ingredient from, IngredientDTO to)
    {
        from.IngredientId = to.IngredientId;
        if (to.Name != null)
            from.Name = to.Name;
        if (to.Unit != null)
            from.Unit = to.Unit;
        if (to.Quantity != null)
            from.Quantity = (float)to.Quantity;
        if (to.WarningThreshold != null)
            from.WarningThreshold = (float)to.WarningThreshold;
    }

    public void CopyTo(Ingredient from, IngredientDTO to)
    {
        to.IngredientId = from.IngredientId;
        to.Name = from.Name;
        to.Unit = from.Unit;
        to.Quantity = from.Quantity;
        to.WarningThreshold = from.WarningThreshold;
    }
}