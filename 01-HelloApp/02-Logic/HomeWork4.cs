partial class Program
{

    static void PrintMultiplicationTable(int number, int tableLimit = 10)
    {
        WriteLine($"Tabla de multipliadr del número {number} desde el 1 hasta el {tableLimit}");
        for(int i = 1; i <= tableLimit; i++)
        {
            WriteLine($"{number} x {i} = { number * i }");
        }
        WriteLine();
    } 
    static void HomeWork4()
    {
        PrintFactorialTable();
        PrintFactorialTable(10);

        PrintMultiplicationTable(5);
        PrintMultiplicationTable(10, 20);
        PrintMultiplicationTable(
            number: 5,
            tableLimit: 7
        );
        PrintMultiplicationTable(
            tableLimit: 7,
            number: 5
        );
    }

    static void PrintFactorialTable(int number = 5)
    {
        int pr = 1;
        for(int i = 1; i <= number; i++)
        {
            int factorial = i * pr;
            WriteLine($"{i}! = { factorial }");
            pr = factorial;
            
        }
    }


}