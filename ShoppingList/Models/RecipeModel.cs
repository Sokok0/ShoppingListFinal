namespace ShoppingList.Models;

public class RecipeModel
{
    public string Name { get; set; }
    public List<ProductModel> Ingredients { get; set; } = new();
    // Krótki opis przepisu (np. "puszyste ciasto z trzech składników")
    public string Description { get; set; } = "Lorem ipsum dolor sit amet, consectetur adipiscing elit.";
    // Szczegółowe przygotowanie / kroki wykonania
    public string Preparation { get; set; } = "";
}