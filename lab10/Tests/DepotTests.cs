using Transport;

namespace Tests;

public class DepotTests
{
    private static Vehicle[] CreateVehicles()
    {
        return
        [
            new Vehicle("KAMAZ", "5490", 2010),
            new Car("Lada", "Vesta", 2020, "A123BC", 5),
            new Car("Toyota", "Camry", 2015, "B456EK", 5),
            new Car("Kia", "Rio", 2010, "C789MH", 5),
            new Train("TMH", "EP2D", 2018, 7, "Perm - Kazan", [50, 50]),
            new Express("Siemens", "Sapsan", 2009, 7, "Moscow - Saint Petersburg", [60, 60, 60], 250),
            new Express("Talgo", "Strizh", 2015, 7, "Moscow - Berlin", [40], 200),
            new Express("TMH", "Ivolga", 2019, 9, "Moscow - Tver", [100], 160),
        ];
    }

    [Fact]
    public void CountByType_CountsOnlyExactType()
    {
        var vehicles = CreateVehicles();

        Assert.Equal(0, Depot.CountByType([], typeof(Car)));
        Assert.Equal(1, Depot.CountByType(vehicles, typeof(Vehicle)));
        Assert.Equal(1, Depot.CountByType(vehicles, typeof(Train)));
        Assert.Equal(3, Depot.CountByType(vehicles, typeof(Car)));
        Assert.Equal(0, Depot.CountByType(vehicles, typeof(Driver)));
    }

    [Fact]
    public void GetExpressSeatCount_SumsExpressesWithNumber()
    {
        var vehicles = CreateVehicles();

        Assert.Equal(0, Depot.GetExpressSeatCount([], 7));
        Assert.Equal(0, Depot.GetExpressSeatCount(vehicles, 1));
        Assert.Equal(100, Depot.GetExpressSeatCount(vehicles, 9));
        Assert.Equal(220, Depot.GetExpressSeatCount(vehicles, 7));
    }

    [Fact]
    public void GetCarPlates_ReturnsCarsFromYear()
    {
        var vehicles = CreateVehicles();

        Assert.Empty(Depot.GetCarPlates([], 2000));
        Assert.Empty(Depot.GetCarPlates(vehicles, 2021));
        Assert.Equal(["A123BC"], Depot.GetCarPlates(vehicles, 2020));
        Assert.Equal(["A123BC", "B456EK", "C789MH"], Depot.GetCarPlates(vehicles, 2010));
    }

    [Fact]
    public void BinarySearch_FindsLikeArrayBinarySearch()
    {
        var comparer = new BrandComparer();
        var vehicles = CreateVehicles();
        Array.Sort(vehicles, comparer);

        Assert.Equal(-1, Depot.BinarySearch([], vehicles[0], comparer));
        for (var i = 0; i < vehicles.Length; i++)
        {
            Assert.Equal(i, Depot.BinarySearch(vehicles, vehicles[i], comparer));
            Assert.Equal(i, Array.BinarySearch(vehicles, vehicles[i], comparer));
        }
        Assert.Equal(-1, Depot.BinarySearch(vehicles, new Vehicle("AAA", "A", 2000), comparer));
        Assert.Equal(-1, Depot.BinarySearch(vehicles, new Vehicle("Lada", "Granta", 2000), comparer));
        Assert.Equal(-1, Depot.BinarySearch(vehicles, new Vehicle("ZZZ", "Z", 2000), comparer));
    }
}
