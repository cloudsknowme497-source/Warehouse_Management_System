using System;
using Spectre.Console;
using WMS.Logics;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.UI.Menus
{
    public static class ReportMenu
    {
        public static void Show()
        {
            ReportLogic rl = new();

            int month = AnsiConsole.Ask<int>("Month:");
            int year = AnsiConsole.Ask<int>("Year:");

            string report = rl.MonthlyReport(month, year);
            AnsiConsole.WriteLine(report);

            Console.ReadKey();
        }
    }
}
