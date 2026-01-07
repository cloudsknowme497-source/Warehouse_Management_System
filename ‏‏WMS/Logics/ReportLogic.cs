using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMS.Models;
using WMS.Logics;

namespace WMS.Logics
{
    public class ReportLogic
    {
     public  OrderLogic _ol = new();

        public string MonthlyReport(int month, int year)
        {
            var orders = _ol.GetAll()
                .Where(o =>
                    o.CreatedAt.Month == month &&
                    o.CreatedAt.Year == year &&
                    o.Status == OrderStatus.Approved).ToList();


            double totalProfit = orders.Sum(o => o.TotalAmount);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Month report - {month}/{year}");
            sb.AppendLine("--------------------");

            foreach (var o in orders)
                sb.AppendLine($"{o.Id} | {o.CustomerName} | {o.TotalAmount}");

            sb.AppendLine("--------------------");
            sb.AppendLine($"Total profits: {totalProfit}");

            return sb.ToString();
        }
    }
}
