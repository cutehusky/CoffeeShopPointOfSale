using System.Collections.Generic;
using System.Collections.ObjectModel;
using DTO;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class IngredientCollectionViewModel: ICollectionViewModel<IngredientDTO>
    {
        public ObservableCollection<IngredientViewModel> Ingredients { get; set; } = new();

        public void Add(IEnumerable<IngredientDTO> ingredientDtos)
        {
            foreach (var dto in ingredientDtos)
            {
                Ingredients.Add(new IngredientViewModel(dto));
            }
        }

        public void Clear()
        {
            Ingredients.Clear();
        }
    }
}
