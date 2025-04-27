using System;
using DTO;
using Microsoft.UI.Xaml.Data;

namespace CoffeeShopPointOfSale.Views.Converters;

public class DeviceStateViewConverter: IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is DeviceStatus status)
            return status == DeviceStatus.Active ? "Active" : "Inactive";
        return "Active";
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotImplementedException();

}