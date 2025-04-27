using System;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;

namespace CoffeeShopPointOfSale.Views.Converters
{
    public class StateColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is string state)
            {
                return state switch
                {

                    "Còn hàng" => new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 128, 0)),
                    "Sắp hết" => new SolidColorBrush(Windows.UI.Color.FromArgb(255, 255, 165, 0)),
                    "Hết hàng" => new SolidColorBrush(Windows.UI.Color.FromArgb(255, 128, 0, 0)),
                    _ => new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 0, 0)),
                };
            }
            return new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 0, 0));
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language) => throw new NotImplementedException();
    }
}
