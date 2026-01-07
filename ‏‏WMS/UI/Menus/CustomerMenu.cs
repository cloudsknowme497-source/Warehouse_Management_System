using System;
using Spectre.Console;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMS.Logics;
using WMS.Models;
using WMS.Helpers.Exceptions;
using WMS.Helpers.Interfaces;

namespace WMS.UI.Menus
{
    public static class CustomerMenu
    {

        public static void Show()
        {
            Cart cart = new Cart();
            ProductLogic pl = new ProductLogic();
            InventoryLogic il = new InventoryLogic();
            OrderLogic ol = new OrderLogic();

            string customerName = AnsiConsole.Ask<string>("Your name:");

            while (true)
            {
               
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[bold yellow]Customer Menu[/]")
                        .AddChoices(
                            "Display products",
                            "Add a product to cart",
                            "Remove a product from cart",
                            "Display Cart",
                            "Confirm order and payment",
                            "Return Request",
                            "Exit"
                        )
                );

                switch (choice)
                {
                    case "Display products":
                        foreach(var p in pl.GetAll())
                        {
                            AnsiConsole.MarkupLine("[cyan]Available products[/]");
                            AnsiConsole.MarkupLine($"[green]{p}[/]");
                        }
                        break;

                    case "Add a product to cart":
                            int pid = AnsiConsole.Ask<int>("Product Id:");
                            int qty = AnsiConsole.Ask<int>("Quantity:");

                            il.CheckStock(pid, qty);

                            var product = pl.GetAll().First(p => p.Id == pid);
                            cart.Add(product, qty);

                            AnsiConsole.MarkupLine("[green]✔ Added to cart[/]");
                            break;

                    case "Remove a product from cart":
                            pid = AnsiConsole.Ask<int>("Product Id to remove:");
                            cart.Remove(pid);
                            AnsiConsole.MarkupLine("[yellow]✔ Removed from cart[/]");
                            break;


                    case "Display cart":
                        AnsiConsole.MarkupLine("[cyan]Cart[/]");
                        foreach (var item in cart.Items)
                        {
                            AnsiConsole.MarkupLine(item.ToString());
                            AnsiConsole.MarkupLine($"Total:{cart.GetTotal()}");
                        }
                        break;

                    case "Confirm order and payment":
                        {
                            if (!cart.Items.Any())
                            {
                                AnsiConsole.MarkupLine("[red]The cart is empty[/]");
                                break;
                            }

                            // Check stock
                            foreach (var item in cart.Items)
                                il.CheckStock(item.ProductId, item.Quantity);

                            // Payment
                            IPayment payment = new PaymentLogic();
                            payment.Pay(cart.GetTotal());

                            // Reduce stock
                            foreach (var item in cart.Items)
                                il.ReduceStock(item.ProductId, item.Quantity);

                            // Create & save order
                            int orderId = new Random().Next(1000, 9999);
                            var orderItems = cart.Items
      .Select(i => new OrderItem(
          i.ProductId,
          i.ProductName,
          i.Price,
          i.Quantity
      ))
      .ToList();

                            Order order = new Order(orderId, customerName, orderItems);
                            ol.SaveOrder(order);

                            // Invoice
                            var invoiceLogic = new InvoiceLogic();
                            string invoice = Invoice.Generate(order);
                            AnsiConsole.WriteLine(invoice);
                            invoiceLogic.Save(order);

                            cart.Clear();

                            AnsiConsole.MarkupLine("[green]✔ Your order has been confirmed successfully[/]");
                            break;
                        }

                    case "Return Request":
                        int oid = AnsiConsole.Ask<int>("Order ID:");
                        new ReturnLogic().RequestReturn(oid, customerName);
                        AnsiConsole.MarkupLine("[green]Return request sent[/]");
                        break;

                    case "Exit":
                        return;
                }

                AnsiConsole.MarkupLine("[grey]press any key to continue...[/]");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}
