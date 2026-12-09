using Transport;

namespace Tests;

public class BrandComparerTests
{
    private readonly BrandComparer comparer = new();

    [Fact]
    public void Compare_ByBrandThenModel()
    {
        var lada = new Car("Lada", "Vesta", 2020, "A123BC", 5);

        Assert.True(comparer.Compare(lada, new Vehicle("MAZ", "206", 2000)) < 0);
        Assert.True(comparer.Compare(lada, new Vehicle("Lada", "Niva", 2000)) > 0);
        Assert.Equal(0, comparer.Compare(lada, new Vehicle("Lada", "Vesta", 2000)));
    }

    [Fact]
    public void Compare_WithNull()
    {
        var vehicle = new Vehicle();

        Assert.Equal(0, comparer.Compare(null, null));
        Assert.True(comparer.Compare(null, vehicle) < 0);
        Assert.True(comparer.Compare(vehicle, null) > 0);
    }
}
