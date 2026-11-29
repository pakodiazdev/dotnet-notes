partial class Program
{
    static void Methods()
    {
        Car car = new Car();
        car.Model = "Yaris";
        car.Year = 2022;
        WriteLine(car.ShowInfo());

        Car.GeneralInfo();

        

        // Un constructor
        Car sportCar = new Car("Ferrari", 2020);
        WriteLine(sportCar.ShowInfo());

        // Sintaxis simplificada
        Car collectionCar = new Car { Model = "Cadillac", Year=1980 };
        WriteLine(collectionCar.ShowInfo());

        // Lista de objetos
        WriteLine("Listado de autómoviles: ");
        List<Car> cars = new List<Car>()
        {
          new Car(){ Model="Duster", Year=2021 },
          new Car(model: "StepWay", year: 2019),
          new(){ Model="Captur", Year=200 }
        };

        foreach (var item in cars)
        {
            WriteLine(item.ShowInfo());
        }
    }
}

class Car
{
    public string? Model { get; set; }
    public int? Year { get; set; }

    public Car(string model, int year)
    {
        Model = model;
        Year = year;
    }

    public Car() { }

    ~Car()
    {
        WriteLine("Desctuctor llamdo. Recurso liberado");
    }

    public void ChangeModel(string model)
    {
        Model = model;
    }
    public string ShowInfo()
    {
        return $"Automóvil: {Model}, Año: {Year}";
    }
    public void ShowMessage() => WriteLine("Este es un autómovil");
    public void ShowMessage(string message) => WriteLine(message);

    public static void GeneralInfo()
    {
        WriteLine("El autómovil es uno de los trasmportes mas utilizados");
    }

}