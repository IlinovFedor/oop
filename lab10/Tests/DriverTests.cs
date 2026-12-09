using Transport;

namespace Tests;

public class DriverTests
{
    [Fact]
    public void Constructors_SetFields()
    {
        var empty = new Driver();
        var driver = new Driver("Petrov", "Ivan", "Sergeevich");

        Assert.Equal("Unknown", empty.LastName);
        Assert.Equal("Petrov", driver.LastName);
        Assert.Equal("Ivan", driver.FirstName);
        Assert.Equal("Sergeevich", driver.Patronymic);
    }

    [Fact]
    public void Properties_Empty_Throw()
    {
        var driver = new Driver();

        Assert.Throws<ArgumentException>(() => driver.LastName = " ");
        Assert.Throws<ArgumentException>(() => driver.FirstName = "");
        Assert.Throws<ArgumentException>(() => driver.Patronymic = "");
    }

    [Fact]
    public void Show_WritesFullName()
    {
        var driver = new Driver("Petrov", "Ivan", "Sergeevich");

        Assert.Equal("Driver: Petrov Ivan Sergeevich", TestConsole.Run(driver.Show));
    }

    [Fact]
    public void IInitMethods_FillDriver()
    {
        var driver = new Driver();

        driver.RandomInit();
        Assert.NotEqual("Unknown", driver.LastName);

        TestConsole.Run(driver.Init, "Petrov", "", "Ivan", "Sergeevich");
        Assert.Equal("Petrov", driver.LastName);
        Assert.Equal("Ivan", driver.FirstName);
        Assert.Equal("Sergeevich", driver.Patronymic);
    }
}
