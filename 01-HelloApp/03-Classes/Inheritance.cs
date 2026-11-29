partial class Program
{
    static void Inheritance()
    {
        var student = new HogartsStudent()
        {
            Name = "Harry Pooter",
            House = "Gryffindor"
        };

        HowartsProfesor professor = new()
        {
            Name="Severu Snape",
            Subject="Porciones"
        };

        student.Greet(); 
        student.ShowHouse();
       
        professor.Greet();
        professor.MySubject();
    }
}

class Character
{
    public string? Name { get; set; }

    public void Greet()
    {
        WriteLine($"hola, soy {Name}");
    }
}


class HogartsStudent: Character
{
    public string House { get; set; }
    public void ShowHouse ()
    {
        WriteLine($"Pertenesco a la casa {House} en Howgarts");
    }
}

class HowartsProfesor: Character
{
    public string Subject { get; set; }

    public void MySubject()
    {
        WriteLine($"Enseño {Subject} en Hogarts");
    }
}