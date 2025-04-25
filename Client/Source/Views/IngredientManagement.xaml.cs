using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using DTO;
using CoffeeShopPointOfSale.ViewModels;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using IngredientDialog = CoffeeShopPointOfSale.Views.Components.IngredientDialog;
using System.Threading.Tasks;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class IngredientManagement : Page
    {
        public IngredientCollectionViewModel IngredientsViewModel { get; set; } = new();
        private IngredientStatusFilter _filter = IngredientStatusFilter.All;
        // Track the last selected index (used for reselection after refresh)
        private int _lastSelectedIndex = -2;

        public IngredientManagement()
        {
            this.InitializeComponent();
            PagingBar.PagingInfo.PageSize = 5;
        }

        /// <summary>
        /// Loads ingredients based on the specified offset and limit.
        /// Updates the paging bar with the total items.
        /// </summary>
        private async Task LoadIngredients(int offset, int limit)
        {
            var ingredientService = ServicesProvider.GetService<IIngredientService>()!;
            var (ingredients, count) = await ingredientService.GetAll(offset, limit, (int)_filter);
            IngredientsViewModel.Clear();
            IngredientsViewModel.Add(ingredients);
            PagingBar.PagingInfo.TotalItems = count;

            // Reselect the previous selection if available.
            if (_lastSelectedIndex < -1)
                return;
            if (_lastSelectedIndex == -1)
                IngredientDataGrid.SelectedIndex = IngredientsViewModel.Ingredients.Count - 1;
            else if (_lastSelectedIndex < IngredientsViewModel.Ingredients.Count)
                IngredientDataGrid.SelectedIndex = _lastSelectedIndex;
            else
                IngredientDataGrid.SelectedIndex = IngredientsViewModel.Ingredients.Count - 1;
            _lastSelectedIndex = -2;
        }

        private void IngredientDataGrid_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelection = IngredientDataGrid.SelectedItem != null;
            UpdateButton.IsEnabled = hasSelection;
            DelButton.IsEnabled = hasSelection;
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (IngredientDataGrid.SelectedItem is not IngredientViewModel selectedIngredient)
                return;

            var ingredientService = ServicesProvider.GetService<IIngredientService>()!;
            var deleteDialog = new ContentDialog
            {
                Title = "Xác nhận xóa",
                Content = $"Bạn có chắc chắn muốn xóa nguyên liệu \"{selectedIngredient.Name}\"?",
                PrimaryButtonText = "Xóa",
                CloseButtonText = "Hủy",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.XamlRoot
            };

            if (await deleteDialog.ShowAsync() == ContentDialogResult.Primary)
            {
                if (await ingredientService.DeleteById(selectedIngredient.IngredientId))
                {
                    if (IngredientDataGrid.SelectedIndex == 0
                        && PagingBar.PagingInfo.CurrentPage > 1)
                        _lastSelectedIndex = -1;
                    else
                        _lastSelectedIndex = IngredientDataGrid.SelectedIndex;
                    PagingBar.PagingInfo.ForceRefresh();
                }
                else
                {
                    ShowError("Xóa nguyên liệu thất bại");
                    _lastSelectedIndex = IngredientDataGrid.SelectedIndex;
                    PagingBar.PagingInfo.ForceRefresh();
                }
            }
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var ingredientService = ServicesProvider.GetService<IIngredientService>()!;
            var dialog = new IngredientDialog()
            {
                XamlRoot = this.XamlRoot,
                Title = "Thêm nguyên liệu",
                Ingredient = new IngredientViewModel(),
                CustomCloseButtonText = "Hủy",
                CustomPrimaryButtonText = "Thêm"
            };
            dialog.ButtonOkClick += async value =>
            {
                var viewModel = (IngredientViewModel)value;
                var dto = viewModel.ToDTO();
                var res = await ingredientService.Add(dto);
                if (res)
                {
                    _lastSelectedIndex = 0;
                    PagingBar.PagingInfo.ForceSetPage(1);
                }
                else
                {
                    ShowError("Thêm nguyên liệu thất bại");
                }
            };
            await dialog.ShowAsync();
        }

        /// <summary>
        /// Called when a different state filter is selected.
        /// Resets the page to 1.
        /// </summary>
        private void StateFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                _filter = (IngredientStatusFilter)comboBox.SelectedIndex;
                PagingBar?.PagingInfo?.ForceSetPage(1);
            }
        }

        /// <summary>
        /// Event handler called whenever the paging bar changes page.
        /// Calculates the offset and reloads the ingredients.
        /// </summary>
        private Task PagingBar_OnPageChanged(int offset, int limit)
        {
            return LoadIngredients(offset, limit);
        }
        
        private void ShowError(string message)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                var dialog = new ContentDialog
                {
                    XamlRoot = this.XamlRoot,
                    Title = "Lỗi",
                    Content = message,
                    CloseButtonText = "OK"
                };
                dialog.ShowAsync();
            });
        }

        private async void UpdateButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (IngredientDataGrid.SelectedItem is not IngredientViewModel selectedIngredient)
                return;
            var ingredientService = ServicesProvider.GetService<IIngredientService>()!;
            var dialog = new IngredientDialog()
            {
                XamlRoot = this.XamlRoot,
                Title = "Sửa nguyên liệu",
                Ingredient = selectedIngredient,
                CustomCloseButtonText = "Hủy",
                CustomPrimaryButtonText = "Cập nhật"
            };
            dialog.ButtonOkClick += async value =>
            {
                var viewModel = (IngredientViewModel)value;
                var dto = viewModel.ToDTO();
                if (await ingredientService.Update(dto))
                {
                    _lastSelectedIndex = 0;
                    PagingBar.PagingInfo.ForceSetPage(1);
                }
                else
                {
                    ShowError("Cập nhật nguyên liệu thất bại");
                    _lastSelectedIndex = IngredientDataGrid.SelectedIndex;
                    PagingBar.PagingInfo.ForceRefresh();
                }
            };
            await dialog.ShowAsync();
        }
    }
}
