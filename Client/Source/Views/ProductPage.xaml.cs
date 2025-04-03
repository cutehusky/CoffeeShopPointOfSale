using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using DTO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.Source.ViewModels;
using CommunityToolkit.WinUI.UI.Controls;
using CoffeeShopPointOfSale.ViewModels;
using CoffeeShopPointOfSale.Views.Components;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class ProductPage : Page
    {
        // The collection of products displayed on the page.
        public ProductCollectionViewModel ProductViewModel { get; set; } = new();

        // Collection of available ingredients loaded from the database.
        private ObservableCollection<IngredientDTO> _availableIngredients = new();

        // Collection to track the ingredients selected for the new product.
        public ObservableCollection<IngredientSelectionViewModel> SelectedIngredients { get; set; } = new();

        public ProductPage()
        {
            this.InitializeComponent();
            PagingBar.PagingInfo.PageSize = 20;
            // Bind the selected ingredients ListView to our ObservableCollection.
            Add_SelectedIngredientsList.ItemsSource = SelectedIngredients;
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            await LoadProducts(0, 20);
            await LoadIngredients();
        }

        // Loads products from the product service.
        private async Task LoadProducts(int offset, int limit)
        {
            ProductViewModel.Clear();
            var productService = ServicesProvider.GetService<IProductService>()!;
            // Assuming GetAll returns a collection of ProductDTO.
            var res = await productService.GetAll(0, 0);
            ProductViewModel.Clear();
            ProductViewModel.Add(res.Item1);
            PagingBar.PagingInfo.TotalItems = res.Item2;

        }

        // Loads available ingredients from the ingredient service and binds them to the ComboBox.
        private async Task LoadIngredients()
        {
            var ingredientService = ServicesProvider.GetService<IIngredientService>()!;
            var ingredients = await ingredientService.GetAll(0, 0);
            _availableIngredients = new ObservableCollection<IngredientDTO>(ingredients.Item1);
            Add_IngredientComboBox.ItemsSource = _availableIngredients;
        }

        // Clears the Add Product dialog fields and shows the dialog.
        private async void ButtonAddProductDialog_OnClick(object sender, RoutedEventArgs e)
        {
            Add_ProductName.Text = "";
            Add_ProductCategory.Text = "";
            Add_ProductPrice.Text = "";
            Add_EstimatedPrepTime.Text = "";
            Add_ProductDescription.Text = "";
            SelectedIngredients.Clear();
            Add_IngredientComboBox.SelectedItem = null;
            Add_IngredientAmount.Text = "";
            await AddProductDialog.ShowAsync();
        }

        // Adds a selected ingredient and its amount to the SelectedIngredients collection.
        private void ButtonAddIngredient_OnClick(object sender, RoutedEventArgs e)
        {
            if (Add_IngredientComboBox.SelectedItem is IngredientDTO selectedIngredient)
            {
                if (float.TryParse(Add_IngredientAmount.Text, out float amount))
                {
                    // Create a new selection and add it.
                    var selection = new IngredientSelectionViewModel
                    {
                        IngredientId = selectedIngredient.IngredientId,
                        Name = selectedIngredient.Name,
                        Amount = amount
                    };
                    SelectedIngredients.Add(selection);

                    // Optionally clear the fields after adding.
                    Add_IngredientComboBox.SelectedItem = null;
                    Add_IngredientAmount.Text = "";
                }
                else
                {
                    // TODO: Display error for invalid amount.
                }
            }
            else
            {
                // TODO: Display error for no ingredient selected.
            }
        }

        // Removes a selected ingredient from the SelectedIngredients collection.
        private void ButtonRemoveIngredient_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is IngredientSelectionViewModel selection)
            {
                SelectedIngredients.Remove(selection);
            }
        }

        // Creates a new ProductDTO using the Add dialog fields and the selected ingredients.
        private async void ButtonAddProduct_OnClick(object sender, RoutedEventArgs e)
        {
            var productService = ServicesProvider.GetService<IProductService>()!;
            var productDto = new ProductDTO()
            {
                Name = Add_ProductName.Text,
                Category = Add_ProductCategory.Text,
                Price = float.TryParse(Add_ProductPrice.Text, out float price) ? price : (float?)null,
                EstimatedPrepTime = int.TryParse(Add_EstimatedPrepTime.Text, out int prepTime) ? prepTime : (int?)null,
                Description = Add_ProductDescription.Text,
                // Map the selected ingredients to a list of Tuple<Guid, float>.
                ProductIngredients = new List<Tuple<Guid, float>>(
                    SelectedIngredients.Select(si => Tuple.Create(si.IngredientId, si.Amount))
                ),
                ProductIngredientInstances = new List<Tuple<IngredientDTO, float>>(
                    SelectedIngredients.Select(si =>
                        Tuple.Create(
                            _availableIngredients.First(ing => ing.IngredientId == si.IngredientId),
                            si.Amount
                        )
                    )
                )
            };

            if (await productService.Add(productDto))
            {
                ProductViewModel.Add(productDto);
                AddProductDialog.Hide();
            }
            else
            {
                // TODO: Display error message.
            }
        }

        private void ButtonAddProductDialogCancel_OnClick(object sender, RoutedEventArgs e)
        {
            AddProductDialog.Hide();
        }

        // Deletes the selected product.
        private async void ButtonDeleteProduct_OnClick(object sender, RoutedEventArgs e)
        {
            if (ProductsListView.SelectedItem == null)
                return;

            var productService = ServicesProvider.GetService<IProductService>()!;
            var product = (ProductViewModel)ProductsListView.SelectedItem;
            int idx = ProductsListView.SelectedIndex;
            bool res = await productService.DeleteById(product.ProductId);
            if (res)
            {
                ProductViewModel.RemoveAt(idx);
            }
            else
            {
                // TODO: Display error message.
            }
        }

        // Enables or disables Edit and Delete buttons based on selection.
        private void ProductsListView_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is DataGrid listView)
            {
                var selectedItem = listView.SelectedItem;
                if (selectedItem != null)
                {
                    EditProductButton.IsEnabled = true;
                    DelProductButton.IsEnabled = true;
                }
                else
                {
                    EditProductButton.IsEnabled = false;
                    DelProductButton.IsEnabled = false;
                }
            }
        }

        // Opens the Edit Product dialog with the selected product's details.
        private async void ButtonEditProductDialog_OnClick(object sender, RoutedEventArgs e)
        {
            if (ProductsListView.SelectedItem == null)
                return;

            var product = (ProductViewModel)ProductsListView.SelectedItem;
            Edit_ProductName.Text = product.Name;
            Edit_ProductCategory.Text = product.Category;
            Edit_ProductPrice.Text = product.Price.HasValue ? product.Price.ToString() : "";
            Edit_EstimatedPrepTime.Text = product.EstimatedPrepTime.HasValue ? product.EstimatedPrepTime.ToString() : "";
            Edit_ProductDescription.Text = product.Description;
            await EditProductDialog.ShowAsync();
        }

        // Saves the updated product information.
        private async void ButtonEditProduct_OnClick(object sender, RoutedEventArgs e)
        {
            if (ProductsListView.SelectedItem == null)
                return;

            var product = (ProductViewModel)ProductsListView.SelectedItem;
            int idx = ProductsListView.SelectedIndex;
            var productService = ServicesProvider.GetService<IProductService>()!;
            var productDto = new ProductDTO()
            {
                ProductId = product.ProductId,
                Name = Edit_ProductName.Text,
                Category = Edit_ProductCategory.Text,
                Price = float.TryParse(Edit_ProductPrice.Text, out float price) ? price : (float?)null,
                EstimatedPrepTime = int.TryParse(Edit_EstimatedPrepTime.Text, out int prepTime) ? prepTime : (int?)null,
                Description = Edit_ProductDescription.Text
                // If editing ingredients is needed, add that mapping here.
            };

            if (await productService.Update(productDto))
            {
                ProductViewModel.Update(idx, productDto);
            }
            else
            {
                // TODO: Display error message.
            }
            EditProductDialog.Hide();
        }

        private void ButtonEditProductDialogCancel_OnClick(object sender, RoutedEventArgs e)
        {
            EditProductDialog.Hide();
        }

        private Task PagingBar_OnPageChanged(int offset, int limit)
        {
            return LoadProducts((PagingBar.PagingInfo.CurrentPage - 1) *
                       PagingBar.PagingInfo.PageSize, PagingBar.PagingInfo.PageSize);
        }
    }

    // Helper view model to track ingredient selections in the Add Product dialog.
    public class IngredientSelectionViewModel
    {
        public Guid IngredientId { get; set; }
        public string Name { get; set; }
        public float Amount { get; set; }
    }
}
