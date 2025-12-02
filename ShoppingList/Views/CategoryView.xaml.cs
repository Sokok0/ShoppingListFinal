using ShoppingList.Models;
using ShoppingList.Storage;

namespace ShoppingList.Views;

public partial class CategoryView : ContentView
{
    public CategoryModel Category { get; set; }

    public CategoryView(CategoryModel category)
    {
        InitializeComponent();
        Category = category;
        CategoryLabel.Text = category.Name;

        // UI zgodnie ze stanem modelu na starcie
        ProductsContainer.IsVisible = Category.IsExpanded;
        ExpandButton.Text = Category.IsExpanded ? "▲" : "▼";

        // render zmian w kolekcji produktów
        RenderProducts();
        if (Category.Products != null)
            Category.Products.CollectionChanged += (s, e) => Dispatcher.Dispatch(RenderProducts);

        // subskrybuj zmiany globalnego trybu sortowania
        App.SortModeChanged += OnGlobalSortModeChanged;
    }

    private void OnGlobalSortModeChanged(ProductSortMode mode)
    {
        // odśwież render na UI thread
        Dispatcher.Dispatch(RenderProducts);
    }

    private void ToggleExpand(object sender, EventArgs e)
    {
        // Odwróć stan, od razu ustaw widoczność i znak
        Category.IsExpanded = !Category.IsExpanded;
        ProductsContainer.IsVisible = Category.IsExpanded;
        ExpandButton.Text = Category.IsExpanded ? "▲" : "▼";
    }

    private void RenderProducts()
    {
        ProductsContainer.Children.Clear();

        // Dodano wyznaczenie productsToRender
        IEnumerable<ProductModel> productsToRender = Category.Products;
        if (productsToRender == null)
            return;

        foreach (var product in productsToRender)
        {
            var view = new ProductItemView(product);

            view.Removed += (s, e) =>
            {
                Category.Products.Remove(product);
                ShoppingListStorage.Save(App.CurrentCategories);
                RenderProducts();
            };

            ProductsContainer.Children.Add(view);
        }

        // upewnij się, że widoczność kontenera jest zgodna z flagą (na wypadek dynamicznych zmian)
        ProductsContainer.IsVisible = Category.IsExpanded;
    }
}