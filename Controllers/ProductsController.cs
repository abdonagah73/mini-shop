using Microsoft.AspNetCore.Mvc;
using MiniShop.Models;

namespace MiniShop.Controllers;

// Handles all requests starting with /Products.
// This is the "Controller" in MVC.
public class ProductsController : Controller
{
    // Our in-memory list of products.
    // It is "static readonly" so filtering NEVER deletes or modifies the original list.
    private static readonly List<Product> _products =
    [
        new Product
        {
            Id = 1,
            Name = "Wireless Mouse",
            Price = 29.99m,
            Category = "Electronics",
            Description = "Ergonomic wireless mouse with silent clicks, adjustable DPI, and a long-lasting battery for daily study or work."
        },
        new Product
        {
            Id = 2,
            Name = "Mechanical Keyboard",
            Price = 79.99m,
            Category = "Electronics",
            Description = "Compact mechanical keyboard with tactile switches, soft backlighting, and a detachable USB-C cable."
        },
        new Product
        {
            Id = 3,
            Name = "USB-C Hub",
            Price = 34.99m,
            Category = "Electronics",
            Description = "6-in-1 USB-C hub with 4K HDMI output, three USB 3.0 ports, and built-in SD and microSD card readers."
        },
        new Product
        {
            Id = 4,
            Name = "C# for Beginners",
            Price = 24.50m,
            Category = "Books",
            Description = "A clear, step-by-step introduction to C# syntax, object-oriented programming, and LINQ with hands-on exercises."
        },
        new Product
        {
            Id = 5,
            Name = "ASP.NET Core MVC Guide",
            Price = 32.00m,
            Category = "Books",
            Description = "Practical guide covering controllers, Razor views, routing, GET forms, and building real web applications."
        },
        new Product
        {
            Id = 6,
            Name = "Laptop Backpack",
            Price = 49.99m,
            Category = "Accessories",
            Description = "Water-resistant 15.6-inch laptop backpack with padded shoulder straps and organized pockets for chargers and notebooks."
        },
        new Product
        {
            Id = 7,
            Name = "Minimalist Phone Stand",
            Price = 14.99m,
            Category = "Accessories",
            Description = "Sturdy aluminum desk stand with adjustable viewing angles for video calls, reading docs, and watching tutorials."
        },
        new Product
        {
            Id = 8,
            Name = "Ceramic Coffee Mug",
            Price = 12.50m,
            Category = "Home",
            Description = "350ml matte ceramic mug designed to keep coffee or tea warm during focused coding sessions."
        }
    ];

    // GET: /Products
    // Also handles:
    //   /Products?search=mouse
    //   /Products?category=Books
    //   /Products?search=guide&category=Books
    public IActionResult Index(string? search, string? category)
    {
        // Start with the full list without changing _products.
        IEnumerable<Product> filteredProducts = _products;

        var trimmedSearch = search?.Trim();
        var trimmedCategory = category?.Trim();

        // Filter by category when a category name is clicked or passed in the URL.
        if (!string.IsNullOrEmpty(trimmedCategory))
        {
            filteredProducts = filteredProducts.Where(product =>
                product.Category.Equals(trimmedCategory, StringComparison.OrdinalIgnoreCase));
        }

        // Filter by search text (case-insensitive) against Name and Description.
        if (!string.IsNullOrEmpty(trimmedSearch))
        {
            filteredProducts = filteredProducts.Where(product =>
                product.Name.Contains(trimmedSearch, StringComparison.OrdinalIgnoreCase) ||
                product.Description.Contains(trimmedSearch, StringComparison.OrdinalIgnoreCase));
        }

        // Send all unique categories to the view for the filter buttons.
        var categories = _products
            .Select(product => product.Category)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(name => name)
            .ToList();

        ViewBag.Categories = categories;
        ViewBag.Search = trimmedSearch;
        ViewBag.SelectedCategory = categories.FirstOrDefault(name =>
            name.Equals(trimmedCategory, StringComparison.OrdinalIgnoreCase)) ?? trimmedCategory;
        ViewBag.TotalCount = _products.Count;

        // .ToList() creates a brand-new filtered list; _products stays untouched.
        return View(filteredProducts.ToList());
    }

    // GET: /Products/Details/1
    public IActionResult Details(int id)
    {
        // Find the product by its Id.
        var product = _products.FirstOrDefault(p => p.Id == id);

        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }
}
