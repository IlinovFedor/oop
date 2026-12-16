using Transport;

namespace Tests;

public class TrainTests
{
    private static Train CreateTrain()
    {
        return new Train("Bord", "Model B", 2015, [40, 42, 44, 46, 48, 50, 52, 54]);
    }

    [Fact]
    public void Constructors_SetFields()
    {
        var empty = new Train();
        var train = CreateTrain();

        Assert.Equal(TestData.Wagons(Train.MinWagonCapacity), empty.WagonCapacities);
        Assert.Equal([40, 42, 44, 46, 48, 50, 52, 54], train.WagonCapacities);
    }

    [Fact]
    public void CopyConstructor_CopiesWagonsArray()
    {
        var train = CreateTrain();

        var copy = new Train(train);

        Assert.Equal(train, copy);
        Assert.NotSame(train.WagonCapacities, copy.WagonCapacities);
    }

    [Fact]
    public void GetHashCode_DependsOnWagons()
    {
        var train = CreateTrain();

        Assert.Equal(train.GetHashCode(), new Train(train).GetHashCode());
        Assert.NotEqual(train.GetHashCode(), new Train("Bord", "Model B", 2015, TestData.Wagons()).GetHashCode());
    }

    [Fact]
    public void WagonCapacities_Invalid_Throw()
    {
        var train = new Train();
        var capacity = TestData.MiddleWagonCapacity;

        Assert.Throws<ArgumentException>(() => train.WagonCapacities = null!);
        Assert.Throws<ArgumentException>(() => train.WagonCapacities = TestData.Wagons(capacity, Train.MinWagons - 1));
        Assert.Throws<ArgumentException>(() => train.WagonCapacities = TestData.Wagons(capacity, Train.MaxWagons + 1));
        Assert.Throws<ArgumentException>(() => train.WagonCapacities = TestData.Wagons(Train.MinWagonCapacity - 1));
        Assert.Throws<ArgumentException>(() => train.WagonCapacities = TestData.Wagons(Train.MaxWagonCapacity + 1));
    }

    [Fact]
    public void WagonCapacities_Boundaries_AreAccepted()
    {
        var train = new Train();

        train.WagonCapacities = TestData.Wagons();
        Assert.Equal(Train.MinWagons, train.WagonCapacities.Length);

        train.WagonCapacities = TestData.Wagons(TestData.MiddleWagonCapacity, TestData.MiddleWagons);
        Assert.Equal(TestData.MiddleWagons, train.WagonCapacities.Length);

        train.WagonCapacities = TestData.Wagons(Train.MaxWagonCapacity, Train.MaxWagons);
        Assert.Equal(Train.MaxWagons, train.WagonCapacities.Length);
    }

    [Fact]
    public void GetSeatCount_SumsWagons()
    {
        var middle = new Train("Bord", "Model B", 2015, TestData.Wagons(TestData.MiddleWagonCapacity, TestData.MiddleWagons));
        var max = new Train("Bord", "Model B", 2015, TestData.Wagons(Train.MaxWagonCapacity, Train.MaxWagons));

        Assert.Equal(376, CreateTrain().GetSeatCount());
        Assert.Equal(630, middle.GetSeatCount());
        Assert.Equal(1080, max.GetSeatCount());
    }

    [Fact]
    public void SetWagonCapacity_ChangesOneWagon()
    {
        var train = CreateTrain();
        var last = train.WagonCapacities.Length - 1;

        train.SetWagonCapacity(0, Train.MinWagonCapacity);
        train.SetWagonCapacity(last / 2, Train.MinWagonCapacity);
        train.SetWagonCapacity(last, Train.MinWagonCapacity);

        Assert.Equal([36, 42, 44, 36, 48, 50, 52, 36], train.WagonCapacities);
        Assert.Throws<ArgumentException>(() => train.SetWagonCapacity(-1, Train.MinWagonCapacity));
        Assert.Throws<ArgumentException>(() => train.SetWagonCapacity(last + 1, Train.MinWagonCapacity));
        Assert.Throws<ArgumentException>(() => train.SetWagonCapacity(0, Train.MinWagonCapacity - 1));
        Assert.Throws<ArgumentException>(() => train.SetWagonCapacity(0, Train.MaxWagonCapacity + 1));
    }

    [Fact]
    public void Equals_ComparesTrainFields()
    {
        var train = CreateTrain();

        Assert.True(train.Equals(CreateTrain()));
        Assert.False(train.Equals(new Train("Bord", "Model B", 2016, [40, 42, 44, 46, 48, 50, 52, 54])));
        Assert.False(train.Equals(new Train("Bord", "Model B", 2015, [40, 42, 44, 46, 48, 50, 52, 54, 54])));
        Assert.False(train.Equals(new Train("Bord", "Model B", 2015, [41, 42, 44, 46, 48, 50, 52, 54])));
        Assert.False(train.Equals(new Train("Bord", "Model B", 2015, [40, 42, 44, 47, 48, 50, 52, 54])));
        Assert.False(train.Equals(new Train("Bord", "Model B", 2015, [40, 42, 44, 46, 48, 50, 52, 53])));
    }

    [Fact]
    public void Clone_CopiesWagons_ShallowCopySharesThem()
    {
        var train = CreateTrain();
        var clone = Assert.IsType<Train>(train.Clone());
        var shallow = train.ShallowCopy();

        train.SetWagonCapacity(0, Train.MinWagonCapacity);

        Assert.Equal([40, 42, 44, 46, 48, 50, 52, 54], clone.WagonCapacities);
        Assert.Equal([36, 42, 44, 46, 48, 50, 52, 54], ((Train)shallow).WagonCapacities);
    }

    [Fact]
    public void ToString_ReturnsDescription()
    {
        Assert.Equal(
            "Train: Bord Model B, 2015, wagons: 40 42 44 46 48 50 52 54 (376 seats)",
            CreateTrain().ToString());
    }
}
