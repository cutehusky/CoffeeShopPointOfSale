using System;
using Windows.UI;
using CoffeeShopPointOfSale.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;

namespace CoffeeShopPointOfSale.Views.Converters;

public class DateExpirationColorConverter: IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is VoucherViewModel voucher)
        {
            var startDate = voucher.StartDateLocalTime;
            var untilLocalTime = voucher.ValidUntilLocalTime;
            
            var now = DateTime.Now;
            if (untilLocalTime < now)
                return new SolidColorBrush(Colors.Red);
            if (untilLocalTime >= now.AddDays(1) && startDate <= now)
                return new SolidColorBrush(Colors.Green);
            if (untilLocalTime >= now && startDate <= now)
                return new SolidColorBrush(Colors.DarkOrange);
            return new SolidColorBrush(Colors.Gray);
        }
        
        if (value is SalesPromotionViewModel salesPromotion)
        {
            var startDate = salesPromotion.StartDateLocalTime;
            var untilLocalTime = salesPromotion.ValidUntilLocalTime;
            
            var now = DateTime.Now;
            if (untilLocalTime < now)
                return new SolidColorBrush(Colors.Red);
            if (untilLocalTime >= now.AddDays(1) && startDate <= now)
                return new SolidColorBrush(Colors.Green);
            if (untilLocalTime >= now && startDate <= now)
                return new SolidColorBrush(Colors.DarkOrange);
            return new SolidColorBrush(Colors.Gray);
        }

        return new SolidColorBrush(Colors.Gray);
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}