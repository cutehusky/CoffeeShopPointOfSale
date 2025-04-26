using System;
using System.Diagnostics;
using CoffeeShopPointOfSale.ViewModels;
using DTO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CoffeeShopPointOfSale.Views.Components
{
    public sealed partial class VoucherDialog : CustomContentDialog
    {
        public VoucherViewModel Voucher
        {
            get => (VoucherViewModel)FormValue;
            set => FormValue = value;
        }

        public VoucherDialog()
        {
            this.InitializeComponent();
        }

        protected override bool CheckValid()
        {
            if (Voucher.Code == null || Voucher.Code.Length == 0 || Voucher.Code.Trim().Length == 0)
                return false;
            if (Voucher.Code.Contains(" "))
                return false;
            if (Voucher.StartDate.Date + Voucher.StartTime >=
                Voucher.ValidUntil.Date + Voucher.ValidUntilTime)
                return false;
            if ((bool)Voucher.IsUnlimited!)
                Voucher.MaxUseCount = 0;
            else
                Voucher.MaxUseCount = Voucher.MaxUseCount < Voucher.UsedCount
                                    ? Voucher.UsedCount
                                    : Voucher.MaxUseCount;
            return true;
        }



        private void StartDatePicker_OnSelectedDateChanged(DatePicker sender, DatePickerSelectedValueChangedEventArgs args)
        {
            if (!args.NewDate.HasValue)
                return;
            if (args.NewDate.Value.Date + Voucher.StartTime
                > Voucher.ValidUntil.Date + Voucher.ValidUntilTime)
            {
                var untilDate = Voucher.ValidUntil.Date + Voucher.ValidUntilTime;
                untilDate = untilDate.AddDays(-1);
                Debug.WriteLine(untilDate);
                Voucher.StartDate = untilDate.Date;
                Voucher.StartTime = untilDate.TimeOfDay;
                // fix binding bug in time/date picker
                StartTimePicker.SelectedTime = untilDate.TimeOfDay;
                StartDatePicker.SelectedDate = untilDate.Date;
                return;
            }
            Voucher.StartDate = args.NewDate.Value.Date;
        }

        private void StartTimePicker_OnSelectedTimeChanged(TimePicker sender, TimePickerSelectedValueChangedEventArgs args)
        {
            if (!args.NewTime.HasValue)
                return;
            if (Voucher.StartDate.Date + args.NewTime.Value
                > Voucher.ValidUntil.Date + Voucher.ValidUntilTime)
            {
                var untilDate = Voucher.ValidUntil.Date + Voucher.ValidUntilTime;
                untilDate = untilDate.AddHours(-1);
                Debug.WriteLine(untilDate);
                Voucher.StartDate = untilDate.Date;
                Voucher.StartTime = untilDate.TimeOfDay;
                // fix binding bug in time/date picker
                StartDatePicker.SelectedDate = untilDate.Date;
                StartTimePicker.SelectedTime = untilDate.TimeOfDay;
                return;
            }
            Voucher.StartTime = args.NewTime.Value;
        }

        private void ValidUntilDatePicker_OnSelectedDateChanged(DatePicker sender, DatePickerSelectedValueChangedEventArgs args)
        {
            if (!args.NewDate.HasValue)
                return;
            if (Voucher.StartDate.Date + Voucher.StartTime >
                args.NewDate.Value.Date + Voucher.ValidUntilTime)
            {
                var startDate = Voucher.StartDate.Date + Voucher.StartTime;
                startDate = startDate.AddDays(1);
                Debug.WriteLine(startDate);
                Voucher.ValidUntil = startDate.Date;
                Voucher.ValidUntilTime = startDate.TimeOfDay;
                // fix binding bug in time/date picker
                UntilDatePicker.SelectedDate = startDate.Date;
                UntilTimePicker.SelectedTime = startDate.TimeOfDay;
                return;
            }
            Voucher.ValidUntil = args.NewDate.Value.Date;
        }

        private void ValidUntilTimePicker_OnSelectedTimeChanged(TimePicker sender, TimePickerSelectedValueChangedEventArgs args)
        {
            if (!args.NewTime.HasValue)
                return;
            if (Voucher.StartDate.Date + Voucher.StartTime
                > Voucher.ValidUntil.Date + args.NewTime.Value)
            {
                var startDate = Voucher.StartDate.Date + Voucher.StartTime;
                startDate = startDate.AddHours(1);
                Debug.WriteLine(startDate);
                Voucher.ValidUntil = startDate.Date;
                Voucher.ValidUntilTime = startDate.TimeOfDay;
                // fix binding bug in time/date picker
                UntilDatePicker.SelectedDate = startDate.Date;
                UntilTimePicker.SelectedTime = startDate.TimeOfDay;
                return;
            }
            Voucher.ValidUntilTime = args.NewTime.Value;
        }

        private void ToggleSwitch_OnToggled(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleSwitch toggleSwitch)
            {
                if (toggleSwitch.IsOn)
                {
                    MaxUseCountBox.Visibility = Visibility.Collapsed;
                    MaxUseCountTextBlock.Visibility = Visibility.Collapsed;
                }
                else
                {
                    MaxUseCountBox.Visibility = Visibility.Visible;
                    MaxUseCountTextBlock.Visibility = Visibility.Visible;
                    if (Voucher.MaxUseCount < Voucher.UsedCount)
                    {
                        Voucher.MaxUseCount = Voucher.UsedCount;
                    }
                }
            }
        }

        private void MaxUseCountBox_OnValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
        {
            if (double.IsNaN(sender.Value))
            {
                sender.Value = 0;
            }
        }
    }
}
