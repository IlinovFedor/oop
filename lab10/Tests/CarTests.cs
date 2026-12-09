using Transport;

namespace Tests;

public class CarTests
{
    private static Car CreateCar()
    {
        return new Car("Lada", "Vesta", 2020, "A123BC", 5);
    }

    [Fact]
    public void Constructors_SetFields()
    {
        var empty = new Car();
        var car = CreateCar();
        var copy = new Car(car);

        Assert.Equal("A000AA", empty.Plate);
        Assert.Equal(Car.MinCapacity, empty.Capacity);
        Assert.Equal("A123BC", car.Plate);
        Assert.Equal(5, car.Capacity);
        Assert.Equal(car, copy);
        Assert.NotSame(car, copy);
    }

    [Theory]
    [InlineData("A123BC")]
    [InlineData("М777ОР")]
    public void Plate_Valid_IsSet(string plate)
    {
        var car = new Car();

        car.Plate = plate;

        Assert.Equal(plate, car.Plate);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("A123B")]
    [InlineData("A123BCD")]
    [InlineData("1123BC")]
    [InlineData("AB23BC")]
    [InlineData("A12CBC")]
    [InlineData("A1234C")]
    [InlineData("A123B4")]
    public void Plate_Invalid_Throws(string? plate)
    {
        var car = new Car();

        Assert.Throws<ArgumentException>(() => car.Plate = plate!);
    }

    [Fact]
    public void Capacity_ChecksBoundaries()
    {
        var car = new Car();

        car.Capacity = Car.MaxCapacity;

        Assert.Equal(Car.MaxCapacity, car.Capacity);
        Assert.Throws<ArgumentException>(() => car.Capacity = Car.MinCapacity - 1);
        Assert.Throws<ArgumentException>(() => car.Capacity = Car.MaxCapacity + 1);
    }

    [Fact]
    public void Equals_ComparesCarFields()
    {
        var car = CreateCar();

        Assert.True(car.Equals(CreateCar()));
        Assert.False(car.Equals(new Car("Lada", "Vesta", 2020, "B123BC", 5)));
        Assert.False(car.Equals(new Car("Lada", "Vesta", 2020, "A123BC", 4)));
        Assert.False(car.Equals(new Car("Lada", "Vesta", 2019, "A123BC", 5)));
        Assert.Equal(car.GetHashCode(), CreateCar().GetHashCode());
    }

    [Fact]
    public void Clone_ReturnsEqualCar()
    {
        var car = CreateCar();

        var clone = Assert.IsType<Car>(car.Clone());

        Assert.Equal(car, clone);
        Assert.NotSame(car, clone);
    }

    [Fact]
    public void Print_HidesVehiclePrint()
    {
        var car = CreateCar();

        Assert.Equal("Car: Lada Vesta, 2020, plate A123BC, 5 seats", TestConsole.Run(car.Print));
    }

    [Fact]
    public void RandomInit_SetsValidValues()
    {
        var car = new Car();

        car.RandomInit();

        Assert.Equal(6, car.Plate.Length);
        Assert.InRange(car.Capacity, Car.MinCapacity, Car.MaxCapacity);
    }

    [Fact]
    public void Init_ReadsVehicleAndCarFields()
    {
        var car = new Car();

        TestConsole.Run(car.Init, "Lada", "Vesta", "2020", "123", "A123BC", "0", "5");

        Assert.Equal(CreateCar(), car);
    }
}
