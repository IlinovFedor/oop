using ConsoleUtils;

namespace Transport;

public class Vehicle : IInit, IComparable, ICloneable
{
    public const int MinYear = 1908;
    public static readonly int MaxYear = DateTime.Today.Year;

    protected static readonly Random random = new();

    private string brand = "";
    private string model = "";
    private int year;

    public string Brand
    {
        get => brand;
        set => brand = CheckText(value, "Brand");
    }

    public string Model
    {
        get => model;
        set => model = CheckText(value, "Model");
    }

    public int Year
    {
        get => year;
        set => year = CheckRange(value, MinYear, MaxYear, "Year");
    }

    public Vehicle()
    {
        Brand = "Ford";
        Model = "Model T";
        Year = MinYear;
    }

    public Vehicle(string brand, string model, int year)
    {
        Brand = brand;
        Model = model;
        Year = year;
    }

    public Vehicle(Vehicle v)
    {
        Brand = v.Brand;
        Model = v.Model;
        Year = v.Year;
    }

    public virtual void ShowVirtual()
    {
        Console.WriteLine($"Vehicle: {Brand} {Model}, {Year}");
    }

    public void ShowNonVirtual()
    {
        Console.WriteLine($"Vehicle: {Brand} {Model}, {Year}");
    }

    public virtual void Init()
    {
        Brand = ConsoleInput.ReadText("Brand: ");
        Model = ConsoleInput.ReadText("Model: ");
        Year = ConsoleInput.ReadInt("Year", MinYear, MaxYear);
    }

    public virtual void RandomInit()
    {
        Brand = $"{GetRandomUpperLetter()}ord";
        Model = $"Model {GetRandomUpperLetter()}";
        Year = random.Next(MinYear, MaxYear + 1);
    }

    public override bool Equals(object? obj)
    {
        if (obj == null || obj.GetType() != GetType())
            return false;
        var v = (Vehicle)obj;
        return Brand == v.Brand && Model == v.Model && Year == v.Year;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Brand, Model, Year);
    }

    public override string ToString()
    {
        return $"Vehicle: {Brand} {Model}, {Year}";
    }

    public int CompareTo(object? obj)
    {
        if (obj == null)
            return 1;
        if (obj is not Vehicle other)
            throw new ArgumentException("Object is not a Vehicle");
        var result = Brand.CompareTo(other.Brand);
        if (result != 0)
            return result;
        result = Model.CompareTo(other.Model);
        if (result != 0)
            return result;
        return Year.CompareTo(other.Year);
    }

    public virtual object Clone()
    {
        return new Vehicle(this);
    }

    public Vehicle ShallowCopy()
    {
        return (Vehicle)MemberwiseClone();
    }

    protected static char GetRandomUpperLetter()
    {
        return (char)('A' + random.Next('Z' - 'A' + 1));
    }

    protected static int CheckRange(int value, int min, int max, string name)
    {
        if (value < min || value > max)
            throw new ArgumentException($"{name} must be from {min} to {max}");
        return value;
    }

    protected static string CheckText(string value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{name} must not be empty");
        return value;
    }
}
