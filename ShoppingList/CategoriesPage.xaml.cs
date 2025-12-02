using ShoppingList.Models;
using ShoppingList.Storage;
using System.Collections.ObjectModel;

namespace ShoppingList;

public partial class CategoriesPage : ContentPage
{
    private ObservableCollection<CategoryModel> categories;

    public CategoriesPage()
    {
        InitializeComponent();

        categories = App.CurrentCategories;
        CategoriesList.ItemsSource = categories;
    }

    private void AddCategoryClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CategoryEntry.Text))
            return;

        categories.Add(new CategoryModel { Name = CategoryEntry.Text });
        ShoppingListStorage.Save(App.CurrentCategories);

        CategoryEntry.Text = "";
    }
}