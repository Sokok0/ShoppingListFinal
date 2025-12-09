using ShoppingList.Models;
using ShoppingList.Storage;
using Microsoft.Maui.Controls;
using System.Linq;

namespace ShoppingList;

public partial class RecipesPage : ContentPage
{
    private List<RecipeModel> recipes;

    /// <summary>
    /// Konstruktor strony przepisów — ³aduje przepisy ze storage i ustawia BindableLayout.
    /// Jeœli brak przepisów, dodaje predefiniowane przyk³ady.
    /// </summary>
    public RecipesPage()
    {
        InitializeComponent();

        recipes = RecipesStorage.Load();

        if (recipes.Count == 0)
        {
            recipes.Add(new RecipeModel
            {
                Name = "Naleœniki",
                Description = "Lorem ipsum dolor sit amet, consectetur adipiscing elit.",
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
                Description = "Lorem ipsum dolor sit amet, consectetur adipiscing elit.",
                Ingredients = new()
                {
                    new ProductModel { Name = "Makaron", Quantity = 1, Unit = "kg" },
                    new ProductModel { Name = "Miêso mielone", Quantity = 500, Unit = "g" },
                    new ProductModel { Name = "Pomidory", Quantity = 3, Unit = "szt" },
                }
            });

            RecipesStorage.Save(recipes);
        }

        // przypisz kolekcjê do BindableLayout
        BindableLayout.SetItemsSource(RecipesStack, recipes);
    }

    /// <summary>
    /// Prze³adowanie listy przepisów po powrocie na stronê (np. po dodaniu).
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();
        recipes = RecipesStorage.Load();
        BindableLayout.SetItemsSource(RecipesStack, recipes);
    }

    /// <summary>
    /// Pokazuje alert z opisem przepisu (jeœli istnieje) i list¹ sk³adników.
    /// </summary>
    private async void ShowIngredients(object sender, EventArgs e)
    {
        var recipe = (sender as Button).BindingContext as RecipeModel;

        string text = "";

        if (!string.IsNullOrWhiteSpace(recipe.Description))
        {
            text += recipe.Description + "\n\n";
        }

        text += string.Join("\n", recipe.Ingredients.Select(i =>
            $"{i.Name} — {i.Quantity} {i.Unit}"));

        await DisplayAlert(recipe.Name, text, "OK");
    }

    /// <summary>
    /// Importuje sk³adniki przepisu do listy zakupów — pyta u¿ytkownika o kategoriê dla ka¿dego sk³adnika.
    /// </summary>
    private async void ImportIngredients(object sender, EventArgs e)
    {
        var recipe = (sender as Button).BindingContext as RecipeModel;

        var categories = App.CurrentCategories;
        if (categories == null || categories.Count == 0)
        {
            await DisplayAlert("B³¹d", "Brak dostêpnych kategorii. Dodaj kategoriê najpierw.", "OK");
            return;
        }

        var categoryNames = categories.Select(c => c.Name).ToArray();

        foreach (var ingredient in recipe.Ingredients)
        {
            var matched = categories.FirstOrDefault(c => c.Name == ingredient.Category);
            CategoryModel targetCategory = matched;

            if (matched == null)
            {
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

    /// <summary>
    /// Nawigacja do strony dodawania przepisu.
    /// </summary>
    private async void AddRecipeClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddRecipePage());
    }
}