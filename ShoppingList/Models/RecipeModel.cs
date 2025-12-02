namespace ShoppingList.Models;

public class RecipeModel
{
    public string Name { get; set; }
    public List<ProductModel> Ingredients { get; set; } = new();
}