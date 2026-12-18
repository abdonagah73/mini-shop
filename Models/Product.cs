namespace MiniShop.Models;

// Represents a single product in our mini shop.
// This is the "Model" in MVC (Model-View-Controller).
public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Category { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
