using System;
using DTO;
using Microsoft.UI.Xaml.Data;

namespace CoffeeShopPointOfSale.Converters
{
    public class QuantityUnitConverter : IValueConverter
    {
        public static QuantityUnitConverter Instance { get; } = new QuantityUnitConverter();

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is IngredientDTO ingredient && ingredient.Quantity.HasValue)
                return $"{ingredient.Quantity} {ingredient.Unit}";
            return "N/A";
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language) => throw new NotImplementedException();
    }
}
