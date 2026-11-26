partial class Program
{
    static void Conversion()
    {
        // Conversión implícita: C# la realiza automáticamente cuando el tipo de destino puede
        // representar el valor de origen, como al convertir int a double.
        int number = 42;
        double decimalNumber = number;
        WriteLine(decimalNumber);

        // Conversión explícita (cast): al convertir double a int se descarta la parte decimal.
        // El valor se trunca hacia cero; no se redondea.
        double explicitDecimalNumber = 40.7;
        int integerNumber = (int)explicitDecimalNumber;
        WriteLine(integerNumber);

        // int.Parse convierte una cadena que contiene un entero válido a int.
        // Si el texto no tiene un formato válido, lanza FormatException.
        string text = "123";
        int parseNumber = int.Parse(text);
        WriteLine(parseNumber);

        // Convert es una clase de .NET con métodos para convertir valores entre tipos.
        // Convert.ToInt32(double) redondea al entero más cercano; si queda justo a la mitad,
        // redondea al entero par más cercano.
        double anotherDecimalNumber = 50.8;
        int convertedNumber = Convert.ToInt32(anotherDecimalNumber);
        WriteLine(convertedNumber); // 51: redondea.
        int castedNumber = (int)anotherDecimalNumber;
        WriteLine(castedNumber); // 50: trunca hacia cero.

        // Al leer un dato desde el teclado, int.TryParse intenta convertirlo a int.
        // Si no puede, devuelve false en vez de lanzar una excepción.
        Write("Escribe un número: ");
        if (int.TryParse(ReadLine(), out int parsedInput))
        {
            WriteLine($"Número convertido: {parsedInput}");
        }
    }
}