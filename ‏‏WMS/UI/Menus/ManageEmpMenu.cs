using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMS.Logics;

namespace WMS.UI.Menus
{
    public class ManageEmpMenu
    {
        public static void Show()
        {
            EmployeeLogic service = new EmployeeLogic();

            while (true)
            {
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[blue]Manage Employees[/]")
                        .AddChoices(
                            "Display Employees",
                            "Add An Employee",
                           "Remove An Employee",
                            "Back"
                        )
                );

                if (choice == "Back")
                    return;

                if (choice == "Display categories")
                {
                    var emps = service.GetAllEmployees();
                    AnsiConsole.WriteLine();

                    foreach (var e in emps)
                        AnsiConsole.MarkupLine($"[green]{e}[/]");
                }

                if (choice == "Add An Employee")
                {
                    string username = AnsiConsole.Ask<string>("Employee username:");
                    string password = AnsiConsole.Ask<string>("Employee password:");
                    string name = AnsiConsole.Ask<string>("Employee name:");
                    service.AddEmp(username, password, name);
                    AnsiConsole.MarkupLine("[green]The Category has been added successfully[/]");
                }

                if (choice == "Remove An Employee")
                {
                    string username = AnsiConsole.Ask<string>("Employee username:");
                    service.DeleteEmp(username);
                    AnsiConsole.MarkupLine("[green]The Employee have been removed successfully[/]");
                }

                AnsiConsole.MarkupLine("[grey]press any key to continue . . .[/]");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}
