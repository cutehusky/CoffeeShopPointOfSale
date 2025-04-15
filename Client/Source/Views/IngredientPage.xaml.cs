using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using DTO;
using CoffeeShopPointOfSale.ViewModels;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using IngredientDialog = CoffeeShopPointOfSale.Views.Components.IngredientDialog;
using CoffeeShopPointOfSale.Views.Components;
using System.Threading.Tasks;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class IngredientPage : Page
    {
        public IngredientCollectionViewModel IngredientsViewModel { get; set; } = new();
        private readonly IIngredientService _ingredientService;
        private IngredientStatusFilter _filter = IngredientStatusFilter.All;
        // Track the last selected index (used for reselection after refresh)
        private int _lastSelectedIndex = -2;

        public IngredientPage()
        {
            this.InitializeComponent();
            _ingredientService = ServicesProvider.GetService<IIngredientService>() ?? throw new NullReferenceException("IIngredientService is not registered.");

            if (PagingBar != null && PagingBar.PagingInfo != null)
            {
                PagingBar.PagingInfo.PageSize = 10;
            }

            LoadIngredients(0, PagingBar.PagingInfo.PageSize);
        }

        /// <summary>
        /// Loads ingredients based on the specified offset and limit.
        /// Updates the paging bar with the total items.
        /// </summary>
        private async void LoadIngredients(int offset, int limit)
        {
            var (ingredients, count) = await _ingredientService.GetAll(offset, limit, (int)_filter);
            IngredientsViewModel.Clear();
            IngredientsViewModel.Add(ingredients);

            if (PagingBar != null && PagingBar.PagingInfo != null)
            {
                PagingBar.PagingInfo.TotalItems = count;
            }

            // Reselect the previous selection if available.
            if (_lastSelectedIndex >= 0 && _lastSelectedIndex < IngredientsViewModel.Ingredients.Count)
            {
                IngredientDataGrid.SelectedIndex = _lastSelectedIndex;
            }
            else
            {
                IngredientDataGrid.SelectedIndex = -1;
            }
            _lastSelectedIndex = -2;
        }

        private async void OpenIngredientDialog(IngredientViewModel? ingredient = null)
        {
            var dialog = new IngredientDialog(ingredient?.ToDTO() ?? new IngredientDTO())
            {
                XamlRoot = this.XamlRoot
            };

            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                if (ingredient == null)
                {
                    if (await _ingredientService.Add(dialog.Ingredient))
                    {
                        IngredientsViewModel.Add(dialog.Ingredient);
                        if (PagingBar?.PagingInfo != null)
                            LoadIngredients((PagingBar.PagingInfo.CurrentPage - 1) * PagingBar.PagingInfo.PageSize,
                                            PagingBar.PagingInfo.PageSize);
                    }
                    else
                    {
                        // TODO: Show error
                    }
                }
                else
                {
                    var updatedIngredient = new IngredientViewModel(dialog.Ingredient);
                    if (await _ingredientService.Update(dialog.Ingredient))
                    {
                        IngredientsViewModel.Update(ingredient, updatedIngredient);
                        // Force DataGrid refresh
                        IngredientDataGrid.ItemsSource = null;
                        IngredientDataGrid.ItemsSource = IngredientsViewModel.Ingredients;
                    }
                    else
                    {
                        // TODO: Show error
                    }
                }
            }
        }

        private void IngredientDataGrid_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelection = IngredientDataGrid.SelectedItem != null;
            UpdateButton.IsEnabled = hasSelection;
            DelButton.IsEnabled = hasSelection;
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (IngredientDataGrid.SelectedItem is IngredientViewModel ingredient)
            {
                OpenIngredientDialog(ingredient);
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (IngredientDataGrid.SelectedItem is not IngredientViewModel selectedIngredient)
                return;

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
                if (await _ingredientService.DeleteById(selectedIngredient.IngredientId))
                {
                    IngredientsViewModel.Remove(selectedIngredient);
                    _lastSelectedIndex = IngredientDataGrid.SelectedIndex;
                    if (PagingBar?.PagingInfo != null)
                    {
                        // Reload the current page
                        LoadIngredients((PagingBar.PagingInfo.CurrentPage - 1) * PagingBar.PagingInfo.PageSize,
                                        PagingBar.PagingInfo.PageSize);
                    }
                }
                else
                {
                    // TODO: Show error
                }
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e) => OpenIngredientDialog();

        /// <summary>
        /// Called when a different state filter is selected.
        /// Resets the page to 1.
        /// </summary>
        private void StateFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                _filter = (IngredientStatusFilter)comboBox.SelectedIndex;
                if (PagingBar?.PagingInfo != null)
                {
                    PagingBar.PagingInfo.ForceSetPage(1);
                }
            }
        }

        /// <summary>
        /// Event handler called whenever the paging bar changes page.
        /// Calculates the offset and reloads the ingredients.
        /// </summary>
        private Task PagingBar_OnPageChanged(int offset, int limit)
        {
            LoadIngredients(offset, limit);
            return Task.CompletedTask;
        }
    }
}
