partial class Program
{
    static void SalaryCalculator()
    {
        Console.WriteLine("Calculadora de salario \n");

        Console.Write("Ingrese su nombre: ");
        string? name = Console.ReadLine(); // ? indica que puede almacenar valores null

        Console.Write("Ingrese el número de horas trabajadas: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal workedHours) || workedHours < 0)
        {
            Console.WriteLine("Escribe un número de horas válido.");
            return;
        }

        Console.Write("Ingrese el salario por hora: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal rate) || rate < 0)
        {
            Console.WriteLine("Escribe un salario por hora válido.");
            return;
        }

        decimal salary = workedHours * rate;
        Console.WriteLine($"El salario para {name} es de {salary:C} \n");
    }

    static void SaleReport()
    {
        string product = "Laptop";
        int quantitySold = 3;
        decimal unitPrice = 750.99m;
        decimal totalAmount = quantitySold * unitPrice;

        Console.WriteLine($"Producto: {product}");
        Console.WriteLine($"Cantidad vendida: {quantitySold}");
        Console.WriteLine($"Total : {totalAmount:C}");
    }
}
