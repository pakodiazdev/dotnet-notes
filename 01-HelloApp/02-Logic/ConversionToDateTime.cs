using System.Globalization;

partial class Program
{
    static void ConversionToDateTime()
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-MX");

        int friends = int.Parse("101");
        double cost = 25.50;
        DateTime birthday = DateTime.Parse("02 Marzo 2025");
        WriteLine($"Tengo {friends} amigos para invitar a mi fiesta");
        WriteLine($"La celebración de mi cumpleaño será {birthday}");
        WriteLine($"Formato largo {birthday:D}");
        WriteLine($"El costo de la entrada sera: {cost:C}");
    }
}