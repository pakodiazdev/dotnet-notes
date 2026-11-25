using HelloApp.Model;
using HelloApp.Repositories;

namespace HelloApp.Inventory.Screen;

static class SelectProductScreen
{
    public static Product? Display(ProductRepository productRepository)
    {
        Console.Write("Enter the product name to buy: ");
        string? productName = Console.ReadLine();
        return productRepository.FindByName(productName ?? "");   
    }
}