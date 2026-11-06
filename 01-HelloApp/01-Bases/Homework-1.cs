partial class Program
{
    static void SalaryCaculator()
    {
        string name = "Teddy";
        int workedHours = 12;
        int salalryPerHour = 20;
        int salary = workedHours * salalryPerHour;
        
        Console.WriteLine("Calculadora de salario");
        Console.WriteLine();
        Console.WriteLine($"Ingrese su nombre: {name}");
        Console.WriteLine($"Ingrese el número de horas trabajadas: {workedHours}");
        Console.WriteLine($"Ingrese el salario por hora: {salalryPerHour}");
        Console.WriteLine($"El salario para Teddy es de {salary}");
        Console.WriteLine();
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