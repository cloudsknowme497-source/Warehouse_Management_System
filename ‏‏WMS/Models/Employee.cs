using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Models
{
    public class Employee : User
    {
        public Employee()
        {
           
            Role = "Employee";
        }
        public Employee(string un,string p, string n)
        {
            Username = un;
            Password = p;
            Name = n;
        }

        public override string ToString()
        {
            return $"{Username}|{Password}|{Name}";
        }
    }
}
