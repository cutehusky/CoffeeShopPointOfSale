using System.Collections.ObjectModel;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.ViewModels;
using DTO;
using Microsoft.UI.Xaml.Controls;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CoffeeShopPointOfSale.Views.Components
{
    public sealed partial class EditProductInDetailListDialog : CustomContentDialog
    {
        private ObservableCollection<ProductDTO> Products { get; set; } = new();

        public DetailedOrderViewModel CurrentProduct
        {
            get => (DetailedOrderViewModel)FormValue;
            set => FormValue = value;
        }

        public EditProductInDetailListDialog()
        {
            this.InitializeComponent();
            Load();
        }

        protected override bool CheckValid()
        {
            if (ProductComboBox.SelectedItem == null)
                return false;
            if (CurrentProduct.Quantity <= 0)
                return false;
            return true;
        }

        private async void Load()
        {
            var productService = ServicesProvider.GetService<IProductService>()!;
            var res = await productService.GetAll(0, 0, 0);
            Products.Clear();
            foreach (var product in res.Item1)
            {
                Products.Add(product);
            }
        }

        private void ProductComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductComboBox.SelectedItem is ProductDTO product)
            {
                CurrentProduct.Name = product.Name!;
                CurrentProduct.ProductId = product.ProductId;
                CurrentProduct.Price = product.Price ?? 0;
                CurrentProduct.Quantity = 1;
            }
        }
    }
}
