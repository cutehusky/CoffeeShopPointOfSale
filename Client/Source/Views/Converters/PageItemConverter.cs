using System;
using System.Diagnostics;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;

namespace CoffeeShopPointOfSale.Views.Converters;

public class PageHighlightConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is int pageNumber
            && ((App)Application.Current).MWindow.GetFrame().Content is IPaginationPage page)
        {
            if (page.GetPageNumber() == pageNumber)
            {
                return new SolidColorBrush(ColorHelper.FromArgb(0xff, 0x5f, 0x40, 0x1b));
            }
            return new SolidColorBrush(ColorHelper.FromArgb(0xff, 0xC6, 0xA9, 0x89));
        }

        return new SolidColorBrush(Colors.Transparent);
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language) => throw new NotImplementedException();
}

public class PageItemActiveConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        return value is int;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}