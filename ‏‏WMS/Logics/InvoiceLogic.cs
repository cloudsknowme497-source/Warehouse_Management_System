using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMS.Models;

namespace WMS.Logics
{
        public class InvoiceLogic
        {
            private const string InvoiceFile = "Data/invoices.txt";

            public void Save(Order order)
            {
                string invoice = Invoice.Generate(order);

                File.AppendAllText(
                    InvoiceFile,
                    invoice + Environment.NewLine
                );
            }

            public List<string> GetByCustomer(string customerName)
            {
                if (!File.Exists(InvoiceFile))
                    return new List<string>();

                return File.ReadAllText(InvoiceFile)
                           .Split("=================================",
                                  StringSplitOptions.RemoveEmptyEntries)
                           .Where(i => i.Contains($"Customer    : {customerName}"))
                           .Select(i => "=================================" + i)
                           .ToList();
            }
        }
}
