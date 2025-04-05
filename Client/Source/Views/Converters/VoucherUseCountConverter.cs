using System;
using CoffeeShopPointOfSale.ViewModels;
using Microsoft.UI.Xaml.Data;

namespace CoffeeShopPointOfSale.Views.Converters;

public class VoucherUseCountConverter: IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is VoucherViewModel voucher)
        {
            if (voucher.IsUnlimited)
                return "Không giới hạn";
            return voucher.MaxUseCount.ToString();
        }
        return "-";
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}