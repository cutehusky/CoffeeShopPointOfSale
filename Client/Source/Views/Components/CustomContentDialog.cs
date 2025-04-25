using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace CoffeeShopPointOfSale.Views.Components;

public class CustomContentDialog: ContentDialog
{
    protected object FormValue { get; set; } = null!;
    
    public string CustomCloseButtonText { get; set; } = "Cancel";
    public string CustomPrimaryButtonText { get; set; } = "OK";
    public delegate void ButtonAction(object formValue);
    public event ButtonAction? ButtonOkClick;
    public event ButtonAction? ButtonCancelClick;
    
    protected void ButtonOK_OnClick(object sender, RoutedEventArgs e)
    {
        if (!CheckValid())
        {
            return;
        }
        ButtonOkClick?.Invoke(FormValue);
        Hide();
    }
    
    protected virtual bool CheckValid()
    {
        return true;
    }

    protected void ButtonCancel_OnClick(object sender, RoutedEventArgs e)
    {
        ButtonCancelClick?.Invoke(FormValue);
        Hide();
    }
}