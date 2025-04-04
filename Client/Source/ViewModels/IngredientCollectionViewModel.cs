using System.Collections.Generic;
using System.Collections.ObjectModel;
using DTO;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class IngredientCollectionViewModel
    {
        public ObservableCollection<IngredientViewModel> Ingredients { get; set; } = new();

        public void Add(IngredientDTO ingredientDto)
        {
            Ingredients.Add(new IngredientViewModel(ingredientDto));
        }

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

        public void Update(IngredientViewModel oldIngredient, IngredientViewModel newIngredient)
        {
            var index = Ingredients.IndexOf(oldIngredient);
            if (index >= 0)
            {
                // Can't assign it directly, got "Specified method is not supported"
                var item = Ingredients[index];
                item.Name = newIngredient.Name;
                item.Unit = newIngredient.Unit;
                item.Quantity = newIngredient.Quantity;
                item.WarningThreshold = newIngredient.WarningThreshold;
            }
        }


        public void Remove(IngredientViewModel ingredient)
        {
            Ingredients.Remove(ingredient);
        }
    }
}
