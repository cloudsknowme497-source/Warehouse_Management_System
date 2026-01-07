using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.UI.Menus
{
    public static class EmployeeMenu
    {
        public static void Show()
        {
            while (true)
            {
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[bold yellow]=== Employee Menu ===[/]")
                        .AddChoices(
                            "Manage products",
                           
                            "Logout"
                        )
                );

                switch (choice)
                {
                    case "Manage products":
                        ProductMenu.Show();
                        break;

                   

                    case "Logout":
                        return;
                }

                AnsiConsole.MarkupLine("[grey]press any key to continue...[/]");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}
