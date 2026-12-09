using Transport;

namespace Tests;

public class ExpressTests
{
    private static Express CreateExpress()
    {
        return new Express("Siemens", "Sapsan", 2009, 752, "Moscow - Saint Petersburg", [60, 60], 250);
    }

    [Fact]
    public void Constructors_SetFields()
    {
        var express = CreateExpress();
        var copy = new Express(express);

        Assert.Equal(Express.MinSpeedLimit, new Express().MaxSpeed);
        Assert.Equal(250, express.MaxSpeed);
        Assert.Equal(752, express.Number);
        Assert.Equal(express, copy);
        Assert.NotSame(express.WagonCapacities, copy.WagonCapacities);
    }

    [Fact]
    public void MaxSpeed_ChecksBoundaries()
    {
        var express = new Express();

        express.MaxSpeed = Express.MaxSpeedLimit;

        Assert.Equal(Express.MaxSpeedLimit, express.MaxSpeed);
        Assert.Throws<ArgumentException>(() => express.MaxSpeed = Express.MinSpeedLimit - 1);
        Assert.Throws<ArgumentException>(() => express.MaxSpeed = Express.MaxSpeedLimit + 1);
    }

    [Fact]
    public void Equals_ComparesSpeedAndType()
    {
        var express = CreateExpress();
        var train = new Train("Siemens", "Sapsan", 2009, 752, "Moscow - Saint Petersburg", [60, 60]);

        Assert.True(express.Equals(CreateExpress()));
        Assert.False(express.Equals(new Express("Siemens", "Sapsan", 2009, 752, "Moscow - Saint Petersburg", [60, 60], 251)));
        Assert.False(express.Equals(new Express("Siemens", "Sapsan", 2009, 752, "Moscow - Saint Petersburg", [60, 61], 250)));
        Assert.False(express.Equals(train));
        Assert.False(train.Equals(express));
        Assert.Equal(express.GetHashCode(), CreateExpress().GetHashCode());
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
    public void ShowAndPrint_WriteExpressInfo()
    {
        var express = CreateExpress();
        const string expected = "Express: Siemens Sapsan, 2009, No 752 Moscow - Saint Petersburg, "
            + "wagons: 60 60 (120 seats), max speed 250 km/h";

        Assert.Equal(expected, TestConsole.Run(express.Show));
        Assert.Equal(expected, TestConsole.Run(express.Print));
    }

    [Fact]
    public void RandomInit_SetsValidValues()
    {
        var express = new Express();

        express.RandomInit();

        Assert.InRange(express.MaxSpeed, Express.MinSpeedLimit, Express.MaxSpeedLimit);
    }

    [Fact]
    public void Init_ReadsMaxSpeed()
    {
        var express = new Express();

        TestConsole.Run(express.Init,
            "Siemens", "Sapsan", "2009", "752", "Moscow - Saint Petersburg", "2", "60", "60", "500", "250");

        Assert.Equal(CreateExpress(), express);
    }
}
