partial class Program
{
    static void ShowTime()
    {
        DateTime now = DateTime.Now;
        DateTime today = DateTime.Today;
        DateTime nowWeekAgo = now.AddDays(-7);
        DateTime customDate = new DateTime(2025, 3, 2);
        DayOfWeek weekDay =  now.DayOfWeek;

        Console.WriteLine();
        Console.WriteLine($"Fecha y hora actual: {now}");
        Console.WriteLine($"Fecha actual: {today}");
        Console.WriteLine($"Hace una semana la sema {now} era {nowWeekAgo.ToString("dd/MM//yyy")}");
        Console.WriteLine($"Fecha personalizada_ {customDate}");
        Console.WriteLine($"Día de la semana: {weekDay}");
        Console.WriteLine();
    }
}