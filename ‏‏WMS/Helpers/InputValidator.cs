using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace WMS.Helpers
{
    public static class InputValidator
    {
        public static bool IsValidName(string name)
            => Regex.IsMatch(name, @"^[a-zA-Zأ-ي\s]{3,}$");

        public static bool IsValidPrice(string price)
            => Regex.IsMatch(price, @"^\d+(\.\d{1,2})?$");

        public static bool IsValidQuantity(string qty)
            => Regex.IsMatch(qty, @"^\d+$");

        public static bool IsValidUsername(string username)
            => Regex.IsMatch(username, @"^[a-zA-Z0-9_]{4,}$");
    }
}
