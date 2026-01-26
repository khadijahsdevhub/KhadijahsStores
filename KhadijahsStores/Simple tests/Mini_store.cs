using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KhadijahsStores.Simple_tests
{
    internal class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }

        public string Description { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
     
        public Product (int productId, string name, string description, string category, decimal price)
        {
            ProductId = productId;
            Name = name;
            Description = description;
            Category = category;
            Price = price;
        }

      public string GetInfo ()
        {
            return ( $"Product name: {Name}\nProduct description: {Description}\nProduct Category: {Category}\nPrice: {Price:F2} ");
        }
    }

    internal class CartItem
    {
        // Properties
        public Product Product { get; set; }
        public int Quantity { get; set; }

        public CartItem (Product product, int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than 0.", nameof(quantity));
            }
            Product = product ?? throw new ArgumentNullException(nameof(product));
            Quantity = quantity;
        }

        public decimal GetTotalPrice()
        {
            decimal total = Product.Price * Quantity;
            return total;
        }

    }

    internal class ShoppingCart
    {
        private readonly List<CartItem> _items = new List<CartItem>();

        public void AddItem(Product product, int quantity)
        {
            if (product == null) return;

            var existingItem = _items.FirstOrDefault(item => item.Product.Name == product.Name);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                _items.Add(new CartItem(product, quantity));
            }
                Console.WriteLine($"Added {quantity}x {product.Name} to the cart.");

        }
        public void RemoveItem(string productName)
        {
            var itemToRemove = _items.FirstOrDefault(item => item.Product.Name.Equals(productName));
            if (itemToRemove != null)
            {
                _items.Remove(itemToRemove);
                Console.WriteLine($"Removed '{productName}' from the cart.");
            }
            else
            {
                Console.WriteLine($"Could not find '{productName}' in the cart to remove");
            }
        }

        public decimal GetTotalCost()
        {
            decimal totalCost = _items.Sum(item => item.GetTotalPrice());
            return totalCost;
        }

        public void PrintReceipt()
        {
            Console.WriteLine("\n--- Receipt ---");
            Console.WriteLine("{0,-20} {1,5} {2,10} {3,10}", "Product", "Qty", "Unit Price", "Total");
            Console.WriteLine(new string('-', 70));

            foreach (var item in _items)
            {
                Console.WriteLine("{0,-20} {1,5} {2,10:N2} {3,10:N2}",
                                  item.Product.Name,
                                  item.Quantity,
                                  item.Product.Price,
                                  item.GetTotalPrice());
            }

            Console.WriteLine(new string('-', 70));
            Console.WriteLine("{0,-37} {1,10:N2}", "Grand Total (₦):", GetTotalCost());
            Console.WriteLine("---------------\n");
        }
    }

    public interface IDiscount
    {
        decimal ApplyDiscount(decimal price);
    }

}
