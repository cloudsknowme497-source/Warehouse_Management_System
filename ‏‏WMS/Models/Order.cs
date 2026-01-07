using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace WMS.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public List<OrderItem> Items { get; set; }

        public DateTime CreatedAt { get; set; }   // ⬅️ هون CreatedAt
        public OrderStatus Status { get; set; }   // ⬅️ هون Status

        public double TotalAmount
        {
            get
            {
                return Items.Sum(i => i.Price * i.Quantity);
            }
        }

        public Order(int id, string customerName, List<OrderItem> items)
        {
            Id = id;
            CustomerName = customerName;
            Items = items;

            CreatedAt = DateTime.Now;          // ⬅️ يتحدد تلقائي
            Status = OrderStatus.Pending;      // ⬅️ حالة افتراضية
        }
    }
}
