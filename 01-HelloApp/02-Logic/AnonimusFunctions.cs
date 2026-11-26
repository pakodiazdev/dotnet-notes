partial class Program
{
    static void AnonimusFunctions()
    {
        WriteLine(Square(5));
        WriteLine(LambdaSquare(10));

        List<int> numbers = [1, 2, 3, 4, 5];
        WriteLine($"{string.Join(", ", numbers)}");
        var evenNumbers = numbers.Where(n => n%2 ==0);
        WriteLine($"{string.Join(", ", evenNumbers)}");
    }

    static Func<int, int> Square = delegate (int number)
    {
        return number * number;
    };

    static Func<int, int> LambdaSquare = x => x * x;
}