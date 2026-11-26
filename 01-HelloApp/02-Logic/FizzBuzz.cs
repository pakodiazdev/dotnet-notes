partial class Program
{
    static void FizzBuzz()
    {
        for (int i = 1; i<=100; i++)
        {
            if( i % 3 == 0 && i% 5 == 0)
            {
                WriteLine("FizzBuzz");
                continue;
            }
            if( i % 3 == 0) 
            {
                WriteLine("Fizz");
                continue;
            }
            if(i % 5 == 0)
            {
               WriteLine("Buzz"); 
               continue;
            }
            WriteLine(i);
        }
    }
}