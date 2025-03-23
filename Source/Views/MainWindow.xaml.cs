using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;

namespace CoffeeShopPointOfSale.Views
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.InitializeComponent();

            HeaderText.Text = "Dashboard";
            HeaderIcon.Glyph = "\uE80F";
        }

        private void navigation_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            if (args.IsSettingsInvoked)
            {
                return;
            }

            var item = (NavigationViewItem)sender.SelectedItem;

            if (item.Tag != null)
            {
                string tag = (string)item.Tag;
                container.Navigate(Type.GetType($"{GetType().Namespace}.{tag}"));
            }
        }

        private void navigation_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItem is NavigationViewItem selectedItem)
            {
                // Get the selected item's text
                HeaderText.Text = selectedItem.Content.ToString();

                // Find the icon inside the selected item
                if (selectedItem.Icon is FontIcon fontIcon)
                {
                    HeaderIcon.Glyph = fontIcon.Glyph;
                }
                else if (selectedItem.Icon is SymbolIcon symbolIcon)
                {
                    HeaderIcon.Glyph = ((char)symbolIcon.Symbol).ToString();
                }
            }
        }
    }
}
