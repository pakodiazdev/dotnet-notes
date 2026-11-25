namespace HelloApp.Repositories;

using System.Reflection.Metadata.Ecma335;
using HelloApp.Model;

class ProductRepository: RepositoryInterface
{
    private  Product[] products;

    public ProductRepository()
    {
        products  = [
            new Product("Monitor", 10, 3_000),
            new Product("Mouse", 15, 180),
            new Product("Keyboard", 20,     300)
        ];
    }

    public Product[] GetAll()
    {
        return products;
    }

    public Product? FindByName(string name)
    {
        int index = System.Array.FindIndex(
            products,
            product => product.Name.Equals(name, StringComparison.OrdinalIgnoreCase)
        );

        return index > -1 ? products[index] : null;
    }
}