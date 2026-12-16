using System.Collections;
using System.Diagnostics;
using Collections;
using ConsoleUtils;
using Transport;

namespace App;

public class Program
{
    private static void Main()
    {
        var inputer = new Inputer();

        inputer.ShowMenuMain();
    }
}

public class Inputer
{
    private const int VehicleCount = 10;
    private const int TestCollectionsCount = 1000;
    private const int WarmUpRuns = 2;

    private static readonly Type[] Types = [typeof(Vehicle), typeof(Car), typeof(Train), typeof(Express)];
    private static Hashtable table = new Hashtable();
    private static Queue<Vehicle> queue = new Queue<Vehicle>();

    public void ShowMenuMain()
    {
        new Menu(
            new KeyValuePair<string, Action>("Part 1: Hashtable", ShowMenuHashtable),
            new KeyValuePair<string, Action>("Part 2: Queue<Vehicle>", ShowMenuQueue),
            new KeyValuePair<string, Action>("Part 3: search time in TestCollections", ActionPart3)
        ).Show();
    }

    private static Vehicle CreateVehicle(int kind)
    {
        switch (kind)
        {
            case 0:
                return new Vehicle();
            case 1:
                return new Car();
            case 2:
                return new Train();
            default:
                return new Express();
        }
    }

    private static Vehicle CreateRandomVehicle(int index)
    {
        var vehicle = CreateVehicle(index < Types.Length ? index : Random.Shared.Next(Types.Length));
        vehicle.RandomInit();
        return vehicle;
    }

    private static int ReadType()
    {
        for (int i = 0; i < Types.Length; i++)
            Console.WriteLine($"{i + 1}. {Types[i].Name}");
        return ConsoleInput.ReadInt("Choose type", 1, Types.Length) - 1;
    }

    private static Vehicle ReadVehicle()
    {
        var vehicle = CreateVehicle(ReadType());
        vehicle.Init();
        return vehicle;
    }

    private static void ShowMenuHashtable()
    {
        table = new Hashtable();
        while (table.Count < VehicleCount)
            VehicleCollections.Add(table, CreateRandomVehicle(table.Count));
        PrintHashtable(table);

        new Menu(
            new KeyValuePair<string, Action>("Print", ActionPrintHashtable),
            new KeyValuePair<string, Action>("Add", ActionAdd),
            new KeyValuePair<string, Action>("Remove", ActionRemove),
            new KeyValuePair<string, Action>("Number of vehicles of the given type", ActionHashtableCountByType),
            new KeyValuePair<string, Action>("Number of passengers in all expresses", ActionHashtableExpressSeats),
            new KeyValuePair<string, Action>("Cars with at least the given number of seats",
                ActionHashtableCarsWithMinCapacity),
            new KeyValuePair<string, Action>("Clone", ActionHashtableClone),
            new KeyValuePair<string, Action>("Sort", ActionHashtableSort),
            new KeyValuePair<string, Action>("Search", ActionHashtableSearch)
        ).Show();
    }

    private static void PrintHashtable(Hashtable hashtable)
    {
        if (hashtable.Count == 0)
        {
            Console.WriteLine("Hashtable is empty");
            return;
        }

        Console.WriteLine("====== HASHTABLE ======");
        foreach (DictionaryEntry entry in hashtable)
            Console.WriteLine(entry.Value);
        Console.WriteLine("====== HASHTABLE ======");
    }

    private static void ActionPrintHashtable()
    {
        PrintHashtable(table);
    }

    private static void ActionAdd()
    {
        if (!VehicleCollections.Add(table, ReadVehicle()))
            Console.WriteLine("Already exists");
        PrintHashtable(table);
    }

    private static void ActionRemove()
    {
        var vehicle = ReadVehicle();
        if (!table.ContainsKey(vehicle))
        {
            Console.WriteLine("Not found");
            return;
        }

        table.Remove(vehicle);
        PrintHashtable(table);
    }

    private static void ActionHashtableCountByType()
    {
        ActionCountByType(VehicleCollections.ToArray(table));
    }

    private static void ActionHashtableExpressSeats()
    {
        ActionExpressSeats(VehicleCollections.ToArray(table));
    }

    private static void ActionHashtableCarsWithMinCapacity()
    {
        ActionCarsWithMinCapacity(VehicleCollections.ToArray(table));
    }

    private static void ActionHashtableClone()
    {
        PrintHashtable(VehicleCollections.DeepClone(table));
    }

    private static void ActionHashtableSort()
    {
        PrintVehicles(VehicleCollections.ToSortedArray(table));
    }

    private static void ActionHashtableSearch()
    {
        Console.WriteLine(table.ContainsKey(ReadVehicle()) ? "Found" : "Not found");
    }

    private static void ShowMenuQueue()
    {
        queue = new Queue<Vehicle>();
        for (int i = 0; i < VehicleCount; i++)
            queue.Enqueue(CreateRandomVehicle(i));
        PrintVehicles(queue);

        new Menu(
            new KeyValuePair<string, Action>("Print", ActionPrintQueue),
            new KeyValuePair<string, Action>("Add (Enqueue)", ActionEnqueue),
            new KeyValuePair<string, Action>("Remove (Dequeue)", ActionDequeue),
            new KeyValuePair<string, Action>("Number of vehicles of the given type", ActionQueueCountByType),
            new KeyValuePair<string, Action>("Number of passengers in all expresses", ActionQueueExpressSeats),
            new KeyValuePair<string, Action>("Cars with at least the given number of seats",
                ActionQueueCarsWithMinCapacity),
            new KeyValuePair<string, Action>("Clone", ActionQueueClone),
            new KeyValuePair<string, Action>("Sort", ActionQueueSort),
            new KeyValuePair<string, Action>("Search", ActionQueueSearch)
        ).Show();
    }

