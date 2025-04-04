using System;
using Microsoft.UI.Xaml.Data;
using DTO;
using CoffeeShopPointOfSale.ViewModels;

namespace CoffeeShopPointOfSale.Views.Converters
{
    public class QuantityUnitConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is IngredientViewModel ingredient)
                return $"{ingredient.Quantity} {ingredient.Unit}";

            return "N/A";
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => throw new NotImplementedException();
    }
}
