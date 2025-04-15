using System;
using CoffeeShopPointOfSale.ViewModels;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;

namespace CoffeeShopPointOfSale.Views.Converters
{
    public class OrderStateColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is OrderViewModel order)
            {
                return order.OrderStatus switch
                {

                    DTO.OrderStatus.Completed => new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 128, 0)),
                    DTO.OrderStatus.Processing => new SolidColorBrush(Windows.UI.Color.FromArgb(255, 255, 165, 0)),
                    DTO.OrderStatus.Canceled => new SolidColorBrush(Windows.UI.Color.FromArgb(255, 128, 0, 0)),
                    _ => new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 0, 0)),
                };
            }
            return new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 0, 0));
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language) => throw new NotImplementedException();
    }
}
