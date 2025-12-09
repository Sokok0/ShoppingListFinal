using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.Maui.Storage;
using ShoppingList.Models;

namespace ShoppingList.Storage;

public static class ShoppingListExport
{
    public static string Export(List<CategoryModel> categories)
    {
        // spłaszczamy listę produktów
        var flat = categories.SelectMany(c => c.Products).ToList();

        // serializacja do JSON
        string json = JsonSerializer.Serialize(flat, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        // spróbuj zapisać do katalogu Dokumenty; jeśli niedostępny, użyj AppData
        string documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        if (string.IsNullOrWhiteSpace(documents))
            documents = FileSystem.AppDataDirectory;

        string fileName = $"shopping_list_export_{DateTime.Now:yyyyMMdd_HHmmss}.json";
        string path = Path.Combine(documents, fileName);

        File.WriteAllText(path, json);

        return path; // zwracamy ścieżkę faktycznie zapisanego pliku
    }

    public static List<ProductModel> Import(string path)
    {
        if (!File.Exists(path))
            return new List<ProductModel>();

        string json = File.ReadAllText(path);

        return JsonSerializer.Deserialize<List<ProductModel>>(json)
               ?? new List<ProductModel>();
    }

    // Deserializacja bez dostępu do pliku fizycznego (używana z FilePicker.OpenReadAsync)
    public static List<ProductModel> ImportFromJson(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return new List<ProductModel>();

        return JsonSerializer.Deserialize<List<ProductModel>>(json)
               ?? new List<ProductModel>();
    }
}