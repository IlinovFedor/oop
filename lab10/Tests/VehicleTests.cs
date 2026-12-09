using Transport;

namespace Tests;

public class VehicleTests
{
    [Fact]
    public void Constructors_SetFields()
    {
        var empty = new Vehicle();
        var vehicle = new Vehicle("KAMAZ", "5490", 2015);
        var copy = new Vehicle(vehicle);

        Assert.Equal("Unknown", empty.Brand);
        Assert.Equal(Vehicle.MaxYear, empty.Year);
        Assert.Equal("KAMAZ", vehicle.Brand);
        Assert.Equal("5490", vehicle.Model);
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

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void BrandAndModel_Empty_Throw(string value)
    {
        var vehicle = new Vehicle();

        Assert.Throws<ArgumentException>(() => vehicle.Brand = value);
        Assert.Throws<ArgumentException>(() => vehicle.Model = value);
    }

    [Fact]
    public void Equals_ComparesTypeAndEveryField()
    {
        var vehicle = new Vehicle("KAMAZ", "5490", 2015);

        Assert.True(vehicle.Equals(new Vehicle("KAMAZ", "5490", 2015)));
        Assert.False(vehicle.Equals(new Vehicle("MAZ", "5490", 2015)));
        Assert.False(vehicle.Equals(new Vehicle("KAMAZ", "206", 2015)));
        Assert.False(vehicle.Equals(new Vehicle("KAMAZ", "5490", 2016)));
        Assert.False(vehicle.Equals(null));
        Assert.False(vehicle.Equals(new Car("KAMAZ", "5490", 2015, "A123BC", 2)));
    }

    [Fact]
    public void GetHashCode_OfEqualVehicles_IsEqual()
    {
        Assert.Equal(new Vehicle("KAMAZ", "5490", 2015).GetHashCode(), new Vehicle("KAMAZ", "5490", 2015).GetHashCode());
    }

    [Fact]
    public void CompareTo_ComparesYears()
    {
        var vehicle = new Vehicle("KAMAZ", "5490", 2015);

        Assert.True(vehicle.CompareTo(new Vehicle("MAZ", "206", 2010)) > 0);
        Assert.Equal(0, vehicle.CompareTo(new Car("Lada", "Vesta", 2015, "A123BC", 5)));
        Assert.True(vehicle.CompareTo(new Vehicle("MAZ", "206", 2020)) < 0);
        Assert.True(vehicle.CompareTo(null) > 0);
        Assert.Throws<ArgumentException>(() => vehicle.CompareTo("KAMAZ"));
    }

    [Fact]
    public void CloneAndShallowCopy_ReturnEqualNewObjects()
    {
        var vehicle = new Vehicle("KAMAZ", "5490", 2015);

        var clone = vehicle.Clone();
        var shallow = vehicle.ShallowCopy();

        Assert.IsType<Vehicle>(clone);
        Assert.Equal(vehicle, clone);
        Assert.NotSame(vehicle, clone);
        Assert.Equal(vehicle, shallow);
        Assert.NotSame(vehicle, shallow);
    }

    [Fact]
    public void ShowIsVirtual_PrintIsNot()
    {
        var vehicle = new Vehicle("KAMAZ", "5490", 2015);
        Vehicle car = new Car("Lada", "Vesta", 2020, "A123BC", 5);

        Assert.Equal("Vehicle: KAMAZ 5490, 2015", TestConsole.Run(vehicle.Show));
        var shown = TestConsole.Run(car.Show);
        var printed = TestConsole.Run(car.Print);

        Assert.Equal("Car: Lada Vesta, 2020, plate A123BC, 5 seats", shown);
        Assert.Equal("Vehicle: Lada Vesta, 2020", printed);
    }

    [Fact]
    public void RandomInit_SetsValidValues()
    {
        var vehicle = new Vehicle();

        vehicle.RandomInit();

        Assert.False(string.IsNullOrWhiteSpace(vehicle.Brand));
        Assert.InRange(vehicle.Year, Vehicle.MinYear, Vehicle.MaxYear);
    }

    [Fact]
    public void Init_RepeatsUntilInputIsValid()
    {
        var vehicle = new Vehicle();

        TestConsole.Run(vehicle.Init, "", "KAMAZ", "5490", "year", "1800", "2015");

        Assert.Equal(new Vehicle("KAMAZ", "5490", 2015), vehicle);
    }
}
