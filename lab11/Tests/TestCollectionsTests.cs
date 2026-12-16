using Collections;
using Transport;

namespace Tests;

public class TestCollectionsTests
{
    private static void AssertSameElements(TestCollections collections)
    {
        Assert.Equal(collections.Cars.Count, collections.CarStrings.Count);
        Assert.Equal(collections.Cars.Count, collections.CarsByVehicle.Count);
        Assert.Equal(collections.Cars.Count, collections.CarsByString.Count);
        for (int i = 0; i < collections.Cars.Count; i++)
        {
            var car = collections.Cars[i];
            Assert.Equal(car.ToString(), collections.CarStrings[i]);
            Assert.Same(car, collections.CarsByVehicle[car.BaseVehicle]);
            Assert.Same(car, collections.CarsByString[car.BaseVehicle.ToString()]);
        }
    }

    [Fact]
    public void Constructor_FillsAllCollectionsWithSameCars()
    {
        var empty = new TestCollections(0);
        var collections = new TestCollections(1000);

        Assert.Empty(empty.Cars);
        AssertSameElements(empty);
        Assert.Equal(1000, collections.Cars.Count);
        AssertSameElements(collections);
    }

    [Fact]
    public void Contains_FindsCopiesNotReferences()
    {
        var collections = new TestCollections(1000);
        var copy = new Car(collections.Cars[500]);
        var absent = new Car("Absent", "Car", Vehicle.MinYear, Car.MinCapacity);

        Assert.Contains(copy, collections.Cars);
        Assert.Contains(copy.ToString(), collections.CarStrings);
        Assert.True(collections.CarsByVehicle.ContainsKey(copy.BaseVehicle));
        Assert.True(collections.CarsByString.ContainsKey(copy.BaseVehicle.ToString()));
        Assert.True(collections.CarsByVehicle.ContainsValue(copy));
        Assert.DoesNotContain(absent, collections.Cars);
        Assert.False(collections.CarsByVehicle.ContainsKey(absent.BaseVehicle));
        Assert.False(collections.CarsByVehicle.ContainsValue(absent));
    }

    [Fact]
    public void Add_AddsToAllCollectionsOnlyNewBase()
    {
        var collections = new TestCollections(0);
        var car = new Car("Aord", "Model A", 2010, 4);

        collections.Add(car);
        collections.Add(new Car("Aord", "Model A", 2010, 5));
        Assert.Single(collections.Cars);
        collections.Add(new Car("Aord", "Model A", 2011, 4));
        Assert.Equal(2, collections.Cars.Count);
        AssertSameElements(collections);
    }

    [Fact]
    public void Remove_RemovesFromAllCollections()
    {
        var collections = new TestCollections(0);
        collections.Add(new Car("Aord", "Model A", 2010, 4));
        collections.Add(new Car("Bord", "Model B", 2010, 4));

        collections.Remove(new Car("Aord", "Model A", 2010, 5));
        Assert.Equal(2, collections.Cars.Count);
        collections.Remove(new Car("Aord", "Model A", 2010, 4));
        Assert.Equal(["Model B"], collections.Cars.Select(car => car.Model));
        AssertSameElements(collections);
    }
}
