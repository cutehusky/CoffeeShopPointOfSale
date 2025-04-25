using System;
using System.ComponentModel;
using DTO;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class IngredientViewModel : ViewModelBase
    {
        private Guid _ingredientId;
        private string _name = "";
        private string _unit = "";
        private float _quantity = 1;
        private float _warningThreshold = 0;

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
            set
            {
                if (!float.IsNaN(value))
                {
                    if (value <= 0)
                        value = 1;
                    SetProperty(ref _quantity, value);
                }
            }
        }

        public float WarningThreshold
        {
            get => _warningThreshold;
            set
            {
                if (!float.IsNaN(value))
                {
                    if (value <= 0)
                        value = 0;
                    SetProperty(ref _warningThreshold, value);
                }
            }
        }

        // Computed property based on Quantity and WarningThreshold.    
        public string State
        {
            get
            {
                if (Quantity <= 0)
                    return "Hết hàng";
                if (Quantity <= WarningThreshold)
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
            WarningThreshold = dto.WarningThreshold ?? 0;
        }
        
        public IngredientViewModel() {}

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
