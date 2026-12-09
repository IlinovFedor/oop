using Transport;

namespace Tests;

public class TrainTests
{
    private static Train CreateTrain()
    {
        return new Train("Siemens", "Desiro", 2015, 72, "Perm - Moscow", [50, 60, 70]);
    }

    [Fact]
    public void Constructors_SetFields()
    {
        var empty = new Train();
        var train = CreateTrain();

        Assert.Equal(Train.MinNumber, empty.Number);
        Assert.Equal([Train.MinWagonCapacity], empty.WagonCapacities);
        Assert.Equal(72, train.Number);
        Assert.Equal("Perm - Moscow", train.Direction);
        Assert.Equal([50, 60, 70], train.WagonCapacities);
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
    public void NumberAndDirection_Invalid_Throw()
    {
        var train = new Train();

        train.Number = Train.MaxNumber;

        Assert.Equal(Train.MaxNumber, train.Number);
        Assert.Throws<ArgumentException>(() => train.Number = Train.MinNumber - 1);
        Assert.Throws<ArgumentException>(() => train.Number = Train.MaxNumber + 1);
        Assert.Throws<ArgumentException>(() => train.Direction = "");
    }

    [Fact]
    public void WagonCapacities_Invalid_Throw()
    {
        var train = new Train();

        Assert.Throws<ArgumentException>(() => train.WagonCapacities = null!);
        Assert.Throws<ArgumentException>(() => train.WagonCapacities = []);
        Assert.Throws<ArgumentException>(() => train.WagonCapacities = new int[Train.MaxWagons + 1]);
        Assert.Throws<ArgumentException>(() => train.WagonCapacities = [50, Train.MinWagonCapacity - 1]);
        Assert.Throws<ArgumentException>(() => train.WagonCapacities = [50, Train.MaxWagonCapacity + 1]);
    }

    [Fact]
    public void GetSeatCount_SumsWagons()
    {
        Assert.Equal(1, new Train().GetSeatCount());
        Assert.Equal(180, CreateTrain().GetSeatCount());
    }

    [Fact]
    public void SetWagonCapacity_ChangesOneWagon()
    {
        var train = CreateTrain();

        train.SetWagonCapacity(2, 10);

        Assert.Equal([50, 60, 10], train.WagonCapacities);
        Assert.Throws<ArgumentException>(() => train.SetWagonCapacity(-1, 10));
        Assert.Throws<ArgumentException>(() => train.SetWagonCapacity(3, 10));
        Assert.Throws<ArgumentException>(() => train.SetWagonCapacity(0, 0));
    }

    [Fact]
    public void Equals_ComparesTrainFields()
    {
        var train = CreateTrain();

        Assert.True(train.Equals(CreateTrain()));
        Assert.False(train.Equals(new Train("Siemens", "Desiro", 2016, 72, "Perm - Moscow", [50, 60, 70])));
        Assert.False(train.Equals(new Train("Siemens", "Desiro", 2015, 73, "Perm - Moscow", [50, 60, 70])));
        Assert.False(train.Equals(new Train("Siemens", "Desiro", 2015, 72, "Perm - Kazan", [50, 60, 70])));
        Assert.False(train.Equals(new Train("Siemens", "Desiro", 2015, 72, "Perm - Moscow", [50, 60])));
        Assert.False(train.Equals(new Train("Siemens", "Desiro", 2015, 72, "Perm - Moscow", [50, 60, 71])));
        Assert.Equal(train.GetHashCode(), CreateTrain().GetHashCode());
    }

    [Fact]
    public void Clone_CopiesWagons_ShallowCopySharesThem()
    {
        var train = CreateTrain();
        var clone = Assert.IsType<Train>(train.Clone());
        var shallow = train.ShallowCopy();

        train.SetWagonCapacity(0, 10);

        Assert.Equal([50, 60, 70], clone.WagonCapacities);
        Assert.Equal([10, 60, 70], ((Train)shallow).WagonCapacities);
    }

    [Fact]
    public void ShowAndPrint_WriteTrainInfo()
    {
        var train = CreateTrain();
        const string expected = "Train: Siemens Desiro, 2015, No 72 Perm - Moscow, wagons: 50 60 70 (180 seats)";

        Assert.Equal(expected, TestConsole.Run(train.Show));
        Assert.Equal(expected, TestConsole.Run(train.Print));
    }

    [Fact]
    public void RandomInit_SetsValidValues()
    {
        var train = new Train();

        train.RandomInit();

        Assert.InRange(train.Number, Train.MinNumber, Train.MaxNumber);
        Assert.InRange(train.WagonCapacities.Length, 1, Train.MaxWagons);
    }

    [Fact]
    public void Init_ReadsEveryWagon()
    {
        var train = new Train();

        TestConsole.Run(train.Init,
            "Siemens", "Desiro", "2015", "72", "Perm - Moscow", "0", "3", "50", "200", "60", "70");

        Assert.Equal(CreateTrain(), train);
    }
}
