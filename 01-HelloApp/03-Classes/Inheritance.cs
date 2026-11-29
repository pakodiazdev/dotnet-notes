partial class Program
{
    static void Inheritance()
    {
        Console.Clear();
        var student = new HogwartsStudent(
            house: "Gryffindor",
            name: "Harry Potter"
        );

        HogwartsProfessor professor = new(
            subject: "Pociones",
            name: "Severus Snape"
        );

        student.Greet(); 
        student.ShowHouse();
       
        professor.Greet();
        professor.MySubject();
    }
}

// Clase base: contiene lo que comparten estudiantes y profesores.
// El constructor primario recibe el nombre y lo usa para inicializar Name.
class Character(string name)
{
    public string Name { get; set; } = name;

    // virtual permite que las clases derivadas personalicen este método.
    public virtual void Greet()
    {
        WriteLine($"hola, soy {Name}");
    }
}

// HogwartsStudent hereda Name y Greet de Character y agrega sus propios datos y métodos.
// Character(name) pasa el nombre al constructor de la clase base.
class HogwartsStudent(string house, string name) : Character(name)
{
    public string House { get; set; } = house;
    public void ShowHouse ()
    {
        WriteLine($"Pertenezco a la casa {House} en Hogwarts");
    }

    public override void Greet()
    {
        // base.Greet(); // Descomentar para ejecutar también el saludo de Character.
        WriteLine($"Hola soy {Name} y soy estudiante");
    }
}

// HogwartsProfessor también hereda de Character, pero redefine Greet con su propio comportamiento.
class HogwartsProfessor(string subject, string name) : Character(name)
{
    public string Subject { get; set; } = subject;

    public void MySubject()
    {
        WriteLine($"Enseño {Subject} en Hogwarts");
    }

    public override void Greet()
    {
        // base.Greet(); // Descomentar para ejecutar también el saludo de Character.
        WriteLine($"Hola, soy {Name} y soy profesor de {Subject}");
    }
}