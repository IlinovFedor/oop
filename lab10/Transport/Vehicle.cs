namespace Transport;

public class Vehicle : IInit, IComparable, ICloneable
{
    public const int MinYear = 1886;
    public static readonly int MaxYear = DateTime.Today.Year;

    protected static readonly Random random = new();

    private static readonly string[] randomBrands = ["KAMAZ", "LiAZ", "Volvo", "MAZ"];
    private static readonly string[] randomModels = ["5490", "5292", "FH16", "206"];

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
        Brand = "Unknown";
        Model = "Unknown";
        Year = MaxYear;
    }

    public Vehicle(string brand, string model, int year)
    {
        Brand = brand;
        Model = model;
        Year = year;
    }

    public Vehicle(Vehicle mold)
    {
        Brand = mold.Brand;
        Model = mold.Model;
        Year = mold.Year;
    }

    public virtual void Show()
    {
        Console.WriteLine($"Vehicle: {Brand} {Model}, {Year}");
    }

    public void Print()
    {
        Console.WriteLine($"Vehicle: {Brand} {Model}, {Year}");
    }

    public virtual void Init()
    {
        ConsoleInput.ReadString("Brand: ", value => Brand = value);
        ConsoleInput.ReadString("Model: ", value => Model = value);
        ConsoleInput.ReadInt($"Year ({MinYear}-{MaxYear}): ", value => Year = value);
    }

    public virtual void RandomInit()
    {
        SetRandomName(randomBrands, randomModels);
        Year = random.Next(1990, MaxYear + 1);
    }

    public override bool Equals(object? obj)
    {
        if (obj == null || obj.GetType() != GetType())
            return false;
        var other = (Vehicle)obj;
        return Brand == other.Brand && Model == other.Model && Year == other.Year;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Brand, Model, Year);
    }

    public int CompareTo(object? obj)
    {
        if (obj == null)
            return 1;
        if (obj is not Vehicle other)
            throw new ArgumentException("Object is not a Vehicle");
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

    protected void SetRandomName(string[] brands, string[] models)
    {
        var index = random.Next(brands.Length);
        Brand = brands[index];
        Model = models[index];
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
