partial class Program
{
    public static void ListDictionary ()
    {
        // List
        List<string> names = new List<string>{"Ana", "Carlos", "Juan"};
        names.Add("Lucia");

        Console.WriteLine($"Total de nombres: {names.Count}");
        foreach(var name in names)
        {
            Console.WriteLine(name);
        }

        names.Remove("Ana");

        bool isPresent = names.Contains("Ana");

        Console.WriteLine($"¿Ana esta en la lista? {isPresent}");

        // Dictionary
        Dictionary<int, string> students = new Dictionary<int, string>
        {
          {1, "Ana"},
          {2, "Feliper"},
          {3, "Elena"}  
        };

        foreach(var student in students)
        {
            Console.WriteLine($"ID: {student.Key}, Nombre: {student.Value}");
        }

        Console.WriteLine($"El estudiante con ID 1 es {students[1]}");
        
    }
}