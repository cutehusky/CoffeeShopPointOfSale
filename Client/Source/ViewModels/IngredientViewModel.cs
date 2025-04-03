using System;
using System.ComponentModel;
using DTO;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class IngredientViewModel : ViewModelBase
    {
        private Guid _ingredientId;
        private string _name;
        private string _unit;
        private float _quantity;
        private float? _warningThreshold;

        public Guid IngredientId
        {
            get => _ingredientId;
            set => SetProperty(ref _ingredientId, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Unit
        {
            get => _unit;
            set => SetProperty(ref _unit, value);
        }

        public float Quantity
        {
            get => _quantity;
            set => SetProperty(ref _quantity, value);
        }

        public float? WarningThreshold
        {
            get => _warningThreshold;
            set => SetProperty(ref _warningThreshold, value);
        }

        // Computed property based on Quantity and WarningThreshold.
        public string State
        {
            get
            {
                if (Quantity <= 0)
                    return "Hết hàng";
                if (WarningThreshold.HasValue && Quantity <= WarningThreshold.Value)
                    return "Sắp hết";
                return "Còn hàng";
            }
        }

        public IngredientViewModel(IngredientDTO dto)
        {
            IngredientId = dto.IngredientId;
            Name = dto.Name ?? string.Empty;
            Unit = dto.Unit ?? string.Empty;
            Quantity = dto.Quantity ?? 0;
            WarningThreshold = dto.WarningThreshold;
        }

        public IngredientDTO ToDTO() => new()
        {
            IngredientId = IngredientId,
            Name = Name,
            Unit = Unit,
            Quantity = Quantity,
            WarningThreshold = WarningThreshold
        };
    }
}
