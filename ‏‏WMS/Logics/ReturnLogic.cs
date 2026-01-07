using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMS.Models;

    namespace WMS.Logics
    {
        public class ReturnLogic
        {
            private const string FilePath = "Data/returns.txt";

            // ======================
            public void RequestReturn(int orderId, string customerName)
            {
                var line = $"{orderId}|{customerName}|{DateTime.Now}|Pending";
                File.AppendAllText(FilePath, line + Environment.NewLine);
            }

            // ======================
            public List<ReturnRequest> GetAll()
            {
                var list = new List<ReturnRequest>();
                if (!File.Exists(FilePath)) return list;

                foreach (var line in File.ReadAllLines(FilePath))
                {
                    var p = line.Split('|');
                    var r = new ReturnRequest(
                        int.Parse(p[0]),
                        p[1]
                    );
                    list.Add(r);
                }
                return list;
            }

            // ======================
            public void ApproveReturn(int orderId)
            {
                OrderLogic ol = new OrderLogic();
                InventoryLogic il = new InventoryLogic();

                var orders = ol.GetAll();
                var order = orders.First(o => o.Id == orderId);

                foreach (var item in order.Items)
                    il.IncreaseStock(item.ProductId, item.Quantity);

                ol.UpdateStatus(orderId, OrderStatus.Returned);
            }
        }
    }

