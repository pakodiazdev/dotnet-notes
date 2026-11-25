using HelloApp.Model;

namespace HelloApp.Inventory.Screen;

static class BuyProductScreen
{
    
    private static Product? Product { get; set; }
    private static void Header()
    {   
        Console.Clear();
        Console.WriteLine($"\n[-------------- {Product?.Name} ----------------]\n");
    }
    public static void Display(Product product)
    {
        BuyProductScreen.Product = product;
        string? exit = "";
        do
        {
            int stock = product.Stock ;
            Header();
            Console.WriteLine($"Stock {stock}");
            Console.WriteLine($"Price: {product.Price}");
            if(stock > 0)
            {
                int quantity = RequestQuantity(product);
                if( quantity == 0) break;

                product.Stock -= quantity;
                decimal amount = quantity * product.Price;
                Header();
                Console.WriteLine($"Total: ${amount:F2}");
                Console.WriteLine();
                Console.WriteLine("Purchase successful.");
                Console.WriteLine($"Remaining stock of {product.Name}: {product.Stock}");
                Console.WriteLine("\nEnter to buy same product o 0 to cancel");
                exit = Console.ReadLine();
            } 
            else
            {
                Console.WriteLine("\nDon't exist stock avariable");
                Console.ReadLine();
                exit = "0";
            }
            
        } while(exit!=null && !exit.Equals("0"));
    }   

    private static int RequestQuantity(Product product)
    {
        int quantity = 0;
        bool exit = false;
        do
        {   
            Console.WriteLine();
            try
            {
                Console.Write("Enter the quantity to buy (0 for cancel): ");
                quantity = int.Parse(Console.ReadLine() ?? "0");
                if(quantity > 0 && product.Stock >= quantity) return quantity;
                if(quantity<0)
                {
                    Console.WriteLine("Only positive number are allowed");
                    continue;
                }
                if(quantity == 0) exit = true;
                
                Console.WriteLine($"Not enough stock. Available: {product.Stock}.");
            } catch (FormatException)
            {
                Console.WriteLine("Enter only number, try again.");
            }
        } while(!exit);
        return 0;
    }
}