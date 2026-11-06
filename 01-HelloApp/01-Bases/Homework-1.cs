partial class Program
{
    static void SalaryCaculator()
    {
        
        
        Console.WriteLine("Calculadora de salario \n");
   
        Console.WriteLine($"Ingrese su nombre: ");
        string? name = Console.ReadLine(); // ? indica que puede almacenar valores null
   
        Console.Write($"Ingrese el número de horas trabajadas: ");
        double workedHours = double.Parse(Console.ReadLine()!); 

        Console.Write($"Ingrese el salario por hora: ");
        double rate = double.Parse(Console.ReadLine()!);
        
        double salary = workedHours * rate;
        Console.WriteLine($"El salario para ${name} es de {salary:C} \n");
    }

    static void SaleReport()
    {
        string product = "Laptop";
        int quatitySold = 3;
        double unitPrice = 750.99;
        double totalAmount = quatitySold * unitPrice;

        Console.WriteLine($"Producto: {product}");
        Console.WriteLine($"Cantidad vendida: {quatitySold}");
        Console.WriteLine($"Total : {totalAmount:C}");
    }
}