namespace HelloApp.Inventory.Screen;

using HelloApp.Model;
using HelloApp.Repositories;

class InventoryListScreen
{
    public static void Display (ProductRepository productRepository)
    {
        Console.Clear();
        Head.Display();
        Console.WriteLine("|----------  PRODUCTOS  ------------|");
        Console.WriteLine("+-----------------------------------+\n");
        foreach(Product product in productRepository.GetAll())
        {
            Console.WriteLine($" - {product.Name}");
        }
        Console.WriteLine();
    }
}