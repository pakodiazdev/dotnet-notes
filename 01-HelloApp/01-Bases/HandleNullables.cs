partial class Program
{
    static void HandleNullable()
    {
        // No nulificable
        string firstName = "carlos";

        // Nulificable
        string? lastName = null;

        
        Console.WriteLine($"Nombre: {firstName}");
        // un valor nullo se debe de tratar para evitar una exepcion 
        /*
        if(lastName != null)
        {
            Console.WriteLine($"Apellido: {lastName}");
        }
        else
        {
            Console.WriteLine("Apellido: (no especificado)");
        }
        */
        // Operador de coalecencia nulla ?? nos permite simplicar el codigo anterior

        Console.WriteLine($"Apellido: {lastName ?? "(no especificado)"}");
    }
}