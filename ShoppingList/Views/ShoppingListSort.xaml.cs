using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;
using ShoppingList.Models;
using ShoppingList.Storage;
using Microsoft.Maui.Controls; // dla BindableLayout, CheckedChangedEventArgs itp.

namespace ShoppingList.Views;

public partial class ShoppingListSort : ContentPage
{
    // Nie trzymamy lokalnych snapshotów — korzystamy z App.CurrentCategories jako Ÿród³a prawdy.

    public ShoppingListSort()
    {
        InitializeComponent();

        SortPicker = this.FindByName<Picker>("SortPicker");
        if (SortPicker != null)
            SortPicker.SelectedIndexChanged += OnSortChanged;

        // Subskrybuj zmiany kategorii (np. po imporcie)
        App.CategoriesChanged += OnCategoriesChanged;

        RefreshList();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshList();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (SortPicker != null)
            SortPicker.SelectedIndexChanged -= OnSortChanged;
        App.CategoriesChanged -= OnCategoriesChanged;
    }

    private void RefreshList()
    {
        var categories = App.CurrentCategories ?? new ObservableCollection<CategoryModel>();

        IEnumerable<ProductModel> list = categories
            .SelectMany(c => c.Products)
            .Where(p => !p.IsPurchased);

        // Pobierz referencje do kontrolek - u¿ywamy istniej¹cego pola jeœli jest, a w przeciwnym razie FindByName
        var sp = SortPicker ?? this.FindByName<Picker>("SortPicker");
        var pl = this.FindByName<VerticalStackLayout>("ProductsList") ?? (BindableLayout.GetItemsSource(ProductsList) != null ? ProductsList : null);

        int selected = sp?.SelectedIndex ?? -1;

        // U¿ywamy SelectedIndex zamiast porównywania surowych stringów (bezproblemowe przy problemach z kodowaniem)
        list = selected switch
        {
            1 => list.OrderBy(p => p.Name),
            2 => list.OrderBy(p => p.Quantity),
            _ => list.OrderBy(p => p.Category),
        };

        // Ustaw Ÿród³o elementów na znalezionym kontenerze
        BindableLayout.SetItemsSource(pl ?? ProductsList, list.ToList());
    }

    private void OnSortChanged(object sender, EventArgs e) => RefreshList();

    private void OnCategoriesChanged()
    {
        Dispatcher.Dispatch(RefreshList);
    }

    private void PurchasedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox cb && cb.BindingContext is ProductModel product)
        {
            product.IsPurchased = e.Value;
            // zawsze zapisujemy g³ówn¹ kolekcjê
            ShoppingListStorage.Save(App.CurrentCategories);
            RefreshList();
        }
    }
}