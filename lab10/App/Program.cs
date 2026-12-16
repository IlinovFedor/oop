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

    private static Vehicle[] vehicles = new Vehicle[0];
    private static IInit[] items = new IInit[0];

    public void ShowMenuMain()
    {
        new Menu(
            new KeyValuePair<string, Action>("Part 1: virtual and non-virtual methods", ActionPart1),
            new KeyValuePair<string, Action>("Part 2: queries", ShowMenuPart2),
            new KeyValuePair<string, Action>("Part 3: interfaces", ShowMenuPart3)
        ).Show();
    }

    private static Vehicle[] CreateVehicles()
    {
        var vehicles = new Vehicle[VehicleCount];
        for (int i = 0; i < VehicleCount; i++)
        {
            int kind = i < 4 ? i : Random.Shared.Next(4);
            switch (kind)
            {
                case 0:
                    vehicles[i] = new Vehicle();
                    break;
                case 1:
                    vehicles[i] = new Car();
                    break;
                case 2:
                    vehicles[i] = new Train();
                    break;
                default:
                    vehicles[i] = new Express();
                    break;
            }

            vehicles[i].RandomInit();
        }

        return vehicles;
    }

    private static void PrintVehicles()
    {
        Console.WriteLine("====== VEHICLES ======");
        foreach (var vehicle in vehicles)
            vehicle.ShowVirtual();
        Console.WriteLine("====== VEHICLES ======");
    }

    private static void ActionPart1()
    {
        vehicles = CreateVehicles();

        Console.WriteLine("ShowVirtual():");
        foreach (var vehicle in vehicles)
            vehicle.ShowVirtual();

        Console.WriteLine();
        Console.WriteLine("ShowNonVirtual():");
        foreach (var vehicle in vehicles)
            vehicle.ShowNonVirtual();
    }

    private static void ShowMenuPart2()
    {
        vehicles = CreateVehicles();
        PrintVehicles();

        new Menu(
            new KeyValuePair<string, Action>("Number of vehicles of the given type", ActionCountByType),
            new KeyValuePair<string, Action>("Number of passengers in all expresses", ActionExpressSeats),
            new KeyValuePair<string, Action>("Cars with at least the given number of seats", ActionCarsWithMinCapacity),
            new KeyValuePair<string, Action>("Print array", PrintVehicles),
            new KeyValuePair<string, Action>("Generate new array", ActionGenerateVehicles)
        ).Show();
    }

    private static void ActionGenerateVehicles()
    {
        vehicles = CreateVehicles();
        PrintVehicles();
    }

    private static void ActionCountByType()
    {
        Type[] types = [typeof(Vehicle), typeof(Car), typeof(Train), typeof(Express)];
        for (int i = 0; i < types.Length; i++)
            Console.WriteLine($"{i + 1}. {types[i].Name}");

        var type = types[ConsoleInput.ReadInt("Choose type", 1, types.Length) - 1];
        Console.WriteLine($"{type.Name}: {VehicleQueries.CountByType(vehicles, type)}");
    }

    private static void ActionExpressSeats()
    {
        Console.WriteLine($"Passengers: {VehicleQueries.GetExpressSeatCount(vehicles)}");
    }

    private static void ActionCarsWithMinCapacity()
    {
        var minCapacity = ConsoleInput.ReadInt("Enter number of seats", Car.MinCapacity, Car.MaxCapacity);
        var cars = VehicleQueries.GetCarsWithMinCapacity(vehicles, minCapacity);
        if (cars.Length == 0)
            Console.WriteLine("Not found");
        foreach (var car in cars)
            car.ShowVirtual();
    }

    private static void ShowMenuPart3()
    {
        new Menu(
            new KeyValuePair<string, Action>("Sorting and search", ShowMenuSorting),
            new KeyValuePair<string, Action>("IInit array", ShowMenuIInit),
            new KeyValuePair<string, Action>("Clone and ShallowCopy", ActionClone)
        ).Show();
    }

    private static void ShowMenuSorting()
    {
        vehicles = CreateVehicles();
        PrintVehicles();

        new Menu(
            new KeyValuePair<string, Action>("Sort by brand, model and year (IComparable)", ActionSort),
            new KeyValuePair<string, Action>("Sort by year (IComparer)", ActionSortByYear),
            new KeyValuePair<string, Action>("Binary search by year", ActionSearch),
            new KeyValuePair<string, Action>("Print array", PrintVehicles),
            new KeyValuePair<string, Action>("Generate new array", ActionGenerateVehicles)
        ).Show();
    }

    private static void ActionSort()
    {
        Array.Sort(vehicles);
        PrintVehicles();
    }

    private static void ActionSortByYear()
    {
        Array.Sort(vehicles, new YearComparer());
        PrintVehicles();
    }

    private static void ActionSearch()
    {
        var comparer = new YearComparer();
        Array.Sort(vehicles, comparer);
        PrintVehicles();

        var year = ConsoleInput.ReadInt("Enter year", Vehicle.MinYear, Vehicle.MaxYear);
        var target = new Vehicle("Ford", "Model T", year);
        var index = VehicleQueries.BinarySearch(vehicles, target, comparer);
        if (index < 0)
            Console.WriteLine("Not found");
        else
            vehicles[index].ShowVirtual();
    }

    private static void ShowMenuIInit()
    {
        items = [new Vehicle(), new Car(), new Train(), new Express(), new Driver()];
        foreach (var item in items)
            item.RandomInit();
        PrintItems();

        new Menu(
            new KeyValuePair<string, Action>("Print array", PrintItems),
            new KeyValuePair<string, Action>("RandomInit() for all elements", ActionRandomInit),
            new KeyValuePair<string, Action>("Init() for one element", ActionInit)
        ).Show();
    }

    private static void ActionRandomInit()
    {
        foreach (var item in items)
            item.RandomInit();
        PrintItems();
    }

    private static void ActionInit()
    {
        var index = ConsoleInput.ReadInt("Choose element", 1, items.Length);
        items[index - 1].Init();
        PrintItems();
    }

    private static void PrintItems()
    {
        Console.WriteLine("===== IINIT ARRAY =====");
        for (int i = 0; i < items.Length; i++)
        {
            Console.Write($"{i + 1}: ");
            if (items[i] is Vehicle vehicle)
                vehicle.ShowVirtual();
            else if (items[i] is Driver driver)
                driver.Show();
        }
        Console.WriteLine("===== IINIT ARRAY =====");
    }

    private static void ActionClone()
    {
        var original = new Train();
        original.RandomInit();
        var clone = (Train)original.Clone();
        var shallow = (Train)original.ShallowCopy();
        PrintCopies(original, clone, shallow);

        var wagonCount = original.WagonCapacities.Length;
        var wagon = ConsoleInput.ReadInt("Enter wagon number", 1, wagonCount);
        var capacity = ConsoleInput.ReadInt("Enter new number of seats", Train.MinWagonCapacity, Train.MaxWagonCapacity);
        original.SetWagonCapacity(wagon - 1, capacity);

        PrintCopies(original, clone, shallow);
    }

    private static void PrintCopies(Train original, Train clone, Train shallow)
    {
        Console.Write("Original: ");
        original.ShowVirtual();
        Console.Write("Clone:    ");
        clone.ShowVirtual();
        Console.Write("Shallow:  ");
        shallow.ShowVirtual();
        Console.WriteLine($"original.Equals(clone):   {original.Equals(clone)}");
        Console.WriteLine($"original.Equals(shallow): {original.Equals(shallow)}");
    }
}
