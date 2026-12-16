using Transport;

namespace Collections;

public class TestCollections
{
    public List<Car> Cars { get; } = new();
    public List<string> CarStrings { get; } = new();
    public Dictionary<Vehicle, Car> CarsByVehicle { get; } = new();
    public Dictionary<string, Car> CarsByString { get; } = new();

    public TestCollections(int count)
    {
        while (Cars.Count < count)
        {
            var car = new Car();
            car.RandomInit();
            Add(car);
        }
    }

    public bool Add(Car car)
    {
        var baseVehicle = car.BaseVehicle;
        if (CarsByVehicle.ContainsKey(baseVehicle))
            return false;
        Cars.Add(car);
        CarStrings.Add(car.ToString());
        CarsByVehicle.Add(baseVehicle, car);
        CarsByString.Add(baseVehicle.ToString(), car);
        return true;
    }

    public bool Remove(Car car)
    {
        if (!Cars.Remove(car))
            return false;
        var baseVehicle = car.BaseVehicle;
        CarStrings.Remove(car.ToString());
        CarsByVehicle.Remove(baseVehicle);
        CarsByString.Remove(baseVehicle.ToString());
        return true;
    }
}
