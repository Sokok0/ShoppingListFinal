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
    // u¿ytkuj App.CurrentCategories jako Ÿród³o prawdy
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

        LoadData();
        RefreshList();
    }

    private void LoadData()
    {
        // korzystaj z centralnej kolekcji trzymanej w App (jedna instancja dla ca³ej aplikacji)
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

        // przeka¿ listê produktów (nie tworzymy nowych obiektów produktów)
        BindableLayout.SetItemsSource(ProductsList, list.ToList());
    }

    private void OnSortChanged(object sender, EventArgs e)
    {
        RefreshList();
    }

    private void PurchasedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox cb && cb.BindingContext is ProductModel product)
        {
            // zmieniamy istniej¹c¹ instancjê produktu (ta sama instancja w App.CurrentCategories)
            product.IsPurchased = e.Value;

            // zapisujemy centraln¹ kolekcjê — dziêki temu inne widoki, które obserwuj¹ App.CurrentCategories
            // oraz INotifyPropertyChanged na ProductModel dostan¹ powiadomienia
            ShoppingListStorage.Save(App.CurrentCategories);

            // odœwie¿amy listê widoku
            RefreshList();
        }
    }
}