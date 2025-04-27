using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using CoffeeShopPointOfSale.ViewModels;
using CoffeeShopPointOfSale.Views.Components;
using DTO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CoffeeShopPointOfSale.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class SalesPromotionFormPage : CustomFormPage
    {
        public SalesPromotionViewModel SalesPromotion
        {
            get => (SalesPromotionViewModel)FormValue;
            set => FormValue = value;
        }

        public ObservableCollection<string> PromotionTypeOption = new()
        {
            "Giảm giá theo giá trị đơn hàng",
            "Giảm giá theo sản phẩm"
        };


        public SalesPromotionFormPage()
        {
            this.InitializeComponent();
        }

        protected override bool CheckValid()
        {
            if (SalesPromotion.Name.Length == 0 || SalesPromotion.Name.Trim().Length == 0)
                return false;
            if (SalesPromotion.DiscountPercent > 100)
                return false;
            //if (SalesPromotion.StartDate.Date + SalesPromotion.StartTime < DateTime.Now)
            //    return false;
            //if (SalesPromotion.ValidUntil.Date + SalesPromotion.ValidUntilTime < DateTime.Now)
            //    return false;
            if (SalesPromotion.StartDate.Date + SalesPromotion.StartTime >=
                SalesPromotion.ValidUntil.Date + SalesPromotion.ValidUntilTime)
                return false;
            return true;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            if (e.Parameter is FormContent formContent)
            {
                ButtonOkClick += formContent.ButtonOkClick;
                ButtonCancelClick += formContent.ButtonCancelClick;
                CustomPrimaryButtonText = formContent.CustomPrimaryButtonText;
                CustomCloseButtonText = formContent.CustomCloseButtonText;
                Title = formContent.Title;
                var salesPromotionViewModel = formContent.FormValue as SalesPromotionViewModel;
                if (salesPromotionViewModel == null)
                    return;
                SalesPromotion = salesPromotionViewModel;
            }
        }


        private void StartDatePicker_OnSelectedDateChanged(DatePicker sender, DatePickerSelectedValueChangedEventArgs args)
        {
            if (!args.NewDate.HasValue)
                return;
            if (args.NewDate.Value.Date + SalesPromotion.StartTime
                > SalesPromotion.ValidUntil.Date + SalesPromotion.ValidUntilTime)
            {
                var untilDate = SalesPromotion.ValidUntil.Date + SalesPromotion.ValidUntilTime;
                untilDate = untilDate.AddDays(-1);
                Debug.WriteLine(untilDate);
                SalesPromotion.StartDate = untilDate.Date;
                SalesPromotion.StartTime = untilDate.TimeOfDay;
                // fix binding bug in time/date picker
                StartTimePicker.SelectedTime = untilDate.TimeOfDay;
                StartDatePicker.SelectedDate = untilDate.Date;
                return;
            }
            SalesPromotion.StartDate = args.NewDate.Value.Date;
        }

        private void StartTimePicker_OnSelectedTimeChanged(TimePicker sender, TimePickerSelectedValueChangedEventArgs args)
        {
            if (!args.NewTime.HasValue)
                return;
            if (SalesPromotion.StartDate.Date + args.NewTime.Value
                > SalesPromotion.ValidUntil.Date + SalesPromotion.ValidUntilTime)
            {
                var untilDate = SalesPromotion.ValidUntil.Date + SalesPromotion.ValidUntilTime;
                untilDate = untilDate.AddHours(-1);
                Debug.WriteLine(untilDate);
                SalesPromotion.StartDate = untilDate.Date;
                SalesPromotion.StartTime = untilDate.TimeOfDay;
                // fix binding bug in time/date picker
                StartDatePicker.SelectedDate = untilDate.Date;
                StartTimePicker.SelectedTime = untilDate.TimeOfDay;
                return;
            }
            SalesPromotion.StartTime = args.NewTime.Value;
        }

        private void ValidUntilDatePicker_OnSelectedDateChanged(DatePicker sender, DatePickerSelectedValueChangedEventArgs args)
        {
            if (!args.NewDate.HasValue)
                return;
            if (SalesPromotion.StartDate.Date + SalesPromotion.StartTime >
                args.NewDate.Value.Date + SalesPromotion.ValidUntilTime)
            {
                var startDate = SalesPromotion.StartDate.Date + SalesPromotion.StartTime;
                startDate = startDate.AddDays(1);
                Debug.WriteLine(startDate);
                SalesPromotion.ValidUntil = startDate.Date;
                SalesPromotion.ValidUntilTime = startDate.TimeOfDay;
                // fix binding bug in time/date picker
                UntilDatePicker.SelectedDate = startDate.Date;
                UntilTimePicker.SelectedTime = startDate.TimeOfDay;
                return;
            }
            SalesPromotion.ValidUntil = args.NewDate.Value.Date;
        }

        private void ValidUntilTimePicker_OnSelectedTimeChanged(TimePicker sender, TimePickerSelectedValueChangedEventArgs args)
        {
            if (!args.NewTime.HasValue)
                return;
            if (SalesPromotion.StartDate.Date + SalesPromotion.StartTime
                > SalesPromotion.ValidUntil.Date + args.NewTime.Value)
            {
                var startDate = SalesPromotion.StartDate.Date + SalesPromotion.StartTime;
                startDate = startDate.AddHours(1);
                Debug.WriteLine(startDate);
                SalesPromotion.ValidUntil = startDate.Date;
                SalesPromotion.ValidUntilTime = startDate.TimeOfDay;
                // fix binding bug in time/date picker
                UntilDatePicker.SelectedDate = startDate.Date;
                UntilTimePicker.SelectedTime = startDate.TimeOfDay;
                return;
            }
            SalesPromotion.ValidUntilTime = args.NewTime.Value;
        }

        private void PromoTypeSelector_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Debug.WriteLine(SalesPromotion.PromotionType == PromotionType.MinCount);
            if (SalesPromotion.PromotionType == PromotionType.MinCount)
            {
                ProductsDataGrid.Visibility = Visibility.Collapsed;
                ProductsListButtons.Visibility = Visibility.Collapsed;
                MinCount.Visibility = Visibility.Visible;
            }
            else
            {
                ProductsDataGrid.Visibility = Visibility.Visible;
                ProductsListButtons.Visibility = Visibility.Visible;
                MinCount.Visibility = Visibility.Collapsed;
            }
        }

        private async void AddButton_OnClick(object sender, RoutedEventArgs e)
        {
            var addProductDialog = new EditProductInDetailListDialog()
            {
                Title = "Thêm sản phẩm",
                XamlRoot = XamlRoot,
                CurrentProduct = new DetailedOrderViewModel(),
            };
            addProductDialog.ButtonOkClick += (value) =>
            {
                var addProduct = (DetailedOrderViewModel)value;
                foreach (var detailedOrderViewModel in SalesPromotion.ProductRequiredInstance)
                {
                    if (detailedOrderViewModel.ProductId != addProduct.ProductId)
                        continue;
                    detailedOrderViewModel.Quantity += addProduct.Quantity;
                    return;
                }
                SalesPromotion.ProductRequiredInstance.Add(addProduct);
            };
            await addProductDialog.ShowAsync();
        }

        private void ProductsDataGrid_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DelButton.IsEnabled = ProductsDataGrid.SelectedItem != null;
            AddQuantityButton.IsEnabled = ProductsDataGrid.SelectedItem != null;
            SubtractQuantityButton.IsEnabled = ProductsDataGrid.SelectedItem != null;
        }

        private void DelButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is DetailedOrderViewModel selectedItem)
            {
                SalesPromotion.ProductRequiredInstance.Remove(selectedItem);
            }
        }


        private void AddQuantityButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is DetailedOrderViewModel selectedItem)
            {
                selectedItem.Quantity++;
            }
        }

        private void SubtractQuantityButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is DetailedOrderViewModel selectedItem)
            {
                if (selectedItem.Quantity > 1)
                {
                    selectedItem.Quantity--;
                }
            }
        }
    }
}
