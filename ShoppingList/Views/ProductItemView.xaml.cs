using ShoppingList.Models;
using ShoppingList.Storage;
using System.ComponentModel;
using Microsoft.Maui.Controls; // zapewnia TextDecorations

namespace ShoppingList.Views;

public partial class ProductItemView : ContentView
{
    public ProductModel Product { get; set; }

    public event EventHandler Removed;

    public ProductItemView(ProductModel product)
    {
        InitializeComponent();

        Product = product;
        if (Product != null)
            Product.PropertyChanged += Product_PropertyChanged;

        UpdateLabel();
        // checkbox teraz odzwierciedla stan "kupione"
        PurchasedCheck.IsChecked = Product.IsPurchased;
        UpdateVisuals();
    }

    private void UpdateLabel()
    {
        string label = Product.Name;
        if (Product.IsOptional)
            label += " (opcjonalny)";

        var unitPart = string.IsNullOrWhiteSpace(Product.Unit) ? "" : $" {Product.Unit}";
        ProductLabel.Text = $"{label} - {Product.Quantity}{unitPart}";
    }

    private void Product_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        // tylko odœwie¿amy gdy zmieni siê w³aœciwoœci wp³ywaj¹ce na wyœwietlanie
        if (e.PropertyName == nameof(ProductModel.Quantity)
            || e.PropertyName == nameof(ProductModel.Unit)
            || e.PropertyName == nameof(ProductModel.Name)
            || e.PropertyName == nameof(ProductModel.IsOptional)
            || e.PropertyName == nameof(ProductModel.IsPurchased))
        {
            Dispatcher.Dispatch(() =>
            {
                UpdateLabel();
                UpdateVisuals();
            });
        }
    }

    private void UpdateVisuals()
    {
        // Jeœli produkt jest oznaczony jako kupiony -> przekreœlenie i przygaszenie
        if (Product.IsPurchased)
        {
            ProductLabel.TextColor = Colors.Gray;
            ProductLabel.Opacity = 0.6;
            ProductLabel.TextDecorations = TextDecorations.Strikethrough;
        }
        else
        {
            // Nie kupione: normalny wygl¹d. Opcjonalnoœæ wyœwietlamy tylko w etykiecie (z UpdateLabel).
            ProductLabel.TextColor = Colors.Black;
            ProductLabel.Opacity = 1;
            ProductLabel.TextDecorations = TextDecorations.None;
        }
    }

    private void PurchasedChanged(object sender, CheckedChangedEventArgs e)
    {
        // checkbox teraz ustawia IsPurchased
        Product.IsPurchased = e.Value;
        UpdateVisuals();
        ShoppingListStorage.Save(App.CurrentCategories);
    }

    private void RemoveClicked(object sender, EventArgs e)
    {
        Removed?.Invoke(this, EventArgs.Empty);
    }
}