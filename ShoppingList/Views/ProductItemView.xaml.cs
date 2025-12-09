using ShoppingList.Models;
using ShoppingList.Storage;
using System.ComponentModel;
using Microsoft.Maui.Controls; // zapewnia TextDecorations

namespace ShoppingList.Views;

public partial class ProductItemView : ContentView
{
    public ProductModel Product { get; set; }

    public event EventHandler Removed;

    /// <summary>
    /// Konstruktor elementu produktu w liœcie — ustawia binding i subskrybuje zmiany modelu.
    /// </summary>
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

    /// <summary>
    /// Aktualizuje tekstowy opis elementu (nazwa, iloœæ, jednostka, opcjonalnoœæ).
    /// </summary>
    private void UpdateLabel()
    {
        string label = Product.Name;
        if (Product.IsOptional)
            label += " (opcjonalny)";

        var unitPart = string.IsNullOrWhiteSpace(Product.Unit) ? "" : $" {Product.Unit}";
        ProductLabel.Text = $"{label} - {Product.Quantity}{unitPart}";
    }

    /// <summary>
    /// Reaguje na PropertyChanged z modelu — odœwie¿a UI gdy zmieniaj¹ siê istotne w³aœciwoœci.
    /// </summary>
    private void Product_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        // tylko odœwie¿amy gdy zmieni siê w³aœciwoœæ wp³ywaj¹ca na wyœwietlanie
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

    /// <summary>
    /// Aktualizuje wygl¹d elementu (przekreœlenie/przygaszenie) w zale¿noœci od IsPurchased.
    /// </summary>
    private void UpdateVisuals()
    {
        if (Product.IsPurchased)
        {
            ProductLabel.TextColor = Colors.Gray;
            ProductLabel.Opacity = 0.6;
            ProductLabel.TextDecorations = TextDecorations.Strikethrough;
        }
        else
        {
            ProductLabel.TextColor = Colors.Black;
            ProductLabel.Opacity = 1;
            ProductLabel.TextDecorations = TextDecorations.None;
        }
    }

    /// <summary>
    /// Handler zmiany checkboxa — aktualizuje model, zapisuje i odœwie¿a wygl¹d.
    /// </summary>
    private void PurchasedChanged(object sender, CheckedChangedEventArgs e)
    {
        Product.IsPurchased = e.Value;
        UpdateVisuals();
        ShoppingListStorage.Save(App.CurrentCategories);
    }

    /// <summary>
    /// Obs³uga klikniêcia usuniêcia elementu — wyzwala zdarzenie Removed.
    /// </summary>
    private void RemoveClicked(object sender, EventArgs e)
    {
        Removed?.Invoke(this, EventArgs.Empty);
    }
}