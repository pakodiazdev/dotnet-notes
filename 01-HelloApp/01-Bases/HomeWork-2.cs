using System.Globalization;

partial class Program
{
    static void DatesOfLife()
    {
        DateTime birthDate = new DateTime(1987, 6, 6);
        TimeSpan difference = DateTime.Now - birthDate;

        Console.WriteLine($"Has vivido {difference.Days} días");
    }

    static void DaysUntilNextBirthday()
    {
        Console.WriteLine("Introduce tu fecha de nacimiento (dd/mm/aaaa):");
        string? input = Console.ReadLine();

        if (!DateTime.TryParseExact(input, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime birthDate))
        {
            Console.WriteLine("Fecha inválida. Usa el formato dd/mm/aaaa.");
            return;
        }

        DateTime today = DateTime.Today;

        // AddYears ajusta el 29 de febrero al 28 en años no bisiestos.
        DateTime nextBirthday = birthDate.AddYears(today.Year - birthDate.Year);
        if (nextBirthday < today)
        {
            // DateTime es inmutable: AddYears devuelve una fecha nueva que hay que asignar.
            nextBirthday = birthDate.AddYears(today.Year - birthDate.Year + 1);
        }

        TimeSpan remaining = nextBirthday - today;
        Console.WriteLine($"Faltan {remaining.Days} días para tu próximo cumpleaños.");
    }
}
