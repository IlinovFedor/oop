using Transport;

namespace Tests;

public class VehicleQueriesTests
{
    private static Vehicle[] CreateVehicles()
    {
        return
        [
            new Vehicle("Aord", "Model A", 2010),
            new Car("Bord", "Model B", 2020, 5),
            new Car("Cord", "Model C", 2015, 4),
            new Car("Dord", "Model D", 2010, 2),
            new Train("Eord", "Model E", 2018, TestData.Wagons(TestData.MiddleWagonCapacity)),
            new Express("Ford", "Model F", 2009, TestData.Wagons(Train.MinWagonCapacity), Express.MinSpeedLimit),
            new Express("Gord", "Model G", 2015, TestData.Wagons(TestData.MiddleWagonCapacity, TestData.MiddleWagons), 250),
            new Express("Hord", "Model H", 2019, TestData.Wagons(Train.MaxWagonCapacity, Train.MaxWagons), Express.MaxSpeedLimit),
        ];
    }

    [Fact]
    public void CountByType_CountsOnlyExactType()
    {
        var vehicles = CreateVehicles();

        Assert.Equal(0, VehicleQueries.CountByType([], typeof(Car)));
        Assert.Equal(1, VehicleQueries.CountByType([new Car()], typeof(Car)));
        Assert.Equal(1, VehicleQueries.CountByType(vehicles, typeof(Vehicle)));
        Assert.Equal(1, VehicleQueries.CountByType(vehicles, typeof(Train)));
        Assert.Equal(3, VehicleQueries.CountByType(vehicles, typeof(Car)));
        Assert.Equal(0, VehicleQueries.CountByType(vehicles, typeof(Driver)));
    }

    [Fact]
    public void GetExpressSeatCount_SumsOnlyExpresses()
    {
        Vehicle[] onlyTrain = [new Train()];

        Assert.Equal(0, VehicleQueries.GetExpressSeatCount([]));
        Assert.Equal(0, VehicleQueries.GetExpressSeatCount(onlyTrain));
        Assert.Equal(1998, VehicleQueries.GetExpressSeatCount(CreateVehicles()));
    }

    [Fact]
    public void GetCarsWithMinCapacity_ReturnsCarsWithEnoughSeats()
    {
        var vehicles = CreateVehicles();

        Assert.Empty(VehicleQueries.GetCarsWithMinCapacity([], Car.MinCapacity));
        Assert.Equal(["Model B"], VehicleQueries.GetCarsWithMinCapacity([new Car("Bord", "Model B", 2020, 5)], 5).Select(car => car.Model));
        Assert.Equal(["Model B", "Model C", "Model D"], VehicleQueries.GetCarsWithMinCapacity(vehicles, Car.MinCapacity).Select(car => car.Model));
        Assert.Equal(["Model B"], VehicleQueries.GetCarsWithMinCapacity(vehicles, 5).Select(car => car.Model));
        Assert.Empty(VehicleQueries.GetCarsWithMinCapacity(vehicles, Car.MaxCapacity));
    }

    [Fact]
    public void BinarySearch_FindsLikeArrayBinarySearch()
    {
        var comparer = new YearComparer();
        var vehicles = CreateVehicles();
        Array.Sort(vehicles, comparer);

        Assert.Equal(-1, VehicleQueries.BinarySearch([], vehicles[0], comparer));
        foreach (var vehicle in vehicles)
        {
            var index = VehicleQueries.BinarySearch(vehicles, vehicle, comparer);
            Assert.Equal(Array.BinarySearch(vehicles, vehicle, comparer), index);
            Assert.Equal(vehicle.Year, vehicles[index].Year);
        }
        Assert.Equal(-1, VehicleQueries.BinarySearch(vehicles, new Vehicle("Zord", "Model Z", Vehicle.MinYear), comparer));
        Assert.Equal(-1, VehicleQueries.BinarySearch(vehicles, new Vehicle("Zord", "Model Z", 2011), comparer));
        Assert.Equal(-1, VehicleQueries.BinarySearch(vehicles, new Vehicle("Zord", "Model Z", Vehicle.MaxYear), comparer));
    }
}
