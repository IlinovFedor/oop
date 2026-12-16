using ConsoleUtils;

namespace Transport;

public class Express : Train
{
    public const int MinSpeedLimit = 140;
    public const int MaxSpeedLimit = 400;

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

    public Express(string brand, string model, int year, int[] wagonCapacities, int maxSpeed)
        : base(brand, model, year, wagonCapacities)
    {
        MaxSpeed = maxSpeed;
    }

    public Express(Express v) : base(v)
    {
        MaxSpeed = v.MaxSpeed;
    }

    public override void ShowVirtual()
    {
        Console.WriteLine($"Express: {PrintFormatString()}, max speed {MaxSpeed} km/h");
    }

    public new void ShowNonVirtual()
    {
        Console.WriteLine($"Express: {PrintFormatString()}, max speed {MaxSpeed} km/h");
    }

    public override void Init()
    {
        base.Init();
        MaxSpeed = ConsoleInput.ReadInt("Max speed", MinSpeedLimit, MaxSpeedLimit);
    }

    public override void RandomInit()
    {
        base.RandomInit();
        MaxSpeed = random.Next(MinSpeedLimit, MaxSpeedLimit + 1);
    }

    public override bool Equals(object? obj)
    {
        return base.Equals(obj) && obj is Express other && MaxSpeed == other.MaxSpeed;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), MaxSpeed);
    }

    public override string ToString()
    {
        return $"Express: {PrintFormatString()}, max speed {MaxSpeed} km/h";
    }

    public override object Clone()
    {
        return new Express(this);
    }
}
