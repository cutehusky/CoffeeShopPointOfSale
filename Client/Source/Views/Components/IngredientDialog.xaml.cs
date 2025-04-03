using System.Collections.Generic;
using DTO;
using Microsoft.UI.Xaml.Controls;

namespace CoffeeShopPointOfSale.Views.Components
{
    public sealed partial class IngredientDialog : ContentDialog
    {
        public IngredientDTO Ingredient { get; private set; }
        public string DialogTitle { get; private set; }

        public List<string> AvailableUnits { get; } = new() { "g", "ml", "l", "kg", "oz" };

        public IngredientDialog(IngredientDTO? ingredient = null)
        {
            this.InitializeComponent();

            if (ingredient != null)
            {
                Ingredient = new IngredientDTO
                {
                    IngredientId = ingredient.IngredientId,
                    Name = ingredient.Name,
                    Unit = ingredient.Unit,
                    Quantity = ingredient.Quantity,
                    WarningThreshold = ingredient.WarningThreshold
                };
                DialogTitle = "Cập nhật nguyên liệu";
            }
            else
            {
                Ingredient = new IngredientDTO()
                {
                    Quantity = 0,
                    WarningThreshold = 0,
                };
                DialogTitle = "Thêm nguyên liệu";
            }

            this.DataContext = this;
        }

        private void QuantityBox_ValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
        {
            if (Ingredient != null)
                Ingredient.Quantity = (float?)sender.Value;
        }

        private void WarningThresholdBox_ValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
        {
            if (Ingredient != null)
                Ingredient.WarningThreshold = (float?)sender.Value;
        }


        private void ContentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            // Validate input, prevent dialog from closing if required fields are empty
            if (string.IsNullOrWhiteSpace(Ingredient.Name) || string.IsNullOrWhiteSpace(Ingredient.Unit))
            {
                args.Cancel = true;
                return;
            }

        }
    }
}
