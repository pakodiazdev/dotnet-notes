partial class Program
{
    static void TypeDifference()
    {
        // Tipo de valor
        // - se guarda en la pila de memrio (stack)
        // - cada variable tiene su propia copia del dato
        int x = 5;
        int y = x; // se asigna como copia el valor de x
        y = 15; // esto solo modifica el valor de y y no el de x
        Console.WriteLine($"x:{x}, y:{y}"); // out: x: 5, y:15

        // Tipo de referencia
        // - se guarda en montón de memoria (heap)
        // - Varias variable pueden apuntar al mismo objeto
        //   si un se modfica el objeto, todas sus referecias son afectadas   
        Person person1 = new Person { Name = "Francisco"}; // Se crea un objeto de tipo persona y se guarda su referencia a prerson1
        Person person2 = person1; // Se asgina la referencia de person1 a person2
        person2.Name = "Maribel"; // Se modifica person2.Name, al ser una referencia apuntan al mismo objeto, person1.Name tambien cambia su valor
        Console.WriteLine($" persona1.Name {person1.Name}"); // out: Maribel
    }
}


class Person
{
    public string? Name { get; set; }
}