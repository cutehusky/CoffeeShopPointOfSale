using System;
using Microsoft.UI.Xaml.Data;

namespace CoffeeShopPointOfSale.Views.Converters;

public class DateTimeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is DateTime dateTime)
        {
            var localTime = TimeZoneInfo.ConvertTimeFromUtc(dateTime,
                    TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time"));

            return localTime.ToString("dd/MM/yyyy HH:mm:ss");
        }

        if (value is DateTimeOffset dateTimeOffset)
        {
            return dateTimeOffset.ToString("dd/MM/yyyy HH:mm:ss");
        }

        if (value is string str && DateTime.TryParse(str, out var parsedDate))
        {
            return parsedDate.ToString("dd/MM/yyyy HH:mm:ss");
        }

        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}