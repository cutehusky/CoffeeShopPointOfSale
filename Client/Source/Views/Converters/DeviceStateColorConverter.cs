using System;
using DTO;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;

namespace CoffeeShopPointOfSale.Views.Converters;

public class DeviceStateColorConverter: IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is DeviceStatus state)
        {
            return state switch
            {
                DeviceStatus.Active => new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 128, 0)),
                DeviceStatus.Inactive => new SolidColorBrush(Windows.UI.Color.FromArgb(255, 128, 0, 0)),
                _ => new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 128, 0)),
            };
        }
        return new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 128, 0));
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language) => throw new NotImplementedException();
}