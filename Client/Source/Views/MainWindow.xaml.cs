using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using CoffeeShopPointOfSale.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI;
using Microsoft.UI.Windowing;

namespace CoffeeShopPointOfSale.Views
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public HeaderViewModel HeaderViewModel { get; set; }
        public MainWindow()
        {
            this.InitializeComponent();

            IntPtr hWnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            WindowId myWndId = Win32Interop.GetWindowIdFromWindow(hWnd);
            AppWindow appWindow = AppWindow.GetFromWindowId(myWndId);
            appWindow.TitleBar.ExtendsContentIntoTitleBar = true;

            HeaderViewModel = new HeaderViewModel()
            {
                Text = "Dashboard",
                Glyph = "\uE80F"
            };

            Container.Navigate(typeof(Dashboard));
        }
        
        public Frame GetFrame()
        {
            return Container;
        }

        private void Navigation_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            if (args.IsSettingsInvoked)
            {
                return;
            }

            var item = (NavigationViewItem)sender.SelectedItem;

            if (item.Tag != null)
            {
                string tag = (string)item.Tag;
                Container.Navigate(Type.GetType($"{GetType().Namespace}.{tag}"));
            }
        }


        private void Navigation_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItem is NavigationViewItem selectedItem)
            {
                if (selectedItem.Tag == null)
                {
                    return;
                }
                // Get the selected item's text
                HeaderViewModel.Text = selectedItem.Content.ToString()!;

                // Find the icon inside the selected item
                if (selectedItem.Icon is FontIcon fontIcon)
                {
                    HeaderViewModel.Glyph = fontIcon.Glyph;
                }
                else if (selectedItem.Icon is SymbolIcon symbolIcon)
                {
                    HeaderViewModel.Glyph = ((char)symbolIcon.Symbol).ToString();
                }
            }
        }
    }
}
