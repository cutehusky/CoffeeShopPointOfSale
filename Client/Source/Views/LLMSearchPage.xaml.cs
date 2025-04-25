using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.Services.RestServices;
using CoffeeShopPointOfSale.ViewModels;
using Microsoft.UI.Xaml.Controls;
using System;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class LLMSearchPage : Page
    {
        private int _displayedType = -1;
        public LLMSearchViewModel ViewModel { get; } = new LLMSearchViewModel();

        public LLMSearchPage()
        {
            this.InitializeComponent();
        }

        private void LLMComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = (ComboBoxItem)LLMComboBox.SelectedItem;
            if (selectedItem != null)
            {
                var selectedIndex = LLMComboBox.Items.IndexOf(selectedItem);
                _displayedType = selectedIndex;

                if (_displayedType == 0)
                {
                    LLMDataTypeComboBox.IsEnabled = true;
                    LLMSearchTextBox.IsEnabled = false;
                    LLMSearchButton.IsEnabled = false;
                } 
                else if (_displayedType == 1)
                {
                    LLMDataTypeComboBox.IsEnabled = false;
                    LLMSearchTextBox.IsEnabled = true;
                    LLMSearchButton.IsEnabled = true;

                    ViewModel.DataType = LLMSearchViewModel.DataTypes.Chart;
                }
            }
        }

        private void LLMDataTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = (ComboBoxItem)LLMDataTypeComboBox.SelectedItem;
            if (selectedItem != null && _displayedType != -1)
            {
                LLMSearchTextBox.IsEnabled = true;
                LLMSearchButton.IsEnabled = true;

                var selectedIndex = LLMDataTypeComboBox.Items.IndexOf(selectedItem);
                ViewModel.DataType = (LLMSearchViewModel.DataTypes)selectedIndex;
            }
        }

        private async void LLMSearchButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            var LLMService = ServicesProvider.GetService<ILLMService>() ?? throw new NullReferenceException("ILLMService is not registered.");
            var promptText = LLMSearchTextBox.Text;
            LLMSearchViewModel.DataTypes dataType = ViewModel.DataType;

            ViewModel.FlatData.Clear();

            if (_displayedType == 1) // Chart View
            {
                LLMResultChart.Visibility = Microsoft.UI.Xaml.Visibility.Visible;
                LLMResultListView.Visibility = Microsoft.UI.Xaml.Visibility.Collapsed;

                var chartData = await LLMService.GetLLMSearchChart(promptText);
                if (chartData != null)
                {
                    ViewModel.DTOFormat = chartData;
                }
            } else // Table View
            {
                LLMResultChart.Visibility = Microsoft.UI.Xaml.Visibility.Collapsed;
                LLMResultListView.Visibility = Microsoft.UI.Xaml.Visibility.Visible;

                if (dataType == LLMSearchViewModel.DataTypes.Order)
                {
                    var orders = await LLMService.GetLLMSearchOrder(promptText);
                    if (orders != null)
                    {
                        ViewModel.DTOFormat = orders;
                    }
                }
                else if (dataType == LLMSearchViewModel.DataTypes.Ingredient)
                {
                    var ingredients = await LLMService.GetLLMSearchIngredient(promptText);
                    if (ingredients != null)
                    {
                        ViewModel.DTOFormat = ingredients;
                    }
                }
                else if (dataType == LLMSearchViewModel.DataTypes.Product)
                {
                    var products = await LLMService.GetLLMSearchProduct(promptText);
                    if (products != null)
                    {
                        ViewModel.DTOFormat = products;
                    }
                }
                else if (dataType == LLMSearchViewModel.DataTypes.Invoice)
                {
                    var invoices = await LLMService.GetLLMSearchInvoice(promptText);
                    if (invoices != null)
                    {
                        ViewModel.DTOFormat = invoices;
                    }
                }
                else if (dataType == LLMSearchViewModel.DataTypes.Device)
                {
                    var devices = await LLMService.GetLLMSearchDevice(promptText);
                    if (devices != null)
                    {
                        ViewModel.DTOFormat = devices;
                    }
                }
            }
        }
    }
}
