using ShoppingList.Models;
using ShoppingList.Storage;
using System.Linq;

namespace ShoppingList;

public partial class AddRecipePage : ContentPage
{
    private List<ProductModel> ing = new();

    public AddRecipePage()
    {
        InitializeComponent();
    }

    private async void AddIngredientClicked(object sender, EventArgs e)
    {
        string name = await DisplayPromptAsync("Sk³adnik", "Nazwa:");
        string qty = await DisplayPromptAsync("Iloœæ", "Podaj iloœæ:");
        string unit = await DisplayPromptAsync("Miara", "np. kg, szt, l:");

        if (string.IsNullOrWhiteSpace(name)) return;

        var p = new ProductModel
        {
            Name = name,
            Quantity = int.TryParse(qty, out int q) ? q : 1,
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

        ing.Add(p);

        IngredientsStack.Children.Add(new Label
        {
            Text = string.IsNullOrWhiteSpace(p.Category)
                ? $"{p.Name} — {p.Quantity} {p.Unit}"
                : $"{p.Name} — {p.Quantity} {p.Unit} (kategoria: {p.Category})",
            FontSize = 16
        });
    }

    private void SaveRecipeClicked(object sender, EventArgs e)
    {
        var recipes = RecipesStorage.Load();

        recipes.Add(new RecipeModel
        {
            Name = NameEntry.Text,
            Ingredients = new List<ProductModel>(ing), // skopiuj listê, by unikn¹æ póŸnych mutacji
            // u¿yj wprowadzonego opisu lub domyœlnego lorem ipsum
            Description = string.IsNullOrWhiteSpace(DescriptionEditor?.Text)
                ? "Lorem ipsum dolor sit amet, consectetur adipiscing elit."
                : DescriptionEditor.Text.Trim()
        });

        RecipesStorage.Save(recipes);

        Navigation.PopAsync();
    }
}