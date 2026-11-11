using System.Globalization;

partial class Program
{
    static void DatesOfLife()
    {
        DateTime brithDate = new DateTime(1987, 6, 6);
        TimeSpan difference = DateTime.Now - brithDate;

        Console.WriteLine($"Haz vivido {difference.Days}");
    }

    static void DaysUntilNextBirthday()
    {
        Console.WriteLine("Introduce tu fecha de nacimiento (dd//mm/aaaa):");
        string strBriDate = Console.ReadLine()!;
        DateTime bridate = DateTime.ParseExact(strBriDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        int month = bridate.Month;
        int day = bridate.Day;
        DateTime today = DateTime.Today;       
        DateTime newxtBrithDate = new DateTime(today.Year, month, day);
        if(newxtBrithDate < today)
        {
             newxtBrithDate.AddYears(1); 
        }
        TimeSpan current = newxtBrithDate - today;
        Console.WriteLine($"Faltan {current.Days} dias para tu próximo cumpleaños.");
    }
}