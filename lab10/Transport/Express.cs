namespace Transport;

public class Express : Train
{
    public const int MinSpeedLimit = 140;
    public const int MaxSpeedLimit = 400;

    private static readonly string[] expressBrands = ["Siemens", "Talgo", "TMH"];
    private static readonly string[] expressModels = ["Sapsan", "Strizh", "Ivolga"];

    private int maxSpeed;

    public int MaxSpeed
    {
        get => maxSpeed;
        set => maxSpeed = CheckRange(value, MinSpeedLimit, MaxSpeedLimit, "Max speed");
    }

    public Express()
    {
        MaxSpeed = MinSpeedLimit;
    }

    public Express(string brand, string model, int year, int number, string direction, int[] wagonCapacities, int maxSpeed)
        : base(brand, model, year, number, direction, wagonCapacities)
    {
        MaxSpeed = maxSpeed;
    }

    public Express(Express mold) : base(mold)
    {
        MaxSpeed = mold.MaxSpeed;
    }

    public override void Show()
    {
        Console.WriteLine($"Express: {GetTrainInfo()}, max speed {MaxSpeed} km/h");
    }

    public new void Print()
    {
        Console.WriteLine($"Express: {GetTrainInfo()}, max speed {MaxSpeed} km/h");
    }

    public override void Init()
    {
        base.Init();
        ConsoleInput.ReadInt($"Max speed ({MinSpeedLimit}-{MaxSpeedLimit}): ", value => MaxSpeed = value);
    }

    public override void RandomInit()
    {
        base.RandomInit();
        SetRandomName(expressBrands, expressModels);
        MaxSpeed = random.Next(MinSpeedLimit, 301);
    }

    public override bool Equals(object? obj)
    {
        return base.Equals(obj) && obj is Express other && MaxSpeed == other.MaxSpeed;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), MaxSpeed);
    }

    public override object Clone()
    {
        return new Express(this);
    }
}
