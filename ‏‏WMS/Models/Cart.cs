using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMS.Helpers.Exceptions;

namespace WMS.Models
{
        public class Cart
        {
            private readonly List<CartItem> _items = new();

            public List<CartItem> Items => _items;

            public void Add(Product product, int qty)
            {
                var existing = _items.FirstOrDefault(i => i.ProductId == product.Id);

                if (existing != null)
                {
                    existing.Increase(qty);
                }
                else
                {
                    _items.Add(new CartItem(
                        product.Id,
                        product.Name,
                        product.Price,
                        qty
                    ));
                }
            }

            public void Remove(int productId)
            {
                var item = _items.FirstOrDefault(i => i.ProductId == productId);
                if (item != null)
                    _items.Remove(item);
            }

            public double GetTotal()
            {
                return _items.Sum(i => i.GetTotal());
            }

            public bool IsEmpty()
            {
                return !_items.Any();
            }

            public void Clear()
            {
                _items.Clear();
            }
        }
    }