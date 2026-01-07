using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WMS.Models;

namespace WMS.Logics
{
    public class ProductLogic
    {
        private const string FilePath = "Data/products.txt";

        public List<Product> GetAll()
        {
            var products = new List<Product>();

            if (!File.Exists(FilePath))
                return products;

            foreach (var line in File.ReadAllLines(FilePath))
            {
                var p = line.Split('|');
                products.Add(new Product(
                    int.Parse(p[0]),
                    p[1],
                    double.Parse(p[2]),
                    int.Parse(p[3]),
                    int.Parse(p[4])
                ));
            }
            return products;
        }

        public void Add(Product product)
        {
            var categoryLogic = new CategoryLogic();

            if (!categoryLogic.Exists(product.CategoryId))
                throw new Exception("Category does not exist");

            File.AppendAllText(
                FilePath,
                $"{product.Id}|{product.Name}|{product.Price}|{product.Quantity}|{product.CategoryId}{Environment.NewLine}"
            );
        }

        public void Delete(int productId)
        {
            var products = GetAll()
                .Where(p => p.Id != productId)
                .ToList();

            File.WriteAllLines(
                FilePath,
                products.Select(p =>
                    $"{p.Id}|{p.Name}|{p.Price}|{p.Quantity}|{p.CategoryId}"
                )
            );
        }

        public void DeleteByCategory(int categoryId)
        {
            var products = GetAll()
                .Where(p => p.CategoryId != categoryId)
                .ToList();

            File.WriteAllLines(
                FilePath,
                products.Select(p =>
                    $"{p.Id}|{p.Name}|{p.Price}|{p.Quantity}|{p.CategoryId}"
                )
            );
        }

        public Product GetById(int id)
        {
            return GetAll().FirstOrDefault(p => p.Id == id);
        }
    }
}