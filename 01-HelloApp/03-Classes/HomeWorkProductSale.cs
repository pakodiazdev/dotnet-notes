using Invetory;
partial class Program
{
    static void HomeWorkProductSale()
    {
        Inventory inventory = new();
        Product laptop = new Product("Laptop", 1_200.99, 5);
        Product mouse = new Product("Mouse", 100, 10);
        inventory
            .AddProduct(laptop)
            .AddProduct(mouse);

        inventory.ShowInventory();
        laptop.Sell(1);
        mouse.Sell(2);
        inventory.ShowInventory();

    }
}

namespace Invetory
{
    class Inventory
    {
        private List<Product> products = new List<Product>();

        public Inventory AddProduct(Product product)
        {
            products.Add(product);
            return this;
        }

        public void ShowInventory()
        {
            WriteLine("Inventario de productos");
            foreach (var product in products)
            {
                product.ShowInfo();
            }
        }
    }

    class Product(string name, double price, int stock)
    {
        public string? Name { get; set; } = name;
        public double Price { get; set; } = price;
        public int Stock { get; set; } = stock;

        public void ShowInfo()
        {
            WriteLine($"Producto: {Name}, Precio: {Price}, Stock: {Stock}");
        }

        public bool Sell(int quantity)
        {
            if (quantity <= Stock)
            {
                Stock -= quantity;
                WriteLine($"Venta realizada: {quantity} unidades de {Name}");
                return true;
            }
            WriteLine($"Stock insuficiente para {Name}");
            return false;
        }
    }
}
