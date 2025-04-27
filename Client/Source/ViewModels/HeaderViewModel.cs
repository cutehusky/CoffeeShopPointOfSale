

namespace CoffeeShopPointOfSale.ViewModels;

public class HeaderViewModel: ViewModelBase
{
    private string _glyph = "";
    private string _text = "";

    public string Glyph
    {
        get => _glyph;
        set => SetProperty(ref _glyph, value);
    }

    public string Text
    {
        get => _text;
        set => SetProperty(ref _text, value);
    }
}