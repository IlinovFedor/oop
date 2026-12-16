using Transport;

namespace Tests;

public class DriverTests
{
    [Fact]
    public void Constructors_SetFields()
    {
        var empty = new Driver();
        var driver = new Driver("Petrov", "Ivan");

        Assert.Equal("Ivanov", empty.LastName);
        Assert.Equal("Petrov", driver.LastName);
        Assert.Equal("Ivan", driver.FirstName);
    }

    [Fact]
    public void Properties_Empty_Throw()
    {
        var driver = new Driver();

        Assert.Throws<ArgumentException>(() => driver.LastName = " ");
        Assert.Throws<ArgumentException>(() => driver.FirstName = "");
    }
}
