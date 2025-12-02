using System.Text.Json;
using ShoppingList.Models;

namespace ShoppingList.Storage;

public static class ShoppingListExport
{
    private const string FileName = "shopping_list_export.json";

    public static string Export(List<CategoryModel> categories)
    {
        var flat = categories.SelectMany(c => c.Products).ToList();

        string json = JsonSerializer.Serialize(flat, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        string path = Path.Combine(FileSystem.CacheDirectory, FileName);
        File.WriteAllText(path, json);

        return path; // ten plik udostępniamy
    }

    public static List<ProductModel> Import(string path)
    {
        if (!File.Exists(path))
            return new List<ProductModel>();

        string json = File.ReadAllText(path);

        return JsonSerializer.Deserialize<List<ProductModel>>(json)
               ?? new List<ProductModel>();
    }
}