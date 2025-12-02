using ShoppingList.Models;
using ShoppingList.Storage;
using Microsoft.Maui.Controls;
using System.Linq;

namespace ShoppingList;

public partial class RecipesPage : ContentPage
{
    private List<RecipeModel> recipes;

    public RecipesPage()
    {
        InitializeComponent();

        recipes = RecipesStorage.Load();

        // je¿eli pusto – dodaj predefiniowane
        if (recipes.Count == 0)
        {
            recipes.Add(new RecipeModel
            {
                Name = "Naleœniki",
                Ingredients = new()
                {
                    new ProductModel { Name = "M¹ka", Quantity = 1, Unit = "kg" },
                    new ProductModel { Name = "Mleko", Quantity = 1, Unit = "l" },
                    new ProductModel { Name = "Jajka", Quantity = 6, Unit = "szt" },
                }
            });

            recipes.Add(new RecipeModel
            {
                Name = "Spaghetti Bolognese",
                Ingredients = new()
                {
                    new ProductModel { Name = "Makaron", Quantity = 1, Unit = "kg" },
                    new ProductModel { Name = "Miêso mielone", Quantity = 500, Unit = "g" },
                    new ProductModel { Name = "Pomidory", Quantity = 3, Unit = "szt" },
                }
            });

            RecipesStorage.Save(recipes);
        }

        // U¿ywamy BindableLayout: przypisz kolekcjê do kontenera
        BindableLayout.SetItemsSource(RecipesStack, recipes);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // prze³aduj listê przepisów po powrocie z AddRecipePage tak, aby nowo dodany przepis pojawi³ siê natychmiast
        recipes = RecipesStorage.Load();
        BindableLayout.SetItemsSource(RecipesStack, recipes);
    }

    private async void ShowIngredients(object sender, EventArgs e)
    {
        var recipe = (sender as Button).BindingContext as RecipeModel;

        string text = string.Join("\n", recipe.Ingredients.Select(i =>
            $"{i.Name} — {i.Quantity} {i.Unit}"));

        await DisplayAlert(recipe.Name, text, "OK");
    }

    // Teraz asynchroniczne — mo¿emy zapytaæ u¿ytkownika o kategoriê dla ka¿dego sk³adnika
    private async void ImportIngredients(object sender, EventArgs e)
    {
        var recipe = (sender as Button).BindingContext as RecipeModel;

        var categories = App.CurrentCategories;
        if (categories == null || categories.Count == 0)
        {
            await DisplayAlert("B³¹d", "Brak dostêpnych kategorii. Dodaj kategoriê najpierw.", "OK");
            return;
        }

        // przygotuj tablicê nazw kategorii do wyboru
        var categoryNames = categories.Select(c => c.Name).ToArray();

        // dla ka¿dego sk³adnika pytamy, do której kategorii przypisaæ
        foreach (var ingredient in recipe.Ingredients)
        {
            var matched = categories.FirstOrDefault(c => c.Name == ingredient.Category);
            CategoryModel targetCategory = matched;

            if (matched == null)
            {
                // Je¿eli u¿ytkownik ustawi³ kategoriê w przepisie przy dodawaniu sk³adnika, matched nie bêdzie null.
                // Jeœli nie — zapytaj u¿ytkownika o przypisanie (nawet gdy jest 1 kategoria).
                var choice = await DisplayActionSheet(
                    $"Wybierz kategoriê dla \"{ingredient.Name}\"",
                    "Pomiñ",
                    null,
                    categoryNames);

                if (string.IsNullOrEmpty(choice) || choice == "Pomiñ")
                    continue;

                targetCategory = categories.FirstOrDefault(c => c.Name == choice);
                if (targetCategory == null)
                    continue;

                // ustaw kategoriê w modelu produktu
                ingredient.Category = targetCategory.Name;
            }

            var newProduct = new ProductModel
            {
                Name = ingredient.Name,
                Quantity = ingredient.Quantity,
                Unit = ingredient.Unit,
                Category = targetCategory.Name,
                IsOptional = ingredient.IsOptional
            };

            targetCategory.Products.Add(newProduct);
        }

        ShoppingListStorage.Save(App.CurrentCategories);

        await DisplayAlert("Sukces", "Sk³adniki dodane do listy zakupów.", "OK");
    }

    private async void AddRecipeClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddRecipePage());
    }
}