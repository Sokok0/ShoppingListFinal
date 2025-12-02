using System.Text.Json;
using ShoppingList.Models;

namespace ShoppingList.Storage;

public static class RecipesStorage
{
    private const string FileName = "recipes.json";

    private static string GetFilePath()
    {
        return Path.Combine(FileSystem.AppDataDirectory, FileName);
    }

    public static List<RecipeModel> Load()
    {
        string filePath = GetFilePath();

        if (!File.Exists(filePath))
            return new List<RecipeModel>();

        string json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<RecipeModel>>(json)
               ?? new List<RecipeModel>();
    }

    public static void Save(List<RecipeModel> recipes)
    {
        string filePath = GetFilePath();

        string json = JsonSerializer.Serialize(recipes, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }
}