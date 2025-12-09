using ShoppingList.Models;
using ShoppingList.Storage;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Storage;
using System.IO;

namespace ShoppingList.Views;

public partial class ExportImportPage : ContentPage
{
    // Usuñ lokalne kopie, u¿ywaj App.CurrentCategories bezpoœrednio
    public ExportImportPage()
    {
        InitializeComponent();
        StatusLabel = this.FindByName<Label>("StatusLabel");
    }

    private async void ExportClicked(object sender, EventArgs e)
    {
        try
        {
            string path = ShoppingListExport.Export((App.CurrentCategories ?? ShoppingListStorage.Load()).ToList());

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

            string json;
            using (var stream = await result.OpenReadAsync())
            using (var reader = new StreamReader(stream))
            {
                json = await reader.ReadToEndAsync();
            }

            List<ProductModel> imported = ShoppingListExport.ImportFromJson(json);

            var categories = App.CurrentCategories ?? ShoppingListStorage.Load();
            var categoryNames = categories.Select(c => c.Name).ToArray();

            foreach (var product in imported)
            {
                var cat = categories.FirstOrDefault(c => c.Name == product.Category);

                if (cat == null)
                {
                    if (categoryNames.Length == 0) continue;

                    var choice = await DisplayActionSheet(
                        $"Wybierz kategoriê dla \"{product.Name}\"",
                        "Pomiñ",
                        null,
                        categoryNames);

                    if (string.IsNullOrEmpty(choice) || choice == "Pomiñ") continue;

                    cat = categories.FirstOrDefault(c => c.Name == choice);
                    if (cat == null) continue;

                    product.Category = cat.Name;
                }

                cat.Products.Add(product);
            }

            ShoppingListStorage.Save(App.CurrentCategories ?? categories);
            App.NotifyCategoriesChanged();

            StatusLabel.Text = "Import zakoñczony.";
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"B³¹d importu: {ex.Message}";
        }
    }
}