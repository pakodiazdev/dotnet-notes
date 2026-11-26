partial class Program
{
    static void Generics()
    {
        string[] names = ["Juan", "Luis", "Diana"];
        int[] numbers = [1, 15, 20, 25, 50];

        Console.WriteLine($"Tamaño del arreglo númerico {GetArrayLength(numbers)}");
        Console.WriteLine($"Tamaño del arreglo de string {GetArrayLength(names)}");

        Box<int> numberBox = new Box<int> { Content=50 };
        Box<string> stringBox = new Box<string> { Content="Hola Generic wordl" };

        numberBox.Show();
        stringBox.Show();
    }

    static int GetArrayLength<T>(T[] array)
    {
        return array.Length;
    }
}

class Box<T>
{
    public T? Content { get; set; }

    public void Show()
    {
        Console.WriteLine($"Conteniedo: {Content}");
    }
}