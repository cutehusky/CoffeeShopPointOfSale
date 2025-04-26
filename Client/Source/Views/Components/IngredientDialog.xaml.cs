using System.Collections.Generic;
using System.Collections.ObjectModel;
using CoffeeShopPointOfSale.ViewModels;
using DTO;
using Microsoft.UI.Xaml.Controls;

namespace CoffeeShopPointOfSale.Views.Components
{
    public sealed partial class IngredientDialog : CustomContentDialog
    {
        public IngredientViewModel Ingredient
        {
            get => (IngredientViewModel)FormValue;
            set => FormValue = value;
        }

        override protected bool CheckValid()
        {
            if (Ingredient.Name.Length == 0 || Ingredient.Name.Trim().Length == 0)
                return false;
            if (Ingredient.Quantity <= 0)
                return false;
            if (Ingredient.WarningThreshold < 0)
                return false;
            if (Ingredient.Unit.Length == 0 || Ingredient.Unit.Trim().Length == 0)
                return false;
            return true;
        }

        public ObservableCollection<string> AvailableUnits { get; } = new() { "g", "ml", "l", "kg", "oz" };

        public IngredientDialog()
        {
            this.InitializeComponent();
        }

        private void QuantityBox_ValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
        {
            if (sender.Value == null || double.IsNaN(sender.Value))
                Ingredient.Quantity = 1;
        }

        private void WarningThresholdBox_ValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
        {
            if (sender.Value == null || double.IsNaN(sender.Value))
            {
                Ingredient.WarningThreshold = 0;
            }
        }
    }
}
