using System.Text;
using WMS.Helpers.Exceptions;
using WMS.Logics;
using WMS.Models;

public class InventoryLogic
{
    private const string ProductsFile = "Data/products.txt";
    private const string AlertsFile = "Data/stock_alerts.txt";
    private const int MinStockLevel = 5;
    private readonly AlertLogic al = new AlertLogic();

    public List<Product> LoadProducts()
    {
        var products = new List<Product>();

        if (!File.Exists(ProductsFile))
            return products;

        foreach (var line in File.ReadAllLines(ProductsFile))
        {
            var p = line.Split('|');
            products.Add(new Product
            (
                int.Parse(p[0]),
                p[1],
                double.Parse(p[2]),
                int.Parse(p[3]),
                int.Parse(p[4])
            ));
        }

        return products;
    }

   
    public void CheckStock(int productId, int requestedQty)
    {
        var product = LoadProducts().FirstOrDefault(p => p.Id == productId);

        if (product == null)
            throw new Exception("The product does not exists");

        if (product.Quantity < requestedQty)
            throw new OutOfStockException("The required quantity does not exists in the storage");
    }

    public void ReduceStock(int productId, int qty)
    {
        var products = LoadProducts();
        var product = products.First(p => p.Id == productId);

        product.Quantity -= qty;

        if (product.Quantity <= MinStockLevel)
            al.Add($"Product: {product.Name} | Shortage of stock | Remaining quantity: {product.Quantity}");

        SaveAll(products);
    }

    public void Restock(int productId, int qty)
    {
        var products = LoadProducts();
        var product = products.First(p => p.Id == productId);

        product.Quantity += qty;
        SaveAll(products);
    }

 
    private void SaveAll(List<Product> products)
    {
        var lines = products.Select(p =>
            $"{p.Id}|{p.Name}|{p.Price}|{p.Quantity}|{p.CategoryId}");

        File.WriteAllLines(ProductsFile, lines);
    }

    private void SendLowStockAlert(Product product)
    {
        string alert =
            $"{DateTime.Now} | Product {product.Name} (the quantity {product.Quantity} almost sold out)";

        File.AppendAllText(AlertsFile, alert + Environment.NewLine);
    }
    public void IncreaseStock(int productId, int qty)
    {
        var products = LoadProducts();
        var product = products.First(p => p.Id == productId);

        product.Quantity += qty;
        SaveAll(products);
    }
}