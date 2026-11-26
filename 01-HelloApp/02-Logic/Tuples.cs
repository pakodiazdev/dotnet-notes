partial class Program
{
    static void Tuples()
    {
        (int, string) myTuple = (42, "Hola");
        WriteLine($"Número {myTuple.Item1}, Texto: {myTuple.Item2}");

        (int Number, string Text) namedTuple = (5, "Nombreado");
        WriteLine($"Número {namedTuple.Number}, Texto: {namedTuple.Text}");

        var operations = Operations(20, 10);
        WriteLine($"Suma: { operations.Sum }, Sub: { operations.Sub }");

        (int sum, int sub) = Operations(30, 50);
        WriteLine($"Suma: { sum }, Sub: { sub }");
    }

    static (int Sum, int Sub) Operations (int a, int b) {
        return (a + b, a - b);
    }

}