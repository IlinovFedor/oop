using Transport;

namespace Tests;

public class SortTests
{
    [Fact]
    public void ArraySort_UsesIComparableByYear()
    {
        Vehicle[] vehicles =
        [
            new Express("Siemens", "Sapsan", 2009, 7, "Moscow - Saint Petersburg", [60], 250),
            new Vehicle("KAMAZ", "5490", 2010),
            new Car("Lada", "Vesta", 2020, "A123BC", 5),
            new Train("TMH", "EP2D", 2005, 7, "Perm - Kazan", [50]),
        ];

        Array.Sort(vehicles);

        Assert.Equal([2005, 2009, 2010, 2020], vehicles.Select(vehicle => vehicle.Year));
    }

    [Fact]
    public void ArraySort_WithBrandComparer_SortsByBrandAndModel()
    {
        Vehicle[] vehicles =
        [
            new Vehicle("Toyota", "Hilux", 2010),
            new Car("Lada", "Vesta", 2020, "A123BC", 5),
            new Vehicle("Lada", "Niva", 2000),
            new Express("Siemens", "Sapsan", 2009, 7, "Moscow - Saint Petersburg", [60], 250),
        ];

        Array.Sort(vehicles, new BrandComparer());

        Assert.Equal(["Niva", "Vesta", "Sapsan", "Hilux"], vehicles.Select(vehicle => vehicle.Model));
    }
}
