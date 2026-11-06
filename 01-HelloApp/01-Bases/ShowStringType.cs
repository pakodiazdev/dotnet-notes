partial class Program
{
    static void ShowStringType()
    {
        string name = "Francisco";
        string message = "Hola " + name;
        string interpolatedMessage = $"Hola {name}";
        Console.WriteLine(message);
        Console.WriteLine(interpolatedMessage);
        Console.WriteLine($"Tu nombre tiene {name.Length} letras");
        Console.WriteLine($"Tu nombre en mayúsculas es {name.ToUpper()}");

        // Casting, pasar un tipo de dato a string

        int number = 13;
        Console.WriteLine(number.ToString());

        bool isString = true;
        Console.WriteLine(isString);

        string stringNumber = "10" + 10;
        Console.WriteLine(stringNumber); 

    }
}