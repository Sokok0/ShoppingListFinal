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

    private async void RemoveCategoryClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is CategoryModel category)
        {
            bool confirm = await DisplayAlert("Usuñ kategoriê",
                $"Czy na pewno chcesz usun¹æ kategoriê „{category.Name}”? (usuwa równie¿ produkty w tej kategorii)",
                "Usuñ", "Anuluj");
            if (!confirm)
                return;

            categories.Remove(category);
            ShoppingListStorage.Save(App.CurrentCategories);

            // Powiadom inne widoki o zmianie kategorii
            App.NotifyCategoriesChanged();
        }
    }
}