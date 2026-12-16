using Transport;

namespace Tests;

public class CarTests
{
    private static Car CreateCar()
    {
        return new Car("Bord", "Model B", 2015, 5);
    }

    [Fact]
    public void Constructors_SetFields()
    {
        var empty = new Car();
        var car = CreateCar();
        var copy = new Car(car);

        Assert.Equal(Car.MinCapacity, empty.Capacity);
        Assert.Equal(5, car.Capacity);
        Assert.Equal(car, copy);
    }

    [Fact]
    public void Capacity_ChecksBoundaries()
    {
        var car = new Car();

        car.Capacity = Car.MinCapacity;
        Assert.Equal(Car.MinCapacity, car.Capacity);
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
        Assert.False(car.Equals(new Car("Bord", "Model B", 2015, 4)));
        Assert.False(car.Equals(new Car("Bord", "Model B", 2014, 5)));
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
    public void GetHashCode_DependsOnCapacity()
    {
        var car = CreateCar();

        Assert.Equal(car.GetHashCode(), CreateCar().GetHashCode());
        Assert.NotEqual(car.GetHashCode(), new Car("Bord", "Model B", 2015, 4).GetHashCode());
    }

    [Fact]
    public void BaseVehicle_ReturnsVehicleWithCarFields()
    {
        var baseVehicle = CreateCar().BaseVehicle;

        Assert.IsType<Vehicle>(baseVehicle);
        Assert.Equal(new Vehicle("Bord", "Model B", 2015), baseVehicle);
    }

    [Fact]
    public void ToString_ReturnsDescription()
    {
        Assert.Equal("Car: Bord Model B, 2015, 5 seats", CreateCar().ToString());
    }
}
