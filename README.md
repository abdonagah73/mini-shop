# Mini Shop

A simple beginner-friendly **ASP.NET Core MVC (.NET 8)** web application built for **GDG on Campus Canadian International College · Backend Track · Session 6**.

## What This Project Does

- **Product List Page (`/Products`)** — Displays all products in a clean, responsive card layout with each product's name, category, and price.
- **Product Details Page (`/Products/Details/{id}`)** — Shows full information for a selected product, including its **description**, category, and price. Returns `404 Not Found` if the product ID does not exist.
- **Search (`GET /Products?search=...`)** — Uses a `GET` search form to filter products by name or description (case-insensitive). If nothing matches, it displays **No products found**.
- **Filter by Category (`GET /Products?category=...`)** — Clicking any category name (in the filter bar, on a product card, or on the details page) shows only the products in that category.
- **Non-Destructive Filtering** — Filtering uses LINQ queries on a `static readonly List<Product>`, so searching or filtering never deletes items from the product list. Returning to `/Products` always shows all products.

## Project Structure

```text
mini-shop/
├── Controllers/
│   ├── HomeController.cs       # Home landing page
│   └── ProductsController.cs   # Product list, search, category filter, and details
├── Models/
│   └── Product.cs              # Product model (Id, Name, Price, Category, Description)
├── Views/
│   ├── Home/
│   │   └── Index.cshtml        # Welcome page with quick links
│   ├── Products/
│   │   ├── Index.cshtml        # Product list, GET search box, and category filters
│   │   └── Details.cshtml      # Product details page with description
│   └── Shared/
│       └── _Layout.cshtml      # Shared navbar and layout
├── wwwroot/
│   └── css/
│       └── site.css            # Custom responsive styling
├── Program.cs                  # App startup and MVC routing
└── MiniShop.csproj             # .NET 8 project configuration
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

Verify it is installed:

```bash
dotnet --version
```

## How to Run

1. **Clone the repository:**

   ```bash
   git clone https://github.com/abdonagah73/mini-shop.git
   cd mini-shop
   ```

2. **Run the application:**

   ```bash
   dotnet run
   ```

3. **Open it in your browser:**

   Visit the URL printed in the terminal (by default `http://localhost:5153` or `https://localhost:7238`).

## Useful Routes to Try

| Route | Description |
| --- | --- |
| `/` | Home page |
| `/Products` | Show all 8 products |
| `/Products?search=mouse` | Search products matching "mouse" |
| `/Products?search=nonexistent` | Shows **No products found** |
| `/Products?category=Books` | Show only products in the Books category |
| `/Products?search=guide&category=Books` | Combine category and search filters |
| `/Products/Details/1` | Product details page with full description |

## Tech Stack

- **C# & .NET 8**
- **ASP.NET Core MVC**
- **Razor Views**
- **Bootstrap 5** (bundled locally in `wwwroot/lib`)

## Learning Notes

- **Why `method="get"` for search?** So the search term appears in the URL (`/Products?search=...`), making results bookmarkable and easy to share without modifying server state.
- **Why `static readonly List<Product>`?** Keeping the master list read-only and returning `filteredProducts.ToList()` ensures filtering never deletes products from memory.
