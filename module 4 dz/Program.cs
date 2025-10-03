using System;

interface IVehicle
{
    void Drive();
    void Refuel();
}

class Car : IVehicle
{
    private string Brand;
    private string Model;
    private string FuelType;


public Car(string brand, string model, string fuelType)
    {
        Brand = brand;
        Model = model;
        FuelType = fuelType;
    }

    public void Drive() => Console.WriteLine($"Автомобиль {Brand} {Model} едет");
    public void Refuel() => Console.WriteLine($"Автомобиль {Brand} {Model} заправлен топливом: {FuelType}");

}

class Motorcycle : IVehicle
{
    private string Type;
    private int EngineCapacity;


public Motorcycle(string type, int engineCapacity)
    {
        Type = type;
        EngineCapacity = engineCapacity;
    }

    public void Drive() => Console.WriteLine($"Мотоцикл ({Type}, {EngineCapacity}cc) едет");
    public void Refuel() => Console.WriteLine($"Мотоцикл ({Type}, {EngineCapacity}cc) заправлен бензином");


}

class Truck : IVehicle
{
    private int LoadCapacity;
    private int Axles;


public Truck(int loadCapacity, int axles)
    {
        LoadCapacity = loadCapacity;
        Axles = axles;
    }

    public void Drive() => Console.WriteLine($"Грузовик с грузоподъемностью {LoadCapacity} кг и осями {Axles} едет");
    public void Refuel() => Console.WriteLine($"Грузовик ({LoadCapacity} кг) заправлен дизелем");


}

class Bus : IVehicle
{
    private int Seats;
    private string Route;


public Bus(int seats, string route)
    {
        Seats = seats;
        Route = route;
    }

    public void Drive() => Console.WriteLine($"Автобус на маршруте {Route} с {Seats} местами едет");
    public void Refuel() => Console.WriteLine($"Автобус ({Seats} мест) заправлен газом");


}

class Scooter : IVehicle
{
    private string Model;
    private int BatteryCapacity;


public Scooter(string model, int batteryCapacity)
    {
        Model = model;
        BatteryCapacity = batteryCapacity;
    }

    public void Drive() => Console.WriteLine($"Электросамокат {Model} ({BatteryCapacity}Wh) едет");
    public void Refuel() => Console.WriteLine($"Электросамокат {Model} заряжен");

}

abstract class VehicleFactory
{
    public abstract IVehicle CreateVehicle();
}

class CarFactory : VehicleFactory
{
    private string Brand;
    private string Model;
    private string FuelType;


public CarFactory(string brand, string model, string fuelType)
    {
        Brand = brand;
        Model = model;
        FuelType = fuelType;
    }

    public override IVehicle CreateVehicle() => new Car(Brand, Model, FuelType);


}

class MotorcycleFactory : VehicleFactory
{
    private string Type;
    private int EngineCapacity;


public MotorcycleFactory(string type, int engineCapacity)
    {
        Type = type;
        EngineCapacity = engineCapacity;
    }

    public override IVehicle CreateVehicle() => new Motorcycle(Type, EngineCapacity);


}

class TruckFactory : VehicleFactory
{
    private int LoadCapacity;
    private int Axles;


public TruckFactory(int loadCapacity, int axles)
    {
        LoadCapacity = loadCapacity;
        Axles = axles;
    }

    public override IVehicle CreateVehicle() => new Truck(LoadCapacity, Axles);


}

class BusFactory : VehicleFactory
{
    private int Seats;
    private string Route;


public BusFactory(int seats, string route)
    {
        Seats = seats;
        Route = route;
    }

    public override IVehicle CreateVehicle() => new Bus(Seats, Route);


}

class ScooterFactory : VehicleFactory
{
    private string Model;
    private int BatteryCapacity;


public ScooterFactory(string model, int batteryCapacity)
    {
        Model = model;
        BatteryCapacity = batteryCapacity;
    }

    public override IVehicle CreateVehicle() => new Scooter(Model, BatteryCapacity);


}

class Program
{
    static void Main()
    {
        Console.WriteLine("Выберите тип транспорта: car, motorcycle, truck, bus, scooter");
        string choice = Console.ReadLine()?.ToLower();


    VehicleFactory factory = choice switch
    {
        "car" => CreateCarFactory(),
        "motorcycle" => CreateMotorcycleFactory(),
        "truck" => CreateTruckFactory(),
        "bus" => CreateBusFactory(),
        "scooter" => CreateScooterFactory(),
        _ => null
    };

        if (factory == null)
        {
            Console.WriteLine("Неверный выбор");
            return;
        }

        IVehicle vehicle = factory.CreateVehicle();
        vehicle.Drive();
        vehicle.Refuel();
    }

    static CarFactory CreateCarFactory()
    {
        Console.Write("Введите марку авто: ");
        string brand = Console.ReadLine();
        Console.Write("Введите модель авто: ");
        string model = Console.ReadLine();
        Console.Write("Введите тип топлива: ");
        string fuel = Console.ReadLine();
        return new CarFactory(brand, model, fuel);
    }

    static MotorcycleFactory CreateMotorcycleFactory()
    {
        Console.Write("Введите тип мотоцикла (спортивный/туристический): ");
        string type = Console.ReadLine();
        Console.Write("Введите объем двигателя (cc): ");
        int cc = int.Parse(Console.ReadLine() ?? "0");
        return new MotorcycleFactory(type, cc);
    }

    static TruckFactory CreateTruckFactory()
    {
        Console.Write("Введите грузоподъемность (кг): ");
        int capacity = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Введите количество осей: ");
        int axles = int.Parse(Console.ReadLine() ?? "0");
        return new TruckFactory(capacity, axles);
    }

    static BusFactory CreateBusFactory()
    {
        Console.Write("Введите количество мест: ");
        int seats = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Введите маршрут: ");
        string route = Console.ReadLine();
        return new BusFactory(seats, route);
    }

    static ScooterFactory CreateScooterFactory()
    {
        Console.Write("Введите модель самоката: ");
        string model = Console.ReadLine();
        Console.Write("Введите емкость батареи (Wh): ");
        int capacity = int.Parse(Console.ReadLine() ?? "0");
        return new ScooterFactory(model, capacity);
    }


}
