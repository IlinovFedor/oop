namespace Transport;

public static class VehicleQueries
{
    public static int CountByType(IEnumerable<Vehicle> vehicles, Type type)
    {
        var count = 0;
        foreach (var vehicle in vehicles)
        {
            if (vehicle.GetType() == type)
                count++;
        }
        return count;
    }

    public static int GetExpressSeatCount(IEnumerable<Vehicle> vehicles)
    {
        var sum = 0;
        foreach (var vehicle in vehicles)
        {
            var express = vehicle as Express;
            if (express != null)
                sum += express.GetSeatCount();
        }
        return sum;
    }

    public static Car[] GetCarsWithMinCapacity(IEnumerable<Vehicle> vehicles, int minCapacity)
    {
        var cars = new List<Car>();
        foreach (var vehicle in vehicles)
        {
            if (vehicle is Car car && car.Capacity >= minCapacity)
                cars.Add(car);
        }
        return cars.ToArray();
    }

    public static int BinarySearch(Vehicle[] vehicles, Vehicle target, IComparer<Vehicle> comparer)
    {
        var left = 0;
        var right = vehicles.Length - 1;
        while (left <= right)
        {
            var middle = left + (right - left) / 2;
            var result = comparer.Compare(vehicles[middle], target);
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
