partial class Program
{
    static void ShowNumericTypes()
    {
        int integerNumber = int.MaxValue;
        double decimalNumber = double.MaxValue;
        float floatingNumber = float.MaxValue;
        long LongNumber = long.MaxValue;
        decimal monetaryNumber = decimal.MaxValue;

        Console.WriteLine($"Entero:  {integerNumber}");
        Console.WriteLine($"Decimal: {decimalNumber}");
        Console.WriteLine($"Float:   {floatingNumber}");
        Console.WriteLine($"Long:    {LongNumber}");
        Console.WriteLine($"Decimal: {monetaryNumber}");

    }
}