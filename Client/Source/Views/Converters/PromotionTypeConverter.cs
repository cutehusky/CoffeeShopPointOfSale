using System;
using DTO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

namespace CoffeeShopPointOfSale.Views.Converters;

public class PromotionTypeConverter: IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is PromotionType promotionType)
        {
            return promotionType switch
            {
                PromotionType.MinCount => "Giảm giá theo giá trị đơn hàng",
                PromotionType.Product => "Giảm giá theo sản phẩm",
                _ => ""
            };
        }
        return "";
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        if (value is string str)
        {
            return str switch
            {
                "Giảm giá theo giá trị đơn hàng" => PromotionType.MinCount,
                "Giảm giá theo sản phẩm" => PromotionType.Product,
                _ => PromotionType.MinCount
            };
        }
        return PromotionType.MinCount;
    }
}