using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ShoppingList.Models;

public class ProductModel : INotifyPropertyChanged
{
    private string name = "";
    public string Name { get => name; set => SetProperty(ref name, value); }

    // zmieniono typ quantity na double, ¿eby obs³ugiwaæ wartoœci zmiennoprzecinkowe
    private double quantity = 1.0;
    public double Quantity { get => quantity; set => SetProperty(ref quantity, value); }

    private string category = "";
    public string Category { get => category; set => SetProperty(ref category, value); }

    private bool isPurchased;
    public bool IsPurchased { get => isPurchased; set => SetProperty(ref isPurchased, value); }

    private string unit = "";
    public string Unit { get => unit; set => SetProperty(ref unit, value); }

    private bool isOptional;
    public bool IsOptional { get => isOptional; set => SetProperty(ref isOptional, value); }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
    {
        if (EqualityComparer<T>.Default.Equals(backingStore, value))
            return false;
        backingStore = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}