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

public class Menu(params KeyValuePair<string, Action>[] actions)
{
    public void Show()
    {
        int command;
        do
        {
            for (int i = 0; i < actions.Length; i++)
                Console.WriteLine($"{i + 1}. {actions[i].Key}");
            Console.WriteLine("0. Back");

            Inputer.Input(out command);
            if (1 <= command && command <= actions.Length)
            {
                try
                {
                    actions[command - 1].Value();
                }
                catch (Exception e)
                {
                    Console.WriteLine($"\nUnexpected error: {e.Message}");
                }
            }
            else if (command != 0)
            {
                Console.WriteLine("Unknown command");
            }
        } while (command != 0);
    }
}

public class Inputer
{
    private const int VehicleCount = 10;

    public void ShowMenuMain()
    {
        new Menu(
            new KeyValuePair<string, Action>("Part 1: virtual and non-virtual methods", ActionPart1),
            new KeyValuePair<string, Action>("Part 2: queries", ShowMenuPart2),
            new KeyValuePair<string, Action>("Part 3: interfaces", ShowMenuPart3)
        ).Show();
    }

    public static void Input<T>(out T data) where T : IParsable<T>
    {
        while (true)
        {
            var buf = Console.ReadLine();
            if (T.TryParse(buf, null, out var parsed))
            {
                data = parsed;
                return;
            }

            Console.WriteLine("Invalid input. Try again :(");
        }
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.WriteLine($"{prompt} ({min}-{max}):");
            Input(out int value);
            if (min <= value && value <= max)
                return value;

            Console.WriteLine("Value is out of range. Try again.");
        }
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

    private static void PrintVehicles(Vehicle[] vehicles)
    {
        Console.WriteLine("====== VEHICLES ======");
        foreach (var vehicle in vehicles)
            vehicle.ShowVirtual();
        Console.WriteLine("====== VEHICLES ======");
    }

    private static void ActionPart1()
    {
        var vehicles = CreateVehicles();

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
        var vehicles = CreateVehicles();
        PrintVehicles(vehicles);

        new Menu(
            new KeyValuePair<string, Action>("Number of vehicles of the given type", () => ActionCountByType(vehicles)),
            new KeyValuePair<string, Action>("Number of passengers in all expresses", () => ActionExpressSeats(vehicles)),
            new KeyValuePair<string, Action>("Cars with at least the given number of seats", () => ActionCarsWithMinCapacity(vehicles)),
            new KeyValuePair<string, Action>("Print array", () => PrintVehicles(vehicles)),
            new KeyValuePair<string, Action>("Generate new array", () =>
            {
                vehicles = CreateVehicles();
                PrintVehicles(vehicles);
            })
        ).Show();
    }

    private static void ActionCountByType(Vehicle[] vehicles)
    {
        Type[] types = [typeof(Vehicle), typeof(Car), typeof(Train), typeof(Express)];
        for (int i = 0; i < types.Length; i++)
            Console.WriteLine($"{i + 1}. {types[i].Name}");

        var type = types[ReadInt("Choose type", 1, types.Length) - 1];
        Console.WriteLine($"{type.Name}: {VehicleQueries.CountByType(vehicles, type)}");
    }

    private static void ActionExpressSeats(Vehicle[] vehicles)
    {
        Console.WriteLine($"Passengers: {VehicleQueries.GetExpressSeatCount(vehicles)}");
    }

    private static void ActionCarsWithMinCapacity(Vehicle[] vehicles)
    {
        var minCapacity = ReadInt("Enter number of seats", Car.MinCapacity, Car.MaxCapacity);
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
        var vehicles = CreateVehicles();
        PrintVehicles(vehicles);

        new Menu(
            new KeyValuePair<string, Action>("Sort by brand, model and year (IComparable)", () => ActionSort(vehicles)),
            new KeyValuePair<string, Action>("Sort by year (IComparer)", () => ActionSortByYear(vehicles)),
            new KeyValuePair<string, Action>("Binary search by year", () => ActionSearch(vehicles)),
            new KeyValuePair<string, Action>("Print array", () => PrintVehicles(vehicles)),
            new KeyValuePair<string, Action>("Generate new array", () =>
            {
                vehicles = CreateVehicles();
                PrintVehicles(vehicles);
            })
        ).Show();
    }

    private static void ActionSort(Vehicle[] vehicles)
    {
        Array.Sort(vehicles);
        PrintVehicles(vehicles);
    }

    private static void ActionSortByYear(Vehicle[] vehicles)
    {
        Array.Sort(vehicles, new YearComparer());
        PrintVehicles(vehicles);
    }

    private static void ActionSearch(Vehicle[] vehicles)
    {
        var comparer = new YearComparer();
        Array.Sort(vehicles, comparer);
        PrintVehicles(vehicles);

        var year = ReadInt("Enter year", Vehicle.MinYear, Vehicle.MaxYear);
        var target = new Vehicle("Ford", "Model T", year);
        var index = VehicleQueries.BinarySearch(vehicles, target, comparer);
        if (index < 0)
            Console.WriteLine("Not found");
        else
            vehicles[index].ShowVirtual();
    }

    private static void ShowMenuIInit()
    {
        IInit[] items = [new Vehicle(), new Car(), new Train(), new Express(), new Driver()];
        foreach (var item in items)
            item.RandomInit();
        PrintItems(items);

        new Menu(
            new KeyValuePair<string, Action>("Print array", () => PrintItems(items)),
            new KeyValuePair<string, Action>("RandomInit() for all elements", () => ActionRandomInit(items)),
            new KeyValuePair<string, Action>("Init() for one element", () => ActionInit(items))
        ).Show();
    }

    private static void ActionRandomInit(IInit[] items)
    {
        foreach (var item in items)
            item.RandomInit();
        PrintItems(items);
    }

    private static void ActionInit(IInit[] items)
    {
        var index = ReadInt("Choose element", 1, items.Length);
        items[index - 1].Init();
        PrintItems(items);
    }

    private static void PrintItems(IInit[] items)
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
        var wagon = ReadInt("Enter wagon number", 1, wagonCount);
        var capacity = ReadInt("Enter new number of seats", Train.MinWagonCapacity, Train.MaxWagonCapacity);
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
