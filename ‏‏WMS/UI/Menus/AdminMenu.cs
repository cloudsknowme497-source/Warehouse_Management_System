using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMS.Logics;
using WMS.Models;



namespace WMS.UI.Menus
{
    public static class AdminMenu
    {
        public static void Show()
        {
            while (true)
            {
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[bold yellow]=== Admin Menu ===[/]")
                        .AddChoices(
                            "Manage Employees",
                            "Manage Categories",
                            "Manage Storage",
                            "Receive Orders",
                            "Reports and profits",
                            "Customer invoices",
                            "Alerts",
                            "Logout"
                        )
                );

                switch (choice)
                {
                    case "Manage Employees":
                        ManageEmpMenu.Show();
                        break;

                    case "Manage Categories":
                        CategoryMenu.Show();
                        break;

                    case "Manage Storage":
                        ManageStorageMenu.Show();
                        break;

                    case "Receive Orders":
                        var ol = new OrderLogic();
                        AdminOrderMenu.Show();
                        break;

                    case "Reports and profits":
                        ReportMenu.Show();
                        break;

                    case "Customer invoices":
                        string name = AnsiConsole.Ask<string>("Customer name:");
                        var invoices = new InvoiceLogic().GetByCustomer(name);

                        if (!invoices.Any())
                        {
                            AnsiConsole.MarkupLine("[red]There is no invoices[/]");
                            break;
                        }
                        foreach(var inv in invoices)
                        {
                            AnsiConsole.WriteLine(inv);
                        }
                        break;

                    case "Alerts":
                        var alerts = new AlertLogic().GetAll();
                        if(!alerts.Any())
                        {
                            AnsiConsole.MarkupLine("[green]no alerts[/]");
                            break;
                        }
                        AnsiConsole.MarkupLine("[bold red]Alerts[/]");
                        foreach(var alert in alerts)
                        {
                            AnsiConsole.MarkupLine(alert.ToString());
                            break;
                        }


                        break;

                    case "Logout":
                        return;
                }

                AnsiConsole.MarkupLine("[grey]press any key to countinue...[/]");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}

