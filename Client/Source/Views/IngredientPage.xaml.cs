using System;
using System.Collections.Generic;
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
using System.Collections.ObjectModel;
using DTO;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CoffeeShopPointOfSale.Views
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class IngredientPage : Page
    {
        public ObservableCollection<IngredientDTO> Ingredients { get; set; }


        public IngredientPage()
        {
            this.InitializeComponent();
            Ingredients = new ObservableCollection<IngredientDTO>
        {
            new IngredientDTO { Name = "Cà phê", Quantity = 20.52f, WarningThreshold = 20 , Unit = "ml" },
            new IngredientDTO { Name = "Hoa Oải Hương", Quantity = 1.5f, WarningThreshold = 10, Unit = "g" },
            new IngredientDTO { Name = "Bạch đậu khấu", Quantity = 0f, WarningThreshold = 5, Unit = "g" },
        };
            IngredientDataGrid.ItemsSource = Ingredients;
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }


}
