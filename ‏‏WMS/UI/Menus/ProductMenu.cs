using Spectre.Console;
using System;
using System.Linq;
using WMS.Logics;
using WMS.Models;

namespace WMS.UI.Menus
{
    public static class ProductMenu
    {
        public static void Show()
        {
            ProductLogic productLogic = new ProductLogic();
            CategoryLogic categoryLogic = new CategoryLogic();

            while (true)
            {
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[bold yellow]📦 Product Management[/]")
                        .AddChoices(
                            "Display products",
                            "Add product",
                            "Delete product",
                            "Back"
                        )
                );

                switch (choice)
                {
                    case "Display products":
                        DisplayProducts(productLogic, categoryLogic);
                        break;

                    case "Add product":
                        AddProduct(productLogic, categoryLogic);
                        break;

                    case "Delete product":
                        DeleteProduct(productLogic);
                        break;

                    case "Back":
                        return;
                }

                AnsiConsole.MarkupLine("[grey]Press any key to continue...[/]");
                Console.ReadKey();
                Console.Clear();
            }
        }

        // ==========================

        private static void DisplayProducts(ProductLogic productLogic, CategoryLogic categoryLogic)
        {
            var products = productLogic.GetAll();
            if (!products.Any())
            {
                AnsiConsole.MarkupLine("[red]No products found[/]");
                return;
            }

            AnsiConsole.MarkupLine("[cyan]Products List:[/]");
            foreach (var p in products)
            {
                var catName = categoryLogic.GetAllCate()
                    .FirstOrDefault(c => c.Id == p.CategoryId)?.Name ?? "Unknown";

                AnsiConsole.MarkupLine($"[green]{p.Id}[/] - {p.Name} | Price: {p.Price} | Qty: {p.Quantity} | Category: {catName}");
            }
        }

        private static void AddProduct(ProductLogic productLogic, CategoryLogic categoryLogic)
        {
            AnsiConsole.MarkupLine("[cyan]➕ Add Product[/]");

            int id = AnsiConsole.Ask<int>("Product ID:");
            string name = AnsiConsole.Ask<string>("Product Name:");
            double price = AnsiConsole.Ask<double>("Price:");
            int qty = AnsiConsole.Ask<int>("Quantity:");

            // عرض التصنيفات لاختيار واحدة
            var categories = categoryLogic.GetAllCate();
            if (!categories.Any())
            {
                AnsiConsole.MarkupLine("[red]No categories available. Add a category first![/]");
                return;
            }

            AnsiConsole.MarkupLine("Available categories:");
            foreach (var c in categories)
                AnsiConsole.MarkupLine($"[green]{c.Id}[/] - {c.Name}");

            int catId = AnsiConsole.Ask<int>("Choose Category ID:");

            if (!categoryLogic.Exists(catId))
            {
                AnsiConsole.MarkupLine("[red]Invalid category ID[/]");
                return;
            }

            try
            {
                productLogic.Add(new Product(id, name, price, qty, catId));
                AnsiConsole.MarkupLine("[green]Product added successfully[/]");
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
            }
        }

        private static void DeleteProduct(ProductLogic productLogic)
        {
            AnsiConsole.MarkupLine("[cyan]🗑 Delete Product[/]");

            int id = AnsiConsole.Ask<int>("Product ID:"); try
            {
                productLogic.Delete(id);
                AnsiConsole.MarkupLine("[green]Product deleted successfully[/]");
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
            }
        }
    }
}