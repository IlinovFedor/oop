using ConsoleUtils;

namespace Transport;

public class Car : Vehicle
{
    public const int MinCapacity = 1;
    public const int MaxCapacity = 9;

    private int capacity;

    public int Capacity
    {
        get => capacity;
        set => capacity = CheckRange(value, MinCapacity, MaxCapacity, "Capacity");
    }

    public Car()
    {
        Capacity = MinCapacity;
    }

    public Car(string brand, string model, int year, int capacity) : base(brand, model, year)
    {
        Capacity = capacity;
    }

    public Car(Car v) : base(v)
    {
        Capacity = v.Capacity;
    }

    public Vehicle BaseVehicle
    {
        get => new Vehicle(Brand, Model, Year);
    }

    public override void ShowVirtual()
    {
        Console.WriteLine($"Car: {Brand} {Model}, {Year}, {Capacity} seats");
    }

    public new void ShowNonVirtual()
    {
        Console.WriteLine($"Car: {Brand} {Model}, {Year}, {Capacity} seats");
    }

    public override void Init()
    {
        base.Init();
        Capacity = ConsoleInput.ReadInt("Capacity", MinCapacity, MaxCapacity);
    }

    public override void RandomInit()
    {
        base.RandomInit();
        Capacity = random.Next(MinCapacity, MaxCapacity + 1);
    }

    public override bool Equals(object? obj)
    {
        return base.Equals(obj) && obj is Car other && Capacity == other.Capacity;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), Capacity);
    }

    public override string ToString()
    {
        return $"Car: {Brand} {Model}, {Year}, {Capacity} seats";
    }

    public override object Clone()
    {
        return new Car(this);
    }
}
