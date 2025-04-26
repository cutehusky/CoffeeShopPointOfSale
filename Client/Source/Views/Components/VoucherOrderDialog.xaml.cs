using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;

namespace CoffeeShopPointOfSale.Views.Components
{
    public sealed partial class VoucherOrderDialog : CustomContentDialog
    {
        public ObservableCollection<VoucherDTO> AvailableVouchers { get; } = new();
        public VoucherDTO SelectedVoucher
        {
            get => (VoucherDTO)FormValue;
            set => FormValue = value;
        }
        public string EnteredCode
        {
            get => (string)FormValue;
            set => FormValue = value;
        }

        public VoucherOrderDialog()
        {
            InitializeComponent();
            LoadVouchers();
        }

        private async void LoadVouchers()
        {
            var voucherService = ServicesProvider.GetService<IVoucherService>()!;
            var vouchers = await voucherService.GetAll(0, 0, (int)VoucherStatusFilter.Active);
            AvailableVouchers.Clear();
            foreach (var voucher in vouchers.Item1)
            {
                AvailableVouchers.Add(voucher);
            }
        }

        private void VoucherComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (VoucherComboBox.SelectedItem is VoucherDTO voucher)
            {
                SelectedVoucher = voucher;
                CodeTextBox.Text = voucher.Code; // Auto-fill code when selecting from combo
            }
        }

        private void CodeTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            EnteredCode = CodeTextBox.Text;
            // Clear combo selection when typing
            if (!string.IsNullOrEmpty(EnteredCode))
            {
                VoucherComboBox.SelectedItem = null;
            }
        }

        protected override bool CheckValid()
        {
            if (string.IsNullOrEmpty(EnteredCode))
                return false;
            return true;
        }
    }
}