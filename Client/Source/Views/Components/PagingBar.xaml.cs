using System;
using System.Diagnostics;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CoffeeShopPointOfSale.Views.Components
{
    public sealed partial class PagingBar : UserControl
    {
        public delegate Task OnPageChanged(int offset, int limit);

        public event OnPageChanged? PageChanged;
        public PagingInfo PagingInfo { get; set; } = new();
        
        public PagingBar()
        {
            this.InitializeComponent();
            PagingInfo.PropertyChanged += async (sender, args) =>
            {
                if (args.PropertyName == nameof(PagingInfo.CurrentPage) 
                    && PagingInfo.CurrentPage != 0)
                {
                    Debug.WriteLine(PagingInfo.CurrentPage);
                    await PageChanged?.Invoke((PagingInfo.CurrentPage - 1) * 
                                                PagingInfo.PageSize, PagingInfo.PageSize)!;
                }
            };
        }

        public void UpdatePage()
        {
            PageChanged?.Invoke((PagingInfo.CurrentPage - 1) * 
                                      PagingInfo.PageSize, PagingInfo.PageSize);
        }
        
        private void FirstPage_Click(object sender, RoutedEventArgs e)
        {
            PagingInfo.SetPage(1);
        }

        private void LastPage_Click(object sender, RoutedEventArgs e)
        {
            PagingInfo.SetPage(PagingInfo.TotalPages);
        }

        private void PageNumberBox_OnValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
        {
            if (sender.Value != null)
            {
                int page = (int)sender.Value;
                if (page <= 0)
                    PagingInfo.SetPage(1);
                else if (page > PagingInfo.TotalPages)
                    PagingInfo.SetPage(PagingInfo.TotalPages);
                else
                    PagingInfo.SetPage(page);
            }
        }
        
        
        private void PageNumber_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && int.TryParse(btn.Content.ToString(), out int page))
            {
                Debug.WriteLine(page);
                PagingInfo.SetPage(page);
            }
        }

        private void PreviousPage_Click(object sender, RoutedEventArgs e)
        {
            PagingInfo.GoToPreviousPage();
        }

        private void NextPage_Click(object sender, RoutedEventArgs e)
        {
            PagingInfo.GoToNextPage();
        }
    }
}
