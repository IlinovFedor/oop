namespace Transport;

public class Car : Vehicle
{
    public const int MinCapacity = 1;
    public const int MaxCapacity = 9;

    private static readonly string[] carBrands = ["Lada", "Toyota", "Kia", "BMW"];
    private static readonly string[] carModels = ["Vesta", "Camry", "Rio", "X5"];
    private const string PlateLetters = "ABEKMHOPCTYX";

    private string plate = "";
    private int capacity;

    public string Plate
    {
        get => plate;
        set
        {
            if (!IsPlateValid(value))
                throw new ArgumentException("Plate must look like A123BC");
            plate = value;
        }
    }

    public int Capacity
    {
        get => capacity;
        set => capacity = CheckRange(value, MinCapacity, MaxCapacity, "Capacity");
    }

    public Car()
    {
        Plate = "A000AA";
        Capacity = MinCapacity;
    }

    public Car(string brand, string model, int year, string plate, int capacity) : base(brand, model, year)
    {
        Plate = plate;
        Capacity = capacity;
    }

    public Car(Car mold) : base(mold)
    {
        Plate = mold.Plate;
        Capacity = mold.Capacity;
    }

    public override void Show()
    {
        Console.WriteLine($"Car: {Brand} {Model}, {Year}, plate {Plate}, {Capacity} seats");
    }

    public new void Print()
    {
        Console.WriteLine($"Car: {Brand} {Model}, {Year}, plate {Plate}, {Capacity} seats");
    }

    public override void Init()
    {
        base.Init();
        ConsoleInput.ReadString("Plate (A123BC): ", value => Plate = value);
        ConsoleInput.ReadInt($"Capacity ({MinCapacity}-{MaxCapacity}): ", value => Capacity = value);
    }

    public override void RandomInit()
    {
        base.RandomInit();
        SetRandomName(carBrands, carModels);
        Plate = GetRandomPlate();
        Capacity = random.Next(2, 8);
    }

    public override bool Equals(object? obj)
    {
        return base.Equals(obj) && obj is Car other && Plate == other.Plate && Capacity == other.Capacity;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), Plate, Capacity);
    }

    public override object Clone()
    {
        return new Car(this);
    }

    private static bool IsPlateValid(string value)
    {
        if (value == null || value.Length != 6)
            return false;
        for (var i = 0; i < value.Length; i++)
        {
            var isDigitPlace = i >= 1 && i <= 3;
            if (isDigitPlace && !char.IsDigit(value[i]))
                return false;
            if (!isDigitPlace && !char.IsLetter(value[i]))
                return false;
        }
        return true;
    }

    private static string GetRandomPlate()
    {
        return $"{GetRandomLetter()}{random.Next(1000):D3}{GetRandomLetter()}{GetRandomLetter()}";
    }

    private static char GetRandomLetter()
    {
        return PlateLetters[random.Next(PlateLetters.Length)];
    }
}
