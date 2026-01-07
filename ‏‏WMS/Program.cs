using Spectre.Console;
using System;
using System.IO;
using WMS.Logics;
using WMS.UI.Menus;

namespace WMS
{
    internal class Program
    {
        static void Main(string[] args)
        {

            AnsiConsole.MarkupLine("[yellow]=== POS SYSTEM ===[/]");

            var role = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Choose your role")
                    .AddChoices("Admin", "Employee", "Customer")
            );

            if (role == "Customer")
            {
                CustomerMenu.Show();
                return;
            }

            string username = AnsiConsole.Ask<string>("Username:");
            string password = AnsiConsole.Prompt(
                new TextPrompt<string>("Password:")
                    .Secret()
            );

            AuthLogic auth = new AuthLogic();
            var user = auth.Login(username, password);





            if (user == null)
            {
                AnsiConsole.MarkupLine("[red]Invalid username or password[/]");
                return;
            }

            if (user.Role != role)
            {
                AnsiConsole.MarkupLine("[red]Role mismatch[/]");
            }

            AnsiConsole.MarkupLine($"[green]Welcome {user.Name} ({user.Role})[/]");
            if (user.Role == "Admin")
            {
                AdminMenu.Show();
            }
            else
            {
                EmployeeMenu.Show();
            }




        }
    }
}