    private static void ActionPrintQueue()
    {
        PrintVehicles(queue);
    }

    private static void ActionEnqueue()
    {
        queue.Enqueue(ReadVehicle());
        PrintVehicles(queue);
    }

    private static void ActionDequeue()
    {
        if (queue.Count == 0)
        {
            Console.WriteLine("Queue is empty");
            return;
        }

        Console.Write("Removed: ");
        queue.Dequeue().ShowVirtual();
        PrintVehicles(queue);
    }

    private static void ActionQueueCountByType()
    {
        ActionCountByType(queue);
    }

    private static void ActionQueueExpressSeats()
    {
        ActionExpressSeats(queue);
    }

    private static void ActionQueueCarsWithMinCapacity()
    {
        ActionCarsWithMinCapacity(queue);
    }

    private static void ActionQueueClone()
    {
        PrintVehicles(VehicleCollections.DeepClone(queue));
    }

    private static void ActionQueueSort()
    {
        VehicleCollections.Sort(queue);
        PrintVehicles(queue);
    }

    private static void ActionQueueSearch()
    {
        Console.WriteLine(queue.Contains(ReadVehicle()) ? "Found" : "Not found");
    }

    private static void PrintVehicles(IEnumerable<Vehicle> vehicles)
    {
        if (!vehicles.Any())
        {
            Console.WriteLine("Collection is empty");
            return;
        }

        Console.WriteLine("====== VEHICLES ======");
        foreach (var vehicle in vehicles)
            vehicle.ShowVirtual();
        Console.WriteLine("====== VEHICLES ======");
    }

    private static void ActionCountByType(IEnumerable<Vehicle> vehicles)
    {
        var type = Types[ReadType()];
        Console.WriteLine($"{type.Name}: {VehicleQueries.CountByType(vehicles, type)}");
    }

    private static void ActionExpressSeats(IEnumerable<Vehicle> vehicles)
    {
        Console.WriteLine($"Passengers: {VehicleQueries.GetExpressSeatCount(vehicles)}");
    }

    private static void ActionCarsWithMinCapacity(IEnumerable<Vehicle> vehicles)
    {
        var minCapacity = ConsoleInput.ReadInt("Enter number of seats", Car.MinCapacity, Car.MaxCapacity);
        var cars = VehicleQueries.GetCarsWithMinCapacity(vehicles, minCapacity);
        if (cars.Length == 0)
            Console.WriteLine("Not found");
        foreach (var car in cars)
            car.ShowVirtual();
    }

    private static void ActionPart3()
    {
        var collections = new TestCollections(TestCollectionsCount);
        var cars = collections.Cars;
        Console.WriteLine($"List<Car>: {cars.Count}, List<string>: {collections.CarStrings.Count}, "
                          + $"Dictionary<Vehicle, Car>: {collections.CarsByVehicle.Count}, "
                          + $"Dictionary<string, Car>: {collections.CarsByString.Count}");

        MeasureSearch(collections, "First", new Car(cars[0]));
        MeasureSearch(collections, "Middle", new Car(cars[cars.Count / 2]));
        MeasureSearch(collections, "Last", new Car(cars[cars.Count - 1]));
        MeasureSearch(collections, "Absent", new Car("Absent", "Car", Vehicle.MinYear, Car.MinCapacity));
    }

    private static void MeasureSearch(TestCollections collections, string name, Car car)
    {
        var carString = car.ToString();
        var baseVehicle = car.BaseVehicle;
        var baseString = baseVehicle.ToString();
        var stopwatch = new Stopwatch();
        var found = false;
        Console.WriteLine($"{name}: {car}");

        for (int i = 0; i <= WarmUpRuns; i++)
        {
            stopwatch.Restart();
            found = collections.Cars.Contains(car);
            stopwatch.Stop();
        }
        PrintSearchTime("List<Car>.Contains", stopwatch, found);

        for (int i = 0; i <= WarmUpRuns; i++)
        {
            stopwatch.Restart();
            found = collections.CarStrings.Contains(carString);
            stopwatch.Stop();
        }
        PrintSearchTime("List<string>.Contains", stopwatch, found);

        for (int i = 0; i <= WarmUpRuns; i++)
        {
            stopwatch.Restart();
            found = collections.CarsByVehicle.ContainsKey(baseVehicle);
            stopwatch.Stop();
        }
        PrintSearchTime("Dictionary<Vehicle, Car>.ContainsKey", stopwatch, found);

        for (int i = 0; i <= WarmUpRuns; i++)
        {
            stopwatch.Restart();
            found = collections.CarsByString.ContainsKey(baseString);
            stopwatch.Stop();
        }
        PrintSearchTime("Dictionary<string, Car>.ContainsKey", stopwatch, found);

        for (int i = 0; i <= WarmUpRuns; i++)
        {
            stopwatch.Restart();
            found = collections.CarsByVehicle.ContainsValue(car);
            stopwatch.Stop();
        }
        PrintSearchTime("Dictionary<Vehicle, Car>.ContainsValue", stopwatch, found);
    }

    private static void PrintSearchTime(string method, Stopwatch stopwatch, bool found)
    {
        Console.WriteLine($"  {method,-40} {stopwatch.ElapsedTicks,8} ticks, found: {found}");
    }
}
