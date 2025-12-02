using ShoppingList.Models;
using System.Collections.ObjectModel;
using System.Xml.Serialization;

namespace ShoppingList.Storage;

public static class ShoppingListStorage
{
    private static string FilePath =>
        Path.Combine(FileSystem.AppDataDirectory, "categories.xml");

    public static void Save(ObservableCollection<CategoryModel> categories)
    {
        var serializer = new XmlSerializer(typeof(ObservableCollection<CategoryModel>));
        using var writer = new StreamWriter(FilePath);
        serializer.Serialize(writer, categories);
    }

    public static ObservableCollection<CategoryModel> Load()
    {
        try
        {
            if (!File.Exists(FilePath))
                return new ObservableCollection<CategoryModel>();

            var serializer = new XmlSerializer(typeof(ObservableCollection<CategoryModel>));
            using var reader = new StreamReader(FilePath);
            return (ObservableCollection<CategoryModel>)serializer.Deserialize(reader);
        }
        catch
        {
            return new ObservableCollection<CategoryModel>();
        }
    }
}