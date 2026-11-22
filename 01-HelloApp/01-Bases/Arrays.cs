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
       

    }
}