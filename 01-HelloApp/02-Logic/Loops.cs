using System.Runtime.InteropServices;

partial class Program
{
    static void Loops()
    {
        // while
        int counter = 1;
        while(counter <= 5)
        {
            WriteLine($"Iteración: {counter}");
            counter++;
        }

        WriteLine("--------------------------");

        // do/while
        int number = 0;
        do
        {
            WriteLine($"Numero: {number}");
            number++;
        } while(number < 3);

        WriteLine("--------------------------");
        //for 
        for(int i = 0; i< 5; i++)
        {
            WriteLine($"Iteración (for) {i}");
        }
        //Iterrar arrays
        string[] fruits = ["Manzana", "Pera", "Piña"];
        // for
        for(int i = 0; i < fruits.Length; i++)
        {
            WriteLine($"Iteración (array-for) {fruits[i]}");
        }
        //foreach (arrays)
        
        foreach (var fruit in fruits)
        {
            WriteLine($"(array-foreach) - {fruit}");
        }

        //list
        List<string> names = ["Pedro", "Luis", "Nancy"];
        foreach (var name in names)
        {
            WriteLine($" (list-foreach) - {name}");
        }
    }
}