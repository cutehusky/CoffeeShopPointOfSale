using System;
using Microsoft.UI.Xaml.Data;

namespace CoffeeShopPointOfSale.Views.Converters;

public class TotalPageFormater: IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is int pageNumber)
        {
            return $"/ {value} Page";
        }
        return "0 Page";
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language) => throw new NotImplementedException();
}