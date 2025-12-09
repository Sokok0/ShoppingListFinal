namespace ShoppingList.Models;

public class RecipeModel
{
    public string Name { get; set; }
    public List<ProductModel> Ingredients { get; set; } = new();
    // Dodano opis przepisu (może być lorem ipsum)
    public string Description { get; set; } = "Lorem ipsum dolor sit amet, consectetur adipiscing elit.";
}