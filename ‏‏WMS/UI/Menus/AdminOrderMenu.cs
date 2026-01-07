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
    public class AdminOrderMenu
    {
        private static OrderLogic _ol;

        public AdminOrderMenu(OrderLogic ol)
        {
            _ol = ol;
        }

        public static void Show()
        {
            bool exit = false;

            while (!exit)
            {
                AnsiConsole.MarkupLine("[yellow]--- Orders Menu ---[/]");

                var pendingOrders = _ol.GetAll()
                    .Where(o => o.Status == OrderStatus.Pending)
                    .ToList();

                if (pendingOrders.Count == 0)
                {
                    AnsiConsole.MarkupLine("[green]There is no new orders![/]");
                }
                else
                {
                    foreach (var o in pendingOrders)
                    {
                        AnsiConsole.MarkupLine($"ID: {o.Id} | customer: {o.CustomerName} | المجموع: {o.TotalAmount}");
                    }
                    
                    int orderId = AnsiConsole.Ask<int>("entre[cyan]Id[/] to change the order status:");
                    var selectedOrder = pendingOrders.FirstOrDefault(o => o.Id == orderId);

                    if (selectedOrder == null)
                    {
                        AnsiConsole.MarkupLine("[red]❌ الطلب غير موجود[/]");
                        continue;
                    }

                    var choice = AnsiConsole.Prompt(
                        new SelectionPrompt<string>()
                            .Title("Choose the new status:")
                            .AddChoices(new[] { "Approved", "Rejected" }));

                    OrderStatus newStatus = choice == "Approved" ? OrderStatus.Approved : OrderStatus.Rejected;

                   _ol.UpdateStatus(orderId, newStatus);

                    AnsiConsole.MarkupLine($"the order status has been changed to approved [green]{newStatus}[/]");
                }

                var exitChoice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Do you want to go back to Admin menu?")
                        .AddChoices(new[] { "yes", "exit" }));

                if (exitChoice == "exit")
                    exit = true;
            }
        }
    }
}