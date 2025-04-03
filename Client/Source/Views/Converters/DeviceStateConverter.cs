using System;
using CoffeeShopPointOfSale.ViewModels;
using DTO;
using Microsoft.UI.Xaml.Data;

namespace CoffeeShopPointOfSale.Views.Converters;

public class DeviceStateConverter: IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is DeviceStatus state)
            return state == DeviceStatus.Active;
        return false;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        if (value is bool state)
            return state ? DeviceStatus.Active : DeviceStatus.Inactive;
        return DeviceStatus.Active;
    }
}