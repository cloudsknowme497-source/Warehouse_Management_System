using Spectre.Console;
using System;
using System.Linq;
using WMS.Logics;
using WMS.Models;

namespace WMS.UI.Menus
{
    public static class CategoryMenu
    {
        public static void Show()
        {
            CategoryLogic logic = new CategoryLogic();

            while (true)
            {
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[bold yellow]📂 Category Management[/]")
                        .AddChoices(
                            "Display categories",
                            "Add category",
                            "Delete category",
                            "Back"
                        )
                );

                switch (choice)
                {
                    case "Display categories":
                        DisplayCategories(logic);
                        break;

                    case "Add category":
                        AddCategory(logic);
                        break;

                    case "Delete category":
                        DeleteCategory(logic);
                        break;

                    case "Back":
                        return;
                }

                AnsiConsole.MarkupLine("[grey]Press any key to continue...[/]");
                Console.ReadKey();
                Console.Clear();
            }
        }

        // =========================

        private static void DisplayCategories(CategoryLogic logic)
        {
            var categories = logic.GetAllCate();

            if (!categories.Any())
            {
                AnsiConsole.MarkupLine("[red]No categories found[/]");
                return;
            }

            AnsiConsole.MarkupLine("[cyan]Categories List:[/]");
            foreach (var c in categories)
                AnsiConsole.MarkupLine($"[green]{c.Id}[/] - {c.Name}");
        }

        private static void AddCategory(CategoryLogic logic)
        {
            AnsiConsole.MarkupLine("[cyan]➕ Add Category[/]");

            int id = AnsiConsole.Ask<int>("Category ID:");
            string name = AnsiConsole.Ask<string>("Category Name:");

            try
            {
                logic.Add(new Category(id, name));
                AnsiConsole.MarkupLine("[green]Category added successfully[/]");
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
            }
        }

        private static void DeleteCategory(CategoryLogic logic)
        {
            AnsiConsole.MarkupLine("[cyan]🗑 Delete Category[/]");

            int id = AnsiConsole.Ask<int>("Category ID:");

            try
            {
                if (logic.HasProducts(id))
                {
                    var confirm = AnsiConsole.Confirm(
                        "[yellow]This category has products. Delete them too?[/]"
                    );

                    logic.Delete(id, confirm);
                }
                else
                {
                    logic.Delete(id, false);
                }

                AnsiConsole.MarkupLine("[green]Category deleted successfully[/]");
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
            }
        }
    }
}