partial class Program
{
    static void Array()
    {
        int [] numbers = new int[5];
        numbers[0] = 1;
        numbers[1] = 3;

        // asignación directa
         int[] numbers2 = new int[] { 5, 10, 15, 20, 25 };
        // ó 
        int [] numbers1 = [1, 2, 3, 4, 5];
        
        // Índices 
        Console.WriteLine($"Primer elemento: {numbers2[0]}");
        Console.WriteLine($"Segundo elemento: {numbers2[2]}");

        // Tamaño del arreglo
        Console.WriteLine($"Tamaño del arreglo: {numbers2.Length}");

        // Indices inversos
        // Último elemento
        Console.WriteLine($"Último elemento: {numbers2[^1]}");
        // Penúltimo elemento
        Console.WriteLine($"Penúltimo elemento: {numbers2[^2]}");

        // Rangos
        // Primeros 3 elementos
        int[] firstThree = numbers2[0..3];
        Console.WriteLine($"Primeros 3 elementos: {string.Join(", ", firstThree)}");

        // Últimos 2 elementos
        int[] lastTwo = numbers2[^2..];
        Console.WriteLine($"Últimos 2 elementos: {string.Join(", ", lastTwo)}");

        // Todos los elementos excepto el primero
        int[] allExceptFirst = numbers2[1..];
        Console.WriteLine($"Todos los elementos excepto el primero: {string.Join(", ", allExceptFirst)}");

        // Todos los elementos excepto el último
        int[] allExceptLast = numbers2[..^1];
        Console.WriteLine($"Todos los elementos excepto el último: {string.Join(", ", allExceptLast)}");    

        // del segundo al cuarto elemento
        int[] secondToFourth = numbers2[1..4];
        Console.WriteLine($"Del segundo al cuarto elemento: {string.Join(", ", secondToFourth)}");

        // del tercer al último penultimo elemento
        int[] thirdToSecondLast = numbers2[2..^1];
        Console.WriteLine($"Del tercer al penúltimo elemento: {string.Join(", ", thirdToSecondLast)}");
        
        // Iteración sobre el arreglo
        Console.WriteLine("Iteración sobre el arreglo:");
        foreach (int number in numbers2)
        {
            Console.WriteLine(number);          

        }
    }
}