using ShoppingList.Models;
using ShoppingList.Storage;
using System.Collections.ObjectModel; // Dodaj ten using
using System.Linq;

namespace ShoppingList.Views;

public partial class ExportImportPage : ContentPage
{
    private ObservableCollection<CategoryModel> _categories; // Zmieñ typ na ObservableCollection

    public ExportImportPage()
    {
        InitializeComponent();
        _categories = ShoppingListStorage.Load();

        StatusLabel = this.FindByName<Label>("StatusLabel");
    }

    private async void ExportClicked(object sender, EventArgs e)
    {
        try
        {
            string file = ShoppingListExport.Export(_categories.ToList()); // Zamieñ na ToList() je¿eli Export wymaga List

            await Share.RequestAsync(new ShareFileRequest
            {
                Title = "Udostêpnij listê zakupów",
                File = new ShareFile(file)
            });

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

            List<ProductModel> imported = ShoppingListExport.Import(result.FullPath);

            // Dopisujemy produkty do kategorii wg nazwy kategorii.
            // Je¿eli produkt nie ma kategorii lub nie ma dopasowania, pozwalamy wybraæ spoœród dostêpnych kategorii.
            var categoryNames = _categories.Select(c => c.Name).ToArray();

            foreach (var product in imported)
            {
                var cat = _categories.FirstOrDefault(c => c.Name == product.Category);

                if (cat == null)
                {
                    // zapytaj u¿ytkownika, do której kategorii przypisaæ produkt
                    if (categoryNames.Length == 0)
                    {
                        // brak kategorii w aplikacji — pomijamy
                        continue;
                    }

                    var choice = await DisplayActionSheet(
                        $"Wybierz kategoriê dla \"{product.Name}\"",
                        "Pomiñ",
                        null,
                        categoryNames);

                    if (string.IsNullOrEmpty(choice) || choice == "Pomiñ")
                    {
                        // u¿ytkownik pomin¹³ przypisanie
                        continue;
                    }

                    cat = _categories.FirstOrDefault(c => c.Name == choice);
                    if (cat == null)
                        continue;

                    // ustaw kategoriê w modelu produktu
                    product.Category = cat.Name;
                }

                cat.Products.Add(product);
            }

            ShoppingListStorage.Save(_categories); // Teraz typ siê zgadza

            StatusLabel.Text = "Import zakoñczony.";
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"B³¹d importu: {ex.Message}";
        }
    }
}