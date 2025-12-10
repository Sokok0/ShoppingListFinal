using ShoppingList.Models;
using ShoppingList.Storage;
using System.Linq;

namespace ShoppingList;

public partial class AddRecipePage : ContentPage
{
    // Lista sk³adników tymczasowo dodawanych do przepisu
    private List<ProductModel> ing = new();

    /// <summary>
    /// Konstruktor strony dodawania przepisu — inicjalizuje komponenty XAML.
    /// </summary>
    public AddRecipePage()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Obs³uga klikniêcia przycisku "Dodaj sk³adnik".
    /// </summary>
    private async void AddIngredientClicked(object sender, EventArgs e)
    {
        string name = await DisplayPromptAsync("Sk³adnik", "Nazwa:");
        string qty = await DisplayPromptAsync("Iloœæ", "Podaj iloœæ:");
        string unit = await DisplayPromptAsync("Miara", "np. kg, szt, l:");

        if (string.IsNullOrWhiteSpace(name)) return;

        var p = new ProductModel
        {
            Name = name,
            // obs³uga wartoœci zmiennoprzecinkowych
            Quantity = double.TryParse(qty, out double q) ? q : 1.0,
            Unit = unit
        };

        var categories = App.CurrentCategories;
        if (categories != null && categories.Count > 0)
        {
            var names = categories.Select(c => c.Name).ToArray();
            var choice = await DisplayActionSheet($"Wybierz kategoriê dla \"{p.Name}\"", "Pomiñ", null, names);
            if (!string.IsNullOrEmpty(choice) && choice != "Pomiñ")
            {
                p.Category = choice;
            }
        }

        // dodaj sk³adnik do lokalnej listy przepisu
        ing.Add(p);

        // zaktualizuj UI listy sk³adników (prosty Label)
        string qtyText = (p.Quantity % 1 == 0) ? ((int)p.Quantity).ToString() : p.Quantity.ToString();
        IngredientsStack.Children.Add(new Label
        {
            Text = string.IsNullOrWhiteSpace(p.Category)
                ? $"{p.Name} — {qtyText} {p.Unit}"
                : $"{p.Name} — {qtyText} {p.Unit} (kategoria: {p.Category})",
            FontSize = 16
        });
    }

    /// <summary>
    /// Obs³uga klikniêcia "Zapisz przepis".
    /// </summary>
    private void SaveRecipeClicked(object sender, EventArgs e)
    {
        var recipes = RecipesStorage.Load();

        recipes.Add(new RecipeModel
        {
            Name = NameEntry.Text,
            Ingredients = new List<ProductModel>(ing), // skopiuj listê
            Description = string.IsNullOrWhiteSpace(DescriptionEditor?.Text)
                ? (ShortDescriptionEntry?.Text ?? "Lorem ipsum dolor sit amet, consectetur adipiscing elit.")
                : DescriptionEditor.Text.Trim(),
            Preparation = string.IsNullOrWhiteSpace(PreparationEditor?.Text) ? "" : PreparationEditor.Text.Trim()
        });

        RecipesStorage.Save(recipes);

        // powrót do listy przepisów
        Navigation.PopAsync();
    }
}