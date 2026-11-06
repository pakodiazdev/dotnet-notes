partial class Program
{
    static void ShowNumericTypes()
    {
        int integerNumber = 42;
        double dobulelNumber = 3.1416d;
        float floatingNumber = 274f;
        long LongNumber = 300_200_100L;
        decimal monetaryNumber = 99.99m;

        Console.WriteLine($"Entero:  {integerNumber}");
        Console.WriteLine($"Double: {dobulelNumber}");
        Console.WriteLine($"Float:   {floatingNumber}");
        Console.WriteLine($"Long:    {LongNumber}");
        Console.WriteLine($"Decimal: {monetaryNumber}");

    }
}