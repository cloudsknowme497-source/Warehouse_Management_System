using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WMS.Models;

namespace WMS.Logics
{
    public class CategoryLogic
    {
        private const string FilePath = "Data/categories.txt";

        public List<Category> GetAllCate()
        {
            var categories = new List<Category>();

            if (!File.Exists(FilePath))
                return categories;

            foreach (var line in File.ReadAllLines(FilePath))
            {
                var p = line.Split('|');
                categories.Add(new Category(
                    int.Parse(p[0]),
                    p[1]
                ));
            }
            return categories;
        }

        public void Add(Category category)
        {
            if (GetAllCate().Any(c => c.Id == category.Id))
                throw new Exception("Category ID already exists");

            File.AppendAllText(
                FilePath,
                $"{category.Id}|{category.Name}{Environment.NewLine}"
            );
        }

        public bool Exists(int categoryId)
        {
            return GetAllCate().Any(c => c.Id == categoryId);
        }

        public bool HasProducts(int categoryId)
        {
            return new ProductLogic().GetAll()
                .Any(p => p.CategoryId == categoryId);
        }

        public void Delete(int categoryId, bool deleteProducts)
        {
            if (HasProducts(categoryId) && !deleteProducts)
                throw new Exception("Category has products");

            var categories = GetAllCate()
                .Where(c => c.Id != categoryId)
                .ToList();

            File.WriteAllLines(
                FilePath,
                categories.Select(c => $"{c.Id}|{c.Name}")
            );

            if (deleteProducts)
                new ProductLogic().DeleteByCategory(categoryId);
        }
    }
}