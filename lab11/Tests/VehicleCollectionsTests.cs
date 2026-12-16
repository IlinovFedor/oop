using System.Collections;
using Collections;
using Transport;

namespace Tests;

public class VehicleCollectionsTests
{
    private static Vehicle[] CreateVehicles()
    {
        return
        [
            new Express("Cord", "Model C", 2015, [40, 40, 40, 40, 40, 40, 40, 40], 250),
            new Vehicle("Aord", "Model A", 2010),
            new Train("Bord", "Model B", 2018, [40, 42, 44, 46, 48, 50, 52, 54]),
            new Car("Aord", "Model A", 2020, 5),
        ];
    }

    private static Vehicle[] CreateSortedVehicles()
    {
        var vehicles = CreateVehicles();
        return [vehicles[1], vehicles[3], vehicles[2], vehicles[0]];
    }

    private static Hashtable CreateTable()
    {
        var table = new Hashtable();
        foreach (var vehicle in CreateVehicles())
            VehicleCollections.Add(table, vehicle);
        return table;
    }

    [Fact]
    public void Add_AddsOnlyNewVehicles()
    {
        var table = new Hashtable();
        var train = new Train("Bord", "Model B", 2018, [40, 42, 44, 46, 48, 50, 52, 54]);

        Assert.True(VehicleCollections.Add(table, train));
        Assert.False(VehicleCollections.Add(table, new Train(train)));
        Assert.True(VehicleCollections.Add(table, new Train("Bord", "Model B", 2018, [40, 40, 40, 40, 40, 40, 40, 40])));
        Assert.Equal(2, table.Count);
        Assert.Equal(train.ToString(), table[new Train(train)]);
    }

    [Fact]
    public void ToArray_ReturnsAllKeys()
    {
        Assert.Empty(VehicleCollections.ToArray(new Hashtable()));
        Assert.Equal(CreateSortedVehicles(), VehicleCollections.ToArray(CreateTable()).Order());
    }

    [Fact]
    public void ToSortedArray_SortsByBrandModelYear()
    {
        Assert.Empty(VehicleCollections.ToSortedArray(new Hashtable()));
        Assert.Equal(CreateSortedVehicles(), VehicleCollections.ToSortedArray(CreateTable()));
    }

    [Fact]
    public void DeepClone_Hashtable_CopiesVehicles()
    {
        var table = CreateTable();

        var clone = VehicleCollections.DeepClone(table);

        Assert.Equal(VehicleCollections.ToSortedArray(table), VehicleCollections.ToSortedArray(clone));
        foreach (DictionaryEntry entry in clone)
        {
            Assert.Equal(entry.Key.ToString(), entry.Value);
            Assert.DoesNotContain(entry.Key, VehicleCollections.ToArray(table), ReferenceEqualityComparer.Instance);
        }
    }

    [Fact]
    public void Sort_Queue_SortsInPlace()
    {
        var empty = new Queue<Vehicle>();
        var queue = new Queue<Vehicle>(CreateVehicles());

        VehicleCollections.Sort(empty);
        VehicleCollections.Sort(queue);

        Assert.Empty(empty);
        Assert.Equal(CreateSortedVehicles(), queue);
    }

    [Fact]
    public void DeepClone_Queue_CopiesVehiclesInOrder()
    {
        var queue = new Queue<Vehicle>(CreateVehicles());

        var clone = VehicleCollections.DeepClone(queue);

        Assert.Equal(queue, clone);
        foreach (var (original, copy) in queue.Zip(clone))
            Assert.NotSame(original, copy);
    }
}
