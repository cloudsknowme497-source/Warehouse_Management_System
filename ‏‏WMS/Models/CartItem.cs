using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Models
{
 
        public class CartItem
        {
            public int ProductId { get; }
            public string ProductName { get; }
            public double Price { get; }
            public int Quantity { get; private set; }

            public CartItem(int productId, string name, double price, int qty)
            {
                ProductId = productId;
                ProductName = name;
                Price = price;
                Quantity = qty;
            }

            public void Increase(int qty)
            {
                Quantity += qty;
            }

            public double GetTotal()
            {
                return Price * Quantity;
            }

            public override string ToString()
            {
                return $"{ProductName} x{Quantity} = {GetTotal()}";
            }
        }
    
}
