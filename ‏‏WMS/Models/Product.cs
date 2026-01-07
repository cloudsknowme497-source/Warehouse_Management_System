using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Models
{
  public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public int CategoryId { get; set; }

        public Product(int id, string name, double price, int quantity, int categoryId)
        {
            Id = id;
            Name = name;
            Price = price;
            Quantity = quantity;
            CategoryId = categoryId;
        }

        public override string ToString()
        {
            return $"{Id} | {Name} | {Price} | Quantity:{Quantity} | Category:{CategoryId}";
        }
    }
}
