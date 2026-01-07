using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMS.Models;


namespace WMS.Logics
{
    public class EmployeeLogic
    {
        private readonly string filePath = @"Data/users.txt";

        public List<Employee> GetAllEmployees()
        {
            var emps = new List<Employee>();

            if (!File.Exists(filePath))
                return emps;

            foreach (var line in File.ReadAllLines(filePath))
            {
                var p = line.Split('|');
                emps.Add(new Employee(
                   p[0].ToString(),
                   p[1].ToString(),
                   p[2].ToString()
                ));
            }
            return emps;
        }

        public void AddEmp(string username, string password, string name)
        {
            var employees = GetAllEmployees();

            File.AppendAllText(
                filePath,
                $"{username}|{password}||{name}\n"
            );
        }

        public void DeleteEmp(string username)
        {
            var employees = GetAllEmployees()
                .Where(u => u.Username != username)
                .Select(u => $"{u.Username}|{u.Password}|{u.Name}");

            File.WriteAllLines(filePath, employees);
        }
    }
}
