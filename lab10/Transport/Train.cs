using ConsoleUtils;

namespace Transport;

public class Train : Vehicle
{
    public const int MinWagons = 8;
    public const int MaxWagons = 20;
    public const int MinWagonCapacity = 36;
    public const int MaxWagonCapacity = 54;

    private int[] wagonCapacities = [];

    public int[] WagonCapacities
    {
        get => wagonCapacities;
        set
        {
            if (value == null)
                throw new ArgumentException("Wagons must not be null");
            CheckRange(value.Length, MinWagons, MaxWagons, "Wagon count");
            foreach (var wagonCapacity in value)
                CheckWagonCapacity(wagonCapacity);
            wagonCapacities = value;
        }
    }

    public Train()
    {
        var capacities = new int[MinWagons];
        Array.Fill(capacities, MinWagonCapacity);
        WagonCapacities = capacities;
    }

    public Train(string brand, string model, int year, int[] wagonCapacities)
        : base(brand, model, year)
    {
        WagonCapacities = wagonCapacities;
    }

    public Train(Train v) : base(v)
    {
        WagonCapacities = (int[])v.WagonCapacities.Clone();
    }

    public int GetSeatCount()
    {
        var sum = 0;
        foreach (var wagonCapacity in WagonCapacities)
            sum += wagonCapacity;
        return sum;
    }

    public void SetWagonCapacity(int wagon, int capacity)
    {
        CheckRange(wagon, 0, WagonCapacities.Length - 1, "Wagon index");
        WagonCapacities[wagon] = CheckWagonCapacity(capacity);
    }

    public override void ShowVirtual()
    {
        Console.WriteLine($"Train: {PrintFormatString()}");
    }

    public new void ShowNonVirtual()
    {
        Console.WriteLine($"Train: {PrintFormatString()}");
    }

    public override void Init()
    {
        base.Init();
        var wagonCount = ConsoleInput.ReadInt("Wagon count", MinWagons, MaxWagons);
        var capacities = new int[wagonCount];
        for (var i = 0; i < wagonCount; i++)
            capacities[i] = ConsoleInput.ReadInt(
                $"Seats in wagon {i + 1}", MinWagonCapacity,
                MaxWagonCapacity);
        WagonCapacities = capacities;
    }

    public override void RandomInit()
    {
        base.RandomInit();
        var capacities = new int[random.Next(MinWagons, MaxWagons + 1)];
        for (var i = 0; i < capacities.Length; i++)
            capacities[i] = random.Next(MinWagonCapacity, MaxWagonCapacity + 1);
        WagonCapacities = capacities;
    }

    public override bool Equals(object? obj)
    {
        if (!base.Equals(obj) || obj is not Train other)
            return false;
        if (WagonCapacities.Length != other.WagonCapacities.Length)
            return false;
        for (var i = 0; i < WagonCapacities.Length; i++)
        {
            if (WagonCapacities[i] != other.WagonCapacities[i])
                return false;
        }

        return true;
    }

    public override int GetHashCode()
    {
        var hash = base.GetHashCode();
        foreach (var wagonCapacity in WagonCapacities)
            hash = HashCode.Combine(hash, wagonCapacity);
        return hash;
    }

    public override string ToString()
    {
        return $"Train: {PrintFormatString()}";
    }

    public override object Clone()
    {
        return new Train(this);
    }

    protected string PrintFormatString()
    {
        return $"{Brand} {Model}, {Year}, "
               + $"wagons: {string.Join(" ", WagonCapacities)} ({GetSeatCount()} seats)";
    }

    private static int CheckWagonCapacity(int value)
    {
        return CheckRange(value, MinWagonCapacity, MaxWagonCapacity, "Wagon capacity");
    }
}