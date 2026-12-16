using Transport;

namespace Tests;

public static class TestData
{
    public const int MiddleWagons = (Train.MinWagons + Train.MaxWagons) / 2;
    public const int MiddleWagonCapacity = (Train.MinWagonCapacity + Train.MaxWagonCapacity) / 2;

    public static int[] Wagons(int capacity = Train.MinWagonCapacity, int count = Train.MinWagons)
    {
        var wagons = new int[count];
        Array.Fill(wagons, capacity);
        return wagons;
    }
}
