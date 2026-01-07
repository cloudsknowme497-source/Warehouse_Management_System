using Spectre.Console;
using System;
using WMS.Logics;

namespace WMS.UI.Menus
{
    public static class AdminReturnMenu
    {
        public static void Show()
        {
            ReturnLogic rl = new ReturnLogic();

            var returns = rl.GetAll();
            if (!returns.Any())
            {
                AnsiConsole.MarkupLine("[yellow]No return requests[/]");
                return;
            }

            foreach (var r in returns)
            {
                AnsiConsole.MarkupLine(r.ToString());

                if (AnsiConsole.Confirm("Approve this return?"))
                {
                    rl.ApproveReturn(r.OrderId);
                    AnsiConsole.MarkupLine("[green]Return approved[/]");
                }
            }
        }
    }
}