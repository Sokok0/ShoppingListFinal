using System.Collections.ObjectModel;

namespace ShoppingList.Models;

public class CategoryModel
{
    public string Name { get; set; }
    public ObservableCollection<ProductModel> Products { get; set; } = new();
    public bool IsExpanded { get; set; } = false;
}