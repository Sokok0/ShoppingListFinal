using ShoppingList.Models;
using ShoppingList.Storage;

namespace ShoppingList.Views;

public partial class CategoryView : ContentView
{
    public CategoryModel Category { get; set; }

    /// <summary>
    /// Konstruktor widoku kategorii — ustawia etykietę, stan rozwinięcia i renderuje produkty.
    /// Subskrybuje zmiany kolekcji produktów i globalny tryb sortowania.
    /// </summary>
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

    /// <summary>
    /// Handler globalnej zmiany trybu sortowania — odświeża render produktów na UI thread.
    /// </summary>
    private void OnGlobalSortModeChanged(ProductSortMode mode)
    {
        Dispatcher.Dispatch(RenderProducts);
    }

    /// <summary>
    /// Przełącza stan rozwinięcia kategorii i aktualizuje UI (widoczność i symbol).
    /// </summary>
    private void ToggleExpand(object sender, EventArgs e)
    {
        Category.IsExpanded = !Category.IsExpanded;
        ProductsContainer.IsVisible = Category.IsExpanded;
        ExpandButton.Text = Category.IsExpanded ? "▲" : "▼";
    }

    /// <summary>
    /// Renderuje listę produktów jako kolekcję ProductItemView w kontenerze.
    /// Dodaje handler usuwania produktu, zapisuje zmiany i odświeża widok.
    /// </summary>
    private void RenderProducts()
    {
        ProductsContainer.Children.Clear();

        IEnumerable<ProductModel> productsToRender = Category.Products;
        if (productsToRender == null)
            return;

        var ordered = productsToRender
            .OrderBy(p => p.IsPurchased)
            .ToList();

        foreach (var product in ordered)
        {
            var view = new ProductItemView(product);

            view.Removed += (s, e) =>
            {
                Category.Products.Remove(product);
                ShoppingListStorage.Save(App.CurrentCategories);
                RenderProducts();
            };

            view.PurchasedToggled += (s, e) =>
            {
                Dispatcher.Dispatch(RenderProducts);
            };

            ProductsContainer.Children.Add(view);
        }

        ProductsContainer.IsVisible = Category.IsExpanded;
    }
}