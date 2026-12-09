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

    private Vehicle[] _vehicles = CreateVehicles(VehicleCount);

    public void ShowMenuMain()
    {
        new Menu(
            new KeyValuePair<string, Action>("Generate new vehicles", ActionGenerateVehicles),
            new KeyValuePair<string, Action>("Print vehicles", () => PrintVehicles(_vehicles)),
            new KeyValuePair<string, Action>("Part 1: virtual and non-virtual methods", ActionVirtualAndNonVirtual),
            new KeyValuePair<string, Action>("Part 2: queries", ShowMenuQueries),
            new KeyValuePair<string, Action>("Part 3: interfaces", ShowMenuInterfaces)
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

    private static int ReadInt(string prompt, int min = 1, int max = int.MaxValue)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            Input(out int value);
            if (min <= value && value <= max)
                return value;

            Console.WriteLine("Value is out of range. Try again.");
        }
    }

    private static string ReadText(string prompt)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            var line = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(line))
                return line.Trim();

            Console.WriteLine("Line is empty. Try again.");
        }
    }

    private static Vehicle[] CreateVehicles(int count)
    {
        var vehicles = new Vehicle[count];
        for (int i = 0; i < count; i++)
        {
            vehicles[i] = CreateVehicle(i < 4 ? i : Random.Shared.Next(4));
            vehicles[i].RandomInit();
        }

        return vehicles;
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

    private static void PrintVehicles(Vehicle[] vehicles)
    {
        Console.WriteLine("====== VEHICLES ======");
        foreach (var vehicle in vehicles)
            vehicle.Show();
        Console.WriteLine("====== VEHICLES ======");
    }

    private void ActionGenerateVehicles()
    {
        _vehicles = CreateVehicles(VehicleCount);
        PrintVehicles(_vehicles);
    }

    private void ActionVirtualAndNonVirtual()
    {
        Console.WriteLine("Virtual Show() calls the method of the real type:");
        foreach (var vehicle in _vehicles)
            vehicle.Show();

        Console.WriteLine();
        Console.WriteLine("Non-virtual Print() through Vehicle[] always calls Vehicle.Print():");
        foreach (var vehicle in _vehicles)
            vehicle.Print();
    }

    private void ShowMenuQueries()
    {
        new Menu(
            new KeyValuePair<string, Action>("Number of vehicles of the given type", ActionCountByType),
            new KeyValuePair<string, Action>("Number of passengers in all wagons of the express", ActionExpressSeats),
            new KeyValuePair<string, Action>("Plates of cars made not earlier than the given year", ActionCarPlates)
        ).Show();
    }

    private void ActionCountByType()
    {
        Type[] types = [typeof(Vehicle), typeof(Car), typeof(Train), typeof(Express)];
        for (int i = 0; i < types.Length; i++)
            Console.WriteLine($"{i + 1}. {types[i].Name}");

        var type = types[ReadInt($"Choose type (1-{types.Length}):", 1, types.Length) - 1];
        Console.WriteLine($"{type.Name}: {Depot.CountByType(_vehicles, type)}");
    }

    private void ActionExpressSeats()
    {
        PrintVehicles(_vehicles);
        var number = ReadInt($"Enter express number ({Train.MinNumber}-{Train.MaxNumber}):", Train.MinNumber, Train.MaxNumber);
        var seats = Depot.GetExpressSeatCount(_vehicles, number);
        if (seats == 0)
        {
            Console.WriteLine("No express with this number");
            return;
        }

        Console.WriteLine($"Passengers: {seats}");
    }

    private void ActionCarPlates()
    {
        var year = ReadInt($"Enter year ({Vehicle.MinYear}-{Vehicle.MaxYear}):", Vehicle.MinYear, Vehicle.MaxYear);
        var plates = Depot.GetCarPlates(_vehicles, year);
        if (plates.Length == 0)
        {
            Console.WriteLine("No cars found");
            return;
        }

        Console.WriteLine(string.Join(", ", plates));
    }

    private void ShowMenuInterfaces()
    {
        new Menu(
            new KeyValuePair<string, Action>("Sort by year (IComparable)", ActionSortByYear),
            new KeyValuePair<string, Action>("Sort by brand and model (IComparer)", ActionSortByBrand),
            new KeyValuePair<string, Action>("Binary search by brand and model", ActionSearch),
            new KeyValuePair<string, Action>("IInit array", ShowMenuIInit),
            new KeyValuePair<string, Action>("Clone and ShallowCopy", ActionClone)
        ).Show();
    }

    private void ActionSortByYear()
    {
        Array.Sort(_vehicles);
        PrintVehicles(_vehicles);
    }

    private void ActionSortByBrand()
    {
        Array.Sort(_vehicles, new BrandComparer());
        PrintVehicles(_vehicles);
    }

    private void ActionSearch()
    {
        var comparer = new BrandComparer();
        Array.Sort(_vehicles, comparer);
        PrintVehicles(_vehicles);

        var target = new Vehicle(ReadText("Enter brand:"), ReadText("Enter model:"), Vehicle.MaxYear);
        Console.WriteLine($"Array.BinarySearch: {Array.BinarySearch(_vehicles, target, comparer)}");
        Console.WriteLine($"Own binary search: {Depot.BinarySearch(_vehicles, target, comparer)}");
    }

    private void ShowMenuIInit()
    {
        IInit[] items = [new Vehicle(), new Car(), new Train(), new Express(), new Driver()];
        PrintItems(items);

        new Menu(
            new KeyValuePair<string, Action>("RandomInit() for all elements", () => ActionRandomInit(items)),
            new KeyValuePair<string, Action>("Init() for one element", () => ActionInit(items)),
            new KeyValuePair<string, Action>("Print array", () => PrintItems(items))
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
        var index = ReadInt($"Choose element (1-{items.Length}):", 1, items.Length);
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
                vehicle.Show();
            else if (items[i] is Driver driver)
                driver.Show();
        }
        Console.WriteLine("===== IINIT ARRAY =====");
    }

    private static void ActionClone()
    {
        var original = new Express("Siemens", "Sapsan", 2009, 752, "Moscow - Saint Petersburg", [60, 60, 60], 250);
        var clone = (Express)original.Clone();
        var shallow = (Express)original.ShallowCopy();

        Console.WriteLine("Original, Clone() and ShallowCopy():");
        original.Show();
        clone.Show();
        shallow.Show();

        original.SetWagonCapacity(0, 10);
        Console.WriteLine();
        Console.WriteLine("Seats in wagon 1 of the original changed to 10:");
        Console.Write("Original: ");
        original.Show();
        Console.Write("Clone:    ");
        clone.Show();
        Console.Write("Shallow:  ");
        shallow.Show();
        Console.WriteLine("Clone copied the wagons array, ShallowCopy shares it with the original.");
    }
}
