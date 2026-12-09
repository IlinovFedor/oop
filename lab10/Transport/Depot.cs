namespace Transport;

public static class Depot
{
    public static int CountByType(Vehicle[] vehicles, Type type)
    {
        var count = 0;
        foreach (var vehicle in vehicles)
        {
            if (vehicle.GetType() == type)
                count++;
        }
        return count;
    }

    public static int GetExpressSeatCount(Vehicle[] vehicles, int number)
    {
        var sum = 0;
        foreach (var vehicle in vehicles)
        {
            var express = vehicle as Express;
            if (express != null && express.Number == number)
                sum += express.GetSeatCount();
        }
        return sum;
    }

    public static string[] GetCarPlates(Vehicle[] vehicles, int minYear)
    {
        var count = 0;
        foreach (var vehicle in vehicles)
        {
            if (vehicle is Car car && car.Year >= minYear)
                count++;
        }

        var plates = new string[count];
        var index = 0;
        foreach (var vehicle in vehicles)
        {
            if (vehicle is Car car && car.Year >= minYear)
            {
                plates[index] = car.Plate;
                index++;
            }
        }
        return plates;
    }

    public static int BinarySearch(Vehicle[] sorted, Vehicle target, IComparer<Vehicle> comparer)
    {
        var left = 0;
        var right = sorted.Length - 1;
        while (left <= right)
        {
            var middle = left + (right - left) / 2;
            var result = comparer.Compare(sorted[middle], target);
            if (result == 0)
                return middle;
            if (result < 0)
                left = middle + 1;
            else
                right = middle - 1;
        }
        return -1;
    }
}
