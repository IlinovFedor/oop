using Transport;

namespace Tests;

public class ExpressTests
{
    private static Express CreateExpress()
    {
        return new Express("Bord", "Model B", 2015, TestData.Wagons(TestData.MiddleWagonCapacity), 250);
    }

    [Fact]
    public void Constructors_SetFields()
    {
        var express = CreateExpress();
        var copy = new Express(express);

        Assert.Equal(Express.MinSpeedLimit, new Express().MaxSpeed);
        Assert.Equal(250, express.MaxSpeed);
        Assert.Equal(express, copy);
        Assert.NotSame(express.WagonCapacities, copy.WagonCapacities);
    }

    [Fact]
    public void MaxSpeed_ChecksBoundaries()
    {
        var express = new Express();

        express.MaxSpeed = Express.MinSpeedLimit;
        Assert.Equal(Express.MinSpeedLimit, express.MaxSpeed);
        express.MaxSpeed = Express.MaxSpeedLimit;
        Assert.Equal(Express.MaxSpeedLimit, express.MaxSpeed);

        Assert.Throws<ArgumentException>(() => express.MaxSpeed = Express.MinSpeedLimit - 1);
        Assert.Throws<ArgumentException>(() => express.MaxSpeed = Express.MaxSpeedLimit + 1);
    }

    [Fact]
    public void GetHashCode_DependsOnSpeed()
    {
        var express = CreateExpress();

        Assert.Equal(express.GetHashCode(), CreateExpress().GetHashCode());
        Assert.NotEqual(express.GetHashCode(), new Express("Bord", "Model B", 2015, TestData.Wagons(TestData.MiddleWagonCapacity), 251).GetHashCode());
    }

    [Fact]
    public void Equals_ComparesSpeedAndType()
    {
        var express = CreateExpress();
        var train = new Train("Bord", "Model B", 2015, TestData.Wagons(TestData.MiddleWagonCapacity));

        Assert.True(express.Equals(CreateExpress()));
        Assert.False(express.Equals(new Express("Bord", "Model B", 2015, TestData.Wagons(TestData.MiddleWagonCapacity), 251)));
        Assert.False(express.Equals(new Express("Bord", "Model B", 2015, TestData.Wagons(TestData.MiddleWagonCapacity + 1), 250)));
        Assert.False(express.Equals(train));
        Assert.False(train.Equals(express));
    }

    [Fact]
    public void Clone_ReturnsExpress()
    {
        var express = CreateExpress();

        var clone = Assert.IsType<Express>(express.Clone());

        Assert.Equal(express, clone);
        Assert.NotSame(express, clone);
    }

    [Fact]
    public void ToString_ReturnsDescription()
    {
        Assert.Equal(
            "Express: Bord Model B, 2015, wagons: 45 45 45 45 45 45 45 45 (360 seats), max speed 250 km/h",
            CreateExpress().ToString());
    }
}
