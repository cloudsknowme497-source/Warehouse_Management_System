using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Models
{
    public struct Invoice
    {
        public static string Generate(Order order)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== Invoice ===");
            sb.AppendLine($"Order Id: {order.Id}");
            sb.AppendLine($"Customer: {order.CustomerName}");
            sb.AppendLine($"Date: {order.CreatedAt}");
            sb.AppendLine("-----------------");
           
            foreach(var item in order.Items)
            {
                sb.AppendLine(item.ToString());
            }

            sb.AppendLine("-----------------");
            sb.AppendLine($"Total: {order.TotalAmount}");

            return sb.ToString();
        }
    }
}
