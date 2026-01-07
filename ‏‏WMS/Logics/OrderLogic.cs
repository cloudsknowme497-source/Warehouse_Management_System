using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMS.Models;

namespace WMS.Logics
{
    public class OrderLogic
    {
            private const string OrdersFile =@"Data/orders.txt";
            private static int _orderCounter = 1;

            public Order CreateOrder(string customerName, List<OrderItem> items)
            {
                if (items == null || items.Count == 0)
                    throw new Exception("you can not order nothing");

                int orderId = _orderCounter++;

                Order order = new Order(
                    orderId,
                    customerName,
                    items
                );

                SaveOrder(order);
                return order;
            }

            public void SaveOrder(Order order)
            {
                var sb = new StringBuilder();

                sb.Append(order.Id).Append('|')
                  .Append(order.CustomerName).Append('|')
                  .Append(order.CreatedAt).Append('|')
                  .Append(order.Status).Append('|');

                foreach (var item in order.Items)
                {
                    sb.Append($"{item.ProductId},{item.ProductName},{item.Price},{item.Quantity};");
                }

                File.AppendAllText(OrdersFile, sb.ToString() + Environment.NewLine);
            }

            public List<Order> GetAll()
            {
                var orders = new List<Order>();

                if (!File.Exists(OrdersFile))
                    return orders;

                var lines = File.ReadAllLines(OrdersFile);

                foreach (var line in lines)
                {
                    var parts = line.Split('|');

                    int id = int.Parse(parts[0]);
                    string customerName = parts[1];
                    DateTime createdAt = DateTime.Parse(parts[2]);
                    OrderStatus status = Enum.Parse<OrderStatus>(parts[3]);

                    var items = new List<OrderItem>();
                    var itemsData = parts[4].Split(';', StringSplitOptions.RemoveEmptyEntries);

                    foreach (var itemPart in itemsData)
                    {
                        var i = itemPart.Split(',');
                        items.Add(new OrderItem(
                            int.Parse(i[0]),
                            i[1],
                            double.Parse(i[2]),
                            int.Parse(i[3])
                        ));
                    }

                    var order = new Order(id, customerName, items)
                    {
                        CreatedAt = createdAt,
                        Status = status
                    };

                    orders.Add(order);
                }

                return orders;
            }

        public void UpdateStatus(int orderId, OrderStatus newStatus)
        {
            // 1️⃣ جلب كل الطلبات
            var orders = GetAll();

            // 2️⃣ البحث عن الطلب بالـ ID
            var order = orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null)
                throw new Exception("❌ الطلب غير موجود");

            // 3️⃣ تغيير الحالة
            order.Status = newStatus;

            RewriteFile(orders);
        }

        private void RewriteFile(List<Order> orders)
        {
            var lines = new List<string>();

            foreach (var o in orders)
            {
                var sb = new StringBuilder();
                sb.Append(o.Id).Append('|')
                  .Append(o.CustomerName).Append('|')
                  .Append(o.CreatedAt).Append('|')
                  .Append(o.Status).Append('|');

                foreach (var item in o.Items)
                {
                    sb.Append($"{item.ProductId},{item.ProductName},{item.Price},{item.Quantity};");
                }

                lines.Add(sb.ToString());
            }

            File.WriteAllLines(OrdersFile, lines);
        }
    }
    }
