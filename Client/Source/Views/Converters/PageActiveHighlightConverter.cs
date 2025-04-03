using System;
using System.Diagnostics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;

namespace CoffeeShopPointOfSale.Views.Converters;

public class PageHighlightConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is int pageNumber 
            && ((App) Application.Current).MWindow.GetFrame().Content is IPaginationPage page && page.GetPageNumber() == pageNumber)
        {
            return new SolidColorBrush(Microsoft.UI.ColorHelper.FromArgb(0xff, 0x78, 0x56, 0x2a));
        }

        return new SolidColorBrush(Microsoft.UI.ColorHelper.FromArgb(0xff, 0xC6, 0xA9, 0x89));
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language) => throw new NotImplementedException();
}
