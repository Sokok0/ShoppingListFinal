using ShoppingList.Models;
using ShoppingList.Storage;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;
using System.IO; // StreamReader

namespace ShoppingList.Views;

public partial class ExportImportPage : ContentPage
{
    private ObservableCollection<CategoryModel> _categories;

    public ExportImportPage()
    {
        InitializeComponent();
        // korzystaj z centralnej kolekcji jako Ÿród³a prawdy
        _categories = App.CurrentCategories ?? ShoppingListStorage.Load();

        StatusLabel = this.FindByName<Label>("StatusLabel");
    }

    /// <summary>
    /// Eksportuje listê do pliku w katalogu Dokumenty i daje mo¿liwoœæ jego otwarcia.
    /// </summary>
    private async void ExportClicked(object sender, EventArgs e)
    {
        try
        {
            string path = ShoppingListExport.Export(_categories.ToList());

            bool open = await DisplayAlert("Eksport zakoñczony",
                $"Plik zapisano: {path}",
                "Otwórz",
                "OK");

            if (open)
            {
                await Launcher.OpenAsync(new OpenFileRequest
                {
                    File = new ReadOnlyFile(path)
                });
            }

            StatusLabel.Text = "Eksport zakoñczony.";
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"B³¹d eksportu: {ex.Message}";
        }
    }

    /// <summary>
    /// Importuje produkty z pliku i dopisuje je do istniej¹cych kategorii (lub pyta o przypisanie).
    /// U¿ywa OpenReadAsync() zamiast polegaæ na FullPath.
    /// </summary>
    private async void ImportClicked(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.PickAsync();

            if (result == null)
            {
                StatusLabel.Text = "Import anulowany.";
                return;
            }

            // Otwórz strumieñ i wczytaj JSON — FullPath mo¿e byæ niedostêpny na platformach mobilnych
            string json;
            using (var stream = await result.OpenReadAsync())
            using (var reader = new StreamReader(stream))
            {
                json = await reader.ReadToEndAsync();
            }

            List<ProductModel> imported = ShoppingListExport.ImportFromJson(json);

            var categories = App.CurrentCategories ?? _categories;
            var categoryNames = categories.Select(c => c.Name).ToArray();

            foreach (var product in imported)
            {
                var cat = categories.FirstOrDefault(c => c.Name == product.Category);

                if (cat == null)
                {
                    if (categoryNames.Length == 0)
                    {
                        continue;
                    }

                    var choice = await DisplayActionSheet(
                        $"Wybierz kategoriê dla \"{product.Name}\"",
                        "Pomiñ",
                        null,
                        categoryNames);

                    if (string.IsNullOrEmpty(choice) || choice == "Pomiñ")
                    {
                        continue;
                    }

                    cat = categories.FirstOrDefault(c => c.Name == choice);
                    if (cat == null)
                        continue;

                    product.Category = cat.Name;
                }

                cat.Products.Add(product);
            }

            // Zapiszemy wspóln¹ kolekcjê i powiadomimy aplikacjê o zmianie
            ShoppingListStorage.Save(App.CurrentCategories ?? _categories);
            App.NotifyCategoriesChanged();

            StatusLabel.Text = "Import zakoñczony.";
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"B³¹d importu: {ex.Message}";
        }
    }
}