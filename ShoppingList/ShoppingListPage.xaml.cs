using ShoppingList.Models;
using ShoppingList.Storage;
using ShoppingList.Views;
using System.Collections.ObjectModel;

namespace ShoppingList;

public partial class ShoppingListPage : ContentPage
{
    private ObservableCollection<CategoryModel> categories;

    public ShoppingListPage()
    {
        InitializeComponent();

        categories = App.CurrentCategories;

        // odœwie¿aj listê kategorii gdy kolekcja siê zmieni
        if (categories != null)
            categories.CollectionChanged += (s, e) => Dispatcher.Dispatch(RenderCategories);

        RenderCategories();
    }

    private void RenderCategories()
    {
        CategoriesContainer.Children.Clear();

        foreach (var c in categories)
            CategoriesContainer.Children.Add(new CategoryView(c));
    }
}