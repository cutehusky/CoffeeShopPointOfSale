using System;
using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using DTO;
using CoffeeShopPointOfSale.ViewModels;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.Source.Views.Components;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class IngredientPage : Page
    {
        public IngredientCollectionViewModel IngredientsViewModel { get; set; } = new();

        private readonly IIngredientService _ingredientService;

        public IngredientPage()
        {
            this.InitializeComponent();

            // Get service provider from App.xaml.cs
            _ingredientService = ServicesProvider.GetService<IIngredientService>() ?? throw new NullReferenceException("IIngredientService is not registered.");

            LoadIngredients();
        }

        private async void LoadIngredients()
        {
            var ingredients = await _ingredientService.GetAll(0, 100);
            IngredientsViewModel.Clear();
            IngredientsViewModel.Add(ingredients.Item1);
        }

        private async void OpenIngredientDialog(IngredientViewModel? ingredient = null)
        {
            var dialog = new IngredientDialog(ingredient?.ToDTO() ?? new IngredientDTO());
            dialog.XamlRoot = this.XamlRoot;

            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                if (ingredient == null)
                {
                    if (await _ingredientService.Add(dialog.Ingredient))
                    {
                        IngredientsViewModel.Add(dialog.Ingredient);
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
                        // Force rerender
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
            var hasSelection = IngredientDataGrid.SelectedItem != null;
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
                }
                else
                {
                    // TODO: Show error
                }
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e) => OpenIngredientDialog();
    }
}
