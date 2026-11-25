namespace HelloApp.Model;

public class Product
{
    public string Name { get; set;} = string.Empty;
    public int Stock { get; set;}
    public decimal Price { get; set; }

    public Product(string name, int stock, decimal price)
    {
        this.Name = name;
        this.Stock = stock;
        this.Price = price;
        
    }
}