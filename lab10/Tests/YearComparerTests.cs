using Transport;

namespace Tests;

public class YearComparerTests
{
    private readonly YearComparer comparer = new();

    [Fact]
    public void Compare_ByYear()
    {
        var car = new Car("Bord", "Model B", 2015, 5);

        Assert.True(comparer.Compare(car, new Vehicle("Cord", "Model C", 2010)) > 0);
        Assert.Equal(0, comparer.Compare(car, new Vehicle("Cord", "Model C", 2015)));
        Assert.True(comparer.Compare(car, new Vehicle("Cord", "Model C", 2020)) < 0);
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
