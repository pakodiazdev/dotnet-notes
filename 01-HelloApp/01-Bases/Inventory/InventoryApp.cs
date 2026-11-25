namespace HelloApp.Inventory;

using System.Globalization;
using HelloApp.Inventory.Screen;
using HelloApp.Model;
using HelloApp.Repositories;

class InventoryApp
{
    public static void Main (string[] args)
    {
        bool exit = false;
        ProductRepository productRepository = new();
        do
        {
            switch (Menu.Show([1, 2]))
            {
                case 1: 
                    InventoryListScreen.Display(productRepository);
                    Product? product = SelectProductScreen.Display(productRepository);
                    if(product != null)
                    {
                       BuyProductScreen.Display(product);
                    }
                    else
                    {
                        Console.WriteLine($"Producto no registrado");
                    }
                    
                    break;
                case 2: 
                    Console.WriteLine("Bye bye!!..");
                    exit = true;
                    break;
            }
            
        } while(!exit);
       
    }
}