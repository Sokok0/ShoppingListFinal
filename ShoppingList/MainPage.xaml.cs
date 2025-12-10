using ShoppingList.Models;
using ShoppingList.Storage;
using System.Collections.ObjectModel;
using System.Xml;
using Microsoft.Maui.Controls;
using System.Linq;

namespace ShoppingList;

public partial class MainPage : ContentPage
{
    private ObservableCollection<CategoryModel> categories;

    public MainPage()
    {
        InitializeComponent();

        categories = App.CurrentCategories;

        if (categories.Count == 0)
        {
            categories.Add(new CategoryModel { Name = "Nabiał" });
            categories.Add(new CategoryModel { Name = "Warzywa" });
            categories.Add(new CategoryModel { Name = "Pieczywo" });
            ShoppingListStorage.Save(App.CurrentCategories);
        }

        // ustaw ItemsSource bez .ToList() aby zachować obserwowalność
        CategoryPicker.ItemsSource = categories;
        CategoryPicker.ItemDisplayBinding = new Binding("Name");
    }

    // Odśwież Picker przy każdym pojawieniu się strony (np. po dodaniu kategorii)
    protected override void OnAppearing()
    {
        base.OnAppearing();
        CategoryPicker.ItemsSource = App.CurrentCategories;
        CategoryPicker.ItemDisplayBinding = new Binding("Name");
    }

    private async void AddProductClicked(object sender, EventArgs e)
    {
        if (CategoryPicker.SelectedItem == null)
        {
            await DisplayAlert("Błąd", "Musisz wybrać kategorię!", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            await DisplayAlert("Błąd", "Podaj nazwę produktu", "OK");
            return;
        }

        // parsuj ilość z Entry (default 1.0) - teraz double
        double quantity = 1.0;
        if (!string.IsNullOrWhiteSpace(QuantityEntry.Text))
            double.TryParse(QuantityEntry.Text, out quantity);

        var product = new ProductModel
        {
            Name = NameEntry.Text.Trim(),
            Quantity = Math.Max(1.0, quantity),
            Unit = UnitPicker.SelectedItem?.ToString() ?? "szt"
        };

        // ustaw właściwości powiązane z UI (dawniej pominięte)
        product.IsOptional = OptionalCheckBox?.IsChecked ?? false;

        var selectedCategory = CategoryPicker.SelectedItem as CategoryModel;
        if (selectedCategory == null)
        {
            await DisplayAlert("Błąd", "Musisz wybrać kategorię!", "OK");
            return;
        }

        // przypisz kategorię produktu (ułatwia import/eksport oraz późniejsze wyszukiwanie)
        product.Category = selectedCategory.Name;

        var category = App.CurrentCategories.FirstOrDefault(c => c.Name == selectedCategory.Name);
        if (category == null)
        {
            await DisplayAlert("Błąd", "Wybrana kategoria nie została znaleziona.", "OK");
            return;
        }
        category.Products.Add(product);
        ShoppingListStorage.Save(App.CurrentCategories);

        NameEntry.Text = "";
        QuantityEntry.Text = "";
        OptionalCheckBox.IsChecked = false;
    }

    private void IncreaseQuantityClicked(object sender, EventArgs e)
    {
        double q = 1.0;
        if (!string.IsNullOrWhiteSpace(QuantityEntry.Text))
            double.TryParse(QuantityEntry.Text, out q);

        q++;
        QuantityEntry.Text = q.ToString();
    }

    private void DecreaseQuantityClicked(object sender, EventArgs e)
    {
        double q = 1.0;
        if (!string.IsNullOrWhiteSpace(QuantityEntry.Text))
            double.TryParse(QuantityEntry.Text, out q);

        q = Math.Max(1.0, q - 1.0);
        QuantityEntry.Text = q.ToString();
    }
}