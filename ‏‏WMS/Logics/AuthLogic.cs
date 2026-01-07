using Spectre.Console;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WMS.Models;

public class AuthLogic
{
    private readonly string filePath = @"Data/users.txt";

    public AuthLogic()
    {
       
    }

    public User Login(string username, string password)
    {
        var lines = File.ReadAllLines(filePath);

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

           
            // username|password|name|role
            var parts = line.Split('|');
            if (parts.Length > 4)
            {
                AnsiConsole.MarkupLine("[red]Invalid user record found[/]");
                continue;
            }

                if (parts.Length < 4)
                continue;

            string fileUsername = parts[0];
            string filePassword = parts[1];
            string role = parts[3];
            string name = parts[2];

            if (fileUsername == username && filePassword == password)
            {
                User user;

                if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                    user = new Admin();
                else
                    user = new Employee();

                user.Username = fileUsername;
                user.Password = filePassword;
                user.Role = role;
                user.Name = name;

                return user;
            }
        }

      
        return null;
    }

    public void Register(string username, string password, string role, string name)
    {
        string line = $"{username}|{password}|{name}|{role}";
        File.AppendAllLines(filePath, new[] { line });
    }
}