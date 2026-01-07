using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMS.Logics;

namespace WMS.UI.Menus
{
    public class ManageStorageMenu
    {
        public static void Show()
        {
           InventoryLogic service = new InventoryLogic();

            while (true)
            {
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[blue]Manage Storage[/]")
                        .AddChoices(
                            "Display Storage",
                            "Restock",
                           "Remove An Employee",
                            "Back"
                        )
                );

                if (choice == "Back")
                    return;
                switch(choice)
                {
                    case "Display Storage":
                        var storage = service.LoadProducts();
                        AnsiConsole.WriteLine();

                        foreach (var s in storage)
                            AnsiConsole.MarkupLine($"[green]{s}[/]");
                        break;

                    case "Restock":
                      var productId = AnsiConsole.Ask<int>("The product ID:");
                      var amount= AnsiConsole.Ask<int>("The amount you want to restock:");
                      service.Restock(productId, amount);
                        AnsiConsole.MarkupLine("[green]The stock has been renewed[/]");
                        break;
                }

                AnsiConsole.MarkupLine("[grey]press any key to continue . . .[/]");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}
