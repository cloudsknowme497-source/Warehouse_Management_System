using System;

namespace WMS.Models
{
    public class OrderItem
    {
        public int ProductId { get; }
        public string ProductName { get; }
        public double Price { get; }
        public int Quantity { get; }

        public double Total => Price * Quantity;

        public OrderItem(int productId, string productName, double price, int quantity)
        {
            ProductId = productId;
            ProductName = productName;
            Price = price;
            Quantity = quantity;
        }

        public override string ToString()
        {
            return $"{ProductName} | {Quantity} x {Price} = {Total}";
        }
    }
}
