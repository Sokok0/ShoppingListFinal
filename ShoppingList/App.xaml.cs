using ShoppingList.Models;
using ShoppingList.Storage;
using System.Collections.ObjectModel;

namespace ShoppingList;

public enum ProductSortMode
{
    Default,
    ByName,
    ByQuantity,
    ByCategory
}

public partial class App : Application
{
    public static ObservableCollection<CategoryModel> CurrentCategories;

    // globalny tryb sortowania — domyślnie Default
    public static ProductSortMode CurrentSortMode { get; private set; } = ProductSortMode.Default;

    // event, na który widoki mogą się zapisać, by odświeżyć widok po zmianie sortowania
    public static event Action<ProductSortMode>? SortModeChanged;

    // event wywoływany kiedy zmieni się zawartość kategorii (import/eksport/edytowanie)
    public static event Action? CategoriesChanged;

    public App()
    {
        InitializeComponent();

        // globalne wczytanie XML
        CurrentCategories = ShoppingListStorage.Load();

        MainPage = new AppShell();
    }

    public static void SetSortMode(ProductSortMode mode)
    {
        if (CurrentSortMode == mode) return;
        CurrentSortMode = mode;
        SortModeChanged?.Invoke(mode);
    }

    // pomocnicza metoda do powiadamiania innych komponentów, można ją wywołać po zapisie/import
    public static void NotifyCategoriesChanged() => CategoriesChanged?.Invoke();
}