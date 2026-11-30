partial class Program
{
    static void HomeWorkBussFleet()
    {
        Bus corollaBus = new("Toyota", "Corolla", 2020, 30_000, 10_000);   
        Bus hondaBus = new("Honda", "Civic", 2019, 20_000, 8_000);
        Bus fordBus = new("Ford", "Fiesta", 2018, 25_000, 9_000);

        Fleet fleet = new();
        fleet.AddBus(corollaBus)
            .AddBus(hondaBus)
            .AddBus(fordBus)
            .ShowBuses();
        
        corollaBus.Drive(5_000);
        hondaBus.Drive(6_000);
        fordBus.Drive(3_000);

        fleet.ShowBuses();
    }
    
}

class Bus
{
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int Year { get; set; }
    public double Price { get; set; }
    public double TotalKilometers { get; set; }
    public Bus(string brand, string model, int year, double price, double totalKilometers)
    {
        Brand = brand;
        Model = model;
        Year = year;
        Price = price;
        TotalKilometers = totalKilometers;
    }

    public void Drive (int kilometers)
    {
        TotalKilometers += kilometers;
    }

    public void ShowPrice()
    {
        WriteLine($"Precio: {Price:C}");
    }
}

class Fleet
{
    private List<Bus> Buses = new List<Bus>();

    public Fleet AddBus(Bus bus)
    {
        Buses.Add(bus);
        return this;
    }

    public void ShowBuses()
    {
        foreach(var bus in Buses)
        {
            WriteLine($"Marca: {bus.Brand}, Modelo {bus.Model}, Año: {bus.Year}, Kilomtraje: {bus.TotalKilometers}");
        }
    }
}