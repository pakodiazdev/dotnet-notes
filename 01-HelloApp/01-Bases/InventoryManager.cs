

partial class Program
{
    private static string[] products = [
        "Monitor",
        "Mouse",
        "Keyboard"
    ];

    private static int[] stock = [10, 25, 15];

    private static double[] prices = [199.99, 29.99, 79.99];


    static private int menuInventoryManager()
    {
        Console.WriteLine("Product Inventory:");
        Console.WriteLine("-----------------");
        Console.WriteLine("1. Buy Product");
        Console.WriteLine("2. Exit");
        Console.WriteLine("-----------------");
        Console.Write("Select an option: ");
        return int.Parse(Console.ReadLine() ?? "0");
    }

    static private int showInvetoryManager()
    {
        for(int i = 0; i < products.Length; i++)
        {
            Console.WriteLine($"Product: {products[i]}, Stock: {stock[i]}, Price: ${prices[i]:F2}\n");
        }
        Console.Write("Enter the product name: ");
        string itemName = Console.ReadLine() ?? string.Empty;
        return products.IndexOf(itemName);
    }
    static void InventoryManager()
    {  
        bool exit = false;
        do
        {
            int selectdOption = menuInventoryManager();
            switch(selectdOption)
            {
                case 1:
                    int productIndex = showInvetoryManager();
                    int productStock = stock[productIndex];
                    double productPrice = prices[productIndex];
                    if(productStock == 0)
                    {
                        Console.WriteLine("This product is out of stock.");
                        break;
                    }
                    Console.WriteLine($"Product: {products[productIndex]}");
                    Console.WriteLine($"Stock: {stock[productIndex]}");
                    Console.WriteLine($"Price: {prices[productIndex]}");

                    Console.Write("Enter the quantity to buy: ");
                     int quantity = int.Parse(Console.ReadLine() ?? "0");
                    if(productStock >= quantity)
                    {
                        stock[productIndex] -= quantity;
                        Console.WriteLine($"Total: ${productPrice * quantity:F2}");
                        Console.WriteLine("Purchase successful.");
                        showInvetoryManager();
                        break;
                    } 
                    else
                    {
                        Console.WriteLine($"Not enough stock. Available: {productStock}.");
                    }
                    
                    break;
                case 2:
                    Console.WriteLine("Exiting the program. Goodbye!");
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        } while(!exit);
    }
}