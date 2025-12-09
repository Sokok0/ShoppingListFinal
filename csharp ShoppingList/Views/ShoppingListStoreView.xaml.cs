using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;
using ShoppingList.Models;
using ShoppingList.Storage;
using Microsoft.Maui.Controls; // dla BindableLayout, CheckedChangedEventArgs itp.

namespace ShoppingList.Views;

public partial class ShoppingListStoreView : ContentPage
{
    // u¿ywaj App.CurrentCategories jako Ÿród³a prawdy
    private ObservableCollection<CategoryModel> _categories = new();
    private ObservableCollection<ProductModel> _allProducts = new();

    public ShoppingListStoreView()
    {
        InitializeComponent();

        SortPicker = this.FindByName<Picker>("SortPicker");
        if (SortPicker != null)
        {
            SortPicker.SelectedIndexChanged += OnSortChanged;
        }

        // subskrybuj powiadomienie o zmianie kategorii (np. po imporcie)
        App.CategoriesChanged += OnCategoriesChanged;

        LoadData();
        RefreshList();
    }

    private void LoadData()
    {
        _categories = App.CurrentCategories ?? new ObservableCollection<CategoryModel>();
        _allProducts = new ObservableCollection<ProductModel>(_categories.SelectMany(c => c.Products));
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadData();
        RefreshList();
    }

    private void RefreshList()
    {
        IEnumerable<ProductModel> list = _allProducts
            .Where(p => !p.IsPurchased);

        string sort = SortPicker?.SelectedItem as string;

        list = sort switch
        {
            "Nazwa" => list.OrderBy(p => p.Name),
            "Iloœæ" => list.OrderBy(p => p.Quantity),
            _ => list.OrderBy(p => p.Category),
        };

        BindableLayout.SetItemsSource(ProductsList, list.ToList());
    }

    private void OnSortChanged(object sender, EventArgs e)
    {
        RefreshList();
    }

    private void OnCategoriesChanged()
    {
        // Dispatcher ¿eby wykonaæ aktualizacjê na UI thread
        Dispatcher.Dispatch(() =>
        {
            LoadData();
            RefreshList();
        });
    }

    private void PurchasedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox cb && cb.BindingContext is ProductModel product)
        {
            product.IsPurchased = e.Value;
            ShoppingListStorage.Save(App.CurrentCategories);
            RefreshList();
        }
    }
}