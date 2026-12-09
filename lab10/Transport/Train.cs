namespace Transport;

public class Train : Vehicle
{
    public const int MinNumber = 1;
    public const int MaxNumber = 999;
    public const int MaxWagons = 20;
    public const int MinWagonCapacity = 1;
    public const int MaxWagonCapacity = 150;

    private static readonly string[] trainBrands = ["Siemens", "Stadler", "TMH", "Alstom"];
    private static readonly string[] trainModels = ["Desiro", "FLIRT", "EP2D", "Coradia"];
    private static readonly string[] directions = ["Perm - Moscow", "Perm - Kazan", "Perm - Yekaterinburg", "Moscow - Saint Petersburg"];

    private int number;
    private string direction = "";
    private int[] wagonCapacities = [];

    public int Number
    {
        get => number;
        set => number = CheckRange(value, MinNumber, MaxNumber, "Number");
    }

    public string Direction
    {
        get => direction;
        set => direction = CheckText(value, "Direction");
    }

    public int[] WagonCapacities
    {
        get => wagonCapacities;
        set
        {
            if (value == null)
                throw new ArgumentException("Wagons must not be null");
            CheckRange(value.Length, 1, MaxWagons, "Wagon count");
            foreach (var wagonCapacity in value)
                CheckWagonCapacity(wagonCapacity);
            wagonCapacities = value;
        }
    }

    public Train()
    {
        Number = MinNumber;
        Direction = "Unknown";
        WagonCapacities = [MinWagonCapacity];
    }

    public Train(string brand, string model, int year, int number, string direction, int[] wagonCapacities)
        : base(brand, model, year)
    {
        Number = number;
        Direction = direction;
        WagonCapacities = wagonCapacities;
    }

    public Train(Train mold) : base(mold)
    {
        Number = mold.Number;
        Direction = mold.Direction;
        WagonCapacities = CopyArray(mold.WagonCapacities);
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

    public override void Show()
    {
        Console.WriteLine($"Train: {GetTrainInfo()}");
    }

    public new void Print()
    {
        Console.WriteLine($"Train: {GetTrainInfo()}");
    }

    public override void Init()
    {
        base.Init();
        ConsoleInput.ReadInt($"Number ({MinNumber}-{MaxNumber}): ", value => Number = value);
        ConsoleInput.ReadString("Direction: ", value => Direction = value);
        var wagonCount = 0;
        ConsoleInput.ReadInt($"Wagon count (1-{MaxWagons}): ", value => wagonCount = CheckRange(value, 1, MaxWagons, "Wagon count"));
        var capacities = new int[wagonCount];
        for (var i = 0; i < wagonCount; i++)
        {
            var wagon = i;
            ConsoleInput.ReadInt($"Seats in wagon {wagon + 1}: ", value => capacities[wagon] = CheckWagonCapacity(value));
        }
        WagonCapacities = capacities;
    }

    public override void RandomInit()
    {
        base.RandomInit();
        SetRandomName(trainBrands, trainModels);
        Number = random.Next(MinNumber, MaxNumber + 1);
        Direction = directions[random.Next(directions.Length)];
        var capacities = new int[random.Next(1, 9)];
        for (var i = 0; i < capacities.Length; i++)
            capacities[i] = random.Next(30, 81);
        WagonCapacities = capacities;
    }

    public override bool Equals(object? obj)
    {
        if (!base.Equals(obj) || obj is not Train other)
            return false;
        if (Number != other.Number || Direction != other.Direction)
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
        return HashCode.Combine(base.GetHashCode(), Number, Direction, WagonCapacities.Length);
    }

    public override object Clone()
    {
        return new Train(this);
    }

    protected string GetTrainInfo()
    {
        return $"{Brand} {Model}, {Year}, No {Number} {Direction}, "
            + $"wagons: {string.Join(" ", WagonCapacities)} ({GetSeatCount()} seats)";
    }

    protected static int[] CopyArray(int[] source)
    {
        var copy = new int[source.Length];
        for (var i = 0; i < source.Length; i++)
            copy[i] = source[i];
        return copy;
    }

    private static int CheckWagonCapacity(int value)
    {
        return CheckRange(value, MinWagonCapacity, MaxWagonCapacity, "Wagon capacity");
    }
}
