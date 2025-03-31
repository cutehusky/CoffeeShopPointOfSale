using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using DTO;
using CoffeeShopPointOfSale.Source.Views.Components;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.Services.RestServices;
using System.Net.Http;
using CoffeeShopPointOfSale.Services;
using System.Reflection;

// To learn more about WinUI, see: http://aka.ms/winui-project-info.

namespace CoffeeShopPointOfSale.Views
{
    /// <summary>
    /// Page for managing ingredients.
    /// </summary>
    public sealed partial class IngredientPage : Page
    {
        public ObservableCollection<IngredientDTO> Ingredients { get; set; } = new();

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
            Console.WriteLine(ingredients.Count);
            Ingredients.Clear();
            foreach (var ingredient in ingredients)
            {
                Ingredients.Add(ingredient);
            }
            IngredientDataGrid.ItemsSource = Ingredients;
        }

        private async void OpenIngredientDialog(IngredientDTO? ingredient = null)
        {
            var dialog = new IngredientDialog(ingredient ?? new IngredientDTO());
            dialog.XamlRoot = this.XamlRoot;

            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary)
            {
                if (ingredient == null)
                {
                    if (await _ingredientService.Add(dialog.Ingredient))
                    {
                        Ingredients.Add(dialog.Ingredient);
                    }
                    else
                    {
                        // TODO: Show error
                    }
                }
                else
                {
                    if (await _ingredientService.Update(dialog.Ingredient))
                    {
                        var index = Ingredients.IndexOf(ingredient);
                        if (index >= 0)
                        {
                            Ingredients.RemoveAt(index);
                            Ingredients.Insert(index, dialog.Ingredient);
                        }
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
            if (IngredientDataGrid.SelectedItem != null)
            {
                UpdateButton.IsEnabled = true;
                DelButton.IsEnabled = true;
            }
            else
            {
                UpdateButton.IsEnabled = false;
                DelButton.IsEnabled = false;
            }
        }


        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (IngredientDataGrid.SelectedItem is IngredientDTO ingredient)
            {
                OpenIngredientDialog(ingredient);
            }
            else
            {
                UpdateButton.IsEnabled = false; // Ensure button is disabled if no selection
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (IngredientDataGrid.SelectedItem is not IngredientDTO selectedIngredient)
            {
                DelButton.IsEnabled = false; // Disable if nothing is selected
                return;
            }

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
                    Ingredients.Remove(selectedIngredient);
                }
                else
                {
                    // TODO: Show error
                }
            }

            // Refresh selection state
            IngredientDataGrid.SelectedItem = null;
            UpdateButton.IsEnabled = false;
            DelButton.IsEnabled = false;
        }



        private void AddButton_Click(object sender, RoutedEventArgs e) => OpenIngredientDialog();


    }
}
