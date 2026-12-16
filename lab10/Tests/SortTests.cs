using Transport;

namespace Tests;

public class SortTests
{
    [Fact]
    public void ArraySort_UsesIComparableByBrandModelYear()
    {
        Vehicle[] vehicles =
        [
            new Vehicle("Tord", "Model H", 2010),
            new Car("Lord", "Model V", 2020, 5),
            new Vehicle("Lord", "Model N", 2000),
            new Express("Sord", "Model S", 2009, TestData.Wagons(TestData.MiddleWagonCapacity), 250),
            new Vehicle("Lord", "Model V", 2015),
        ];

        Array.Sort(vehicles);

        Assert.Equal(["Model N", "Model V", "Model V", "Model S", "Model H"], vehicles.Select(vehicle => vehicle.Model));
        Assert.Equal(2015, vehicles[1].Year);
        Assert.Equal(2020, vehicles[2].Year);
    }

    [Fact]
    public void ArraySort_WithYearComparer_SortsByYear()
    {
        Vehicle[] vehicles =
        [
            new Express("Sord", "Model S", 2009, TestData.Wagons(TestData.MiddleWagonCapacity), 250),
            new Vehicle("Kord", "Model K", 2010),
            new Car("Lord", "Model V", 2020, 5),
            new Train("Tord", "Model E", 2005, TestData.Wagons(TestData.MiddleWagonCapacity)),
        ];

        Array.Sort(vehicles, new YearComparer());

        Assert.Equal([2005, 2009, 2010, 2020], vehicles.Select(vehicle => vehicle.Year));
    }
}
