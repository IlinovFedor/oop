using Transport;

namespace Tests;

public class VehicleTests
{
    private static Vehicle CreateVehicle()
    {
        return new Vehicle("Bord", "Model B", 2015);
    }

    [Fact]
    public void Constructors_SetFields()
    {
        var empty = new Vehicle();
        var vehicle = CreateVehicle();
        var copy = new Vehicle(vehicle);

        Assert.Equal("Ford", empty.Brand);
        Assert.Equal("Model T", empty.Model);
        Assert.Equal(Vehicle.MinYear, empty.Year);
        Assert.Equal("Bord", vehicle.Brand);
        Assert.Equal("Model B", vehicle.Model);
        Assert.Equal(2015, vehicle.Year);
        Assert.Equal(vehicle, copy);
        Assert.NotSame(vehicle, copy);
    }

    [Fact]
    public void Year_OnBoundaries_IsSet()
    {
        var vehicle = new Vehicle();

        vehicle.Year = Vehicle.MinYear;
        Assert.Equal(Vehicle.MinYear, vehicle.Year);
        vehicle.Year = Vehicle.MaxYear;
        Assert.Equal(Vehicle.MaxYear, vehicle.Year);
    }

    [Fact]
    public void Year_OutOfRange_Throws()
    {
        var vehicle = new Vehicle();

        Assert.Throws<ArgumentException>(() => vehicle.Year = Vehicle.MinYear - 1);
        Assert.Throws<ArgumentException>(() => vehicle.Year = Vehicle.MaxYear + 1);
    }

    [Fact]
    public void BrandAndModel_Empty_Throw()
    {
        var vehicle = new Vehicle();

        Assert.Throws<ArgumentException>(() => vehicle.Brand = "");
        Assert.Throws<ArgumentException>(() => vehicle.Model = "");
        Assert.Throws<ArgumentException>(() => vehicle.Brand = "   ");
        Assert.Throws<ArgumentException>(() => vehicle.Model = "   ");
    }

    [Fact]
    public void Equals_ComparesTypeAndEveryField()
    {
        var vehicle = CreateVehicle();

        Assert.True(vehicle.Equals(CreateVehicle()));
        Assert.False(vehicle.Equals(new Vehicle("Cord", "Model B", 2015)));
        Assert.False(vehicle.Equals(new Vehicle("Bord", "Model C", 2015)));
        Assert.False(vehicle.Equals(new Vehicle("Bord", "Model B", 2016)));
        Assert.False(vehicle.Equals(null));
        Assert.False(vehicle.Equals(new Car("Bord", "Model B", 2015, Car.MinCapacity)));
    }

    [Fact]
    public void CompareTo_ComparesBrandModelYear()
    {
        var vehicle = CreateVehicle();

        Assert.True(vehicle.CompareTo(new Vehicle("Cord", "Model A", 2000)) < 0);
        Assert.True(vehicle.CompareTo(new Vehicle("Bord", "Model A", 2020)) > 0);
        Assert.True(vehicle.CompareTo(new Vehicle("Bord", "Model B", 2020)) < 0);
        Assert.True(vehicle.CompareTo(new Vehicle("Bord", "Model B", 2010)) > 0);
        Assert.Equal(0, vehicle.CompareTo(new Car("Bord", "Model B", 2015, Car.MinCapacity)));
        Assert.True(vehicle.CompareTo(null) > 0);
        Assert.Throws<ArgumentException>(() => vehicle.CompareTo("Bord"));
    }

    [Fact]
    public void CloneAndShallowCopy_ReturnEqualNewObjects()
    {
        var vehicle = CreateVehicle();

        var clone = vehicle.Clone();
        var shallow = vehicle.ShallowCopy();

        Assert.IsType<Vehicle>(clone);
        Assert.Equal(vehicle, clone);
        Assert.NotSame(vehicle, clone);
        Assert.Equal(vehicle, shallow);
        Assert.NotSame(vehicle, shallow);
    }

    [Fact]
    public void GetHashCode_CopyIsFoundAsKey()
    {
        var vehicle = CreateVehicle();
        var copy = new Vehicle(vehicle);
        var dictionary = new Dictionary<Vehicle, int>();

        dictionary.Add(vehicle, 1);

        Assert.Equal(vehicle.GetHashCode(), copy.GetHashCode());
        Assert.True(dictionary.ContainsKey(copy));
    }

    [Fact]
    public void ToString_ReturnsDescription()
    {
        Assert.Equal("Vehicle: Bord Model B, 2015", CreateVehicle().ToString());
    }
}
