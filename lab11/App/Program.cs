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

    private static readonly Type[] Types = new Type[] { typeof(Vehicle), typeof(Car), typeof(Train), typeof(Express) };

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
        var table = new Hashtable();
        while (table.Count < VehicleCount)
            VehicleCollections.Add(table, CreateRandomVehicle(table.Count));
        PrintHashtable(table);

        new Menu(
            new KeyValuePair<string, Action>("Print", () => PrintHashtable(table)),
            new KeyValuePair<string, Action>("Add", () => ActionAdd(table)),
            new KeyValuePair<string, Action>("Remove", () => ActionRemove(table)),
            new KeyValuePair<string, Action>("Number of vehicles of the given type",
                () => ActionCountByType(VehicleCollections.ToArray(table))),
            new KeyValuePair<string, Action>("Number of passengers in all expresses",
                () => ActionExpressSeats(VehicleCollections.ToArray(table))),
            new KeyValuePair<string, Action>("Cars with at least the given number of seats",
                () => ActionCarsWithMinCapacity(VehicleCollections.ToArray(table))),
            new KeyValuePair<string, Action>("Clone", () => PrintHashtable(VehicleCollections.DeepClone(table))),
            new KeyValuePair<string, Action>("Sort", () => PrintVehicles(VehicleCollections.ToSortedArray(table))),
            new KeyValuePair<string, Action>("Search", () => ActionSearch(table))
        ).Show();
    }

    private static void PrintHashtable(Hashtable table)
    {
        if (table.Count == 0)
        {
            Console.WriteLine("Hashtable is empty");
            return;
        }

        Console.WriteLine("====== HASHTABLE ======");
        foreach (DictionaryEntry entry in table)
            Console.WriteLine(entry.Value);
        Console.WriteLine("====== HASHTABLE ======");
    }

    private static void ActionAdd(Hashtable table)
    {
        if (!VehicleCollections.Add(table, ReadVehicle()))
            Console.WriteLine("Already exists");
        PrintHashtable(table);
    }

    private static void ActionRemove(Hashtable table)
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

    private static void ActionSearch(Hashtable table)
    {
        Console.WriteLine(table.ContainsKey(ReadVehicle()) ? "Found" : "Not found");
    }

    private static void ShowMenuQueue()
    {
        var queue = new Queue<Vehicle>();
        for (int i = 0; i < VehicleCount; i++)
            queue.Enqueue(CreateRandomVehicle(i));
        PrintVehicles(queue);

        new Menu(
            new KeyValuePair<string, Action>("Print", () => PrintVehicles(queue)),
            new KeyValuePair<string, Action>("Add (Enqueue)", () => ActionEnqueue(queue)),
            new KeyValuePair<string, Action>("Remove (Dequeue)", () => ActionDequeue(queue)),
            new KeyValuePair<string, Action>("Number of vehicles of the given type", () => ActionCountByType(queue)),
            new KeyValuePair<string, Action>("Number of passengers in all expresses", () => ActionExpressSeats(queue)),
            new KeyValuePair<string, Action>("Cars with at least the given number of seats",
                () => ActionCarsWithMinCapacity(queue)),
            new KeyValuePair<string, Action>("Clone", () => PrintVehicles(VehicleCollections.DeepClone(queue))),
            new KeyValuePair<string, Action>("Sort", () =>
            {
                VehicleCollections.Sort(queue);
                PrintVehicles(queue);
            }),
            new KeyValuePair<string, Action>("Search",
                () => Console.WriteLine(queue.Contains(ReadVehicle()) ? "Found" : "Not found"))
        ).Show();
    }

    private static void ActionEnqueue(Queue<Vehicle> queue)
    {
        queue.Enqueue(ReadVehicle());
        PrintVehicles(queue);
    }

    private static void ActionDequeue(Queue<Vehicle> queue)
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

        Console.WriteLine($"{name}: {car}");
        PrintSearchTime("List<Car>.Contains", () => collections.Cars.Contains(car));
        PrintSearchTime("List<string>.Contains", () => collections.CarStrings.Contains(carString));
        PrintSearchTime("Dictionary<Vehicle, Car>.ContainsKey",
            () => collections.CarsByVehicle.ContainsKey(baseVehicle));
        PrintSearchTime("Dictionary<string, Car>.ContainsKey",
            () => collections.CarsByString.ContainsKey(baseString));
        PrintSearchTime("Dictionary<Vehicle, Car>.ContainsValue",
            () => collections.CarsByVehicle.ContainsValue(car));
    }

    private static void PrintSearchTime(string method, Func<bool> search)
    {
        search(); search(); // warm-up: the first calls include JIT compilation and other one-time runtime work
        var stopwatch = Stopwatch.StartNew();
        var found = search();
        stopwatch.Stop();
        Console.WriteLine($"  {method,-40} {stopwatch.ElapsedTicks,8} ticks, found: {found}");
    }
}
