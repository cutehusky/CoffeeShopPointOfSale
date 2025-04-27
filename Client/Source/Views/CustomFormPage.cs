using CoffeeShopPointOfSale.Views.Components;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace CoffeeShopPointOfSale.Views;

public class FormContent
{
    public object FormValue { get; set; } = null!;
    public string Title { get; set; } = "";
    public string CustomCloseButtonText { get; set; } = "Cancel";
    public string CustomPrimaryButtonText { get; set; } = "OK";
    public CustomFormPage.ButtonAction? ButtonOkClick;
    public CustomFormPage.ButtonAction? ButtonCancelClick;
}

public class CustomFormPage: Page
{
    public object FormValue { get; set; } = null!;
    
    public string Title { get; set; } = "";
    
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
    }

    protected void ButtonCancel_OnClick(object sender, RoutedEventArgs e)
    {
        ButtonCancelClick?.Invoke(FormValue);
    }
    
    protected virtual bool CheckValid()
    {
        return true;
    }
}