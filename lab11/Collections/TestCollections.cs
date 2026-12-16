using Transport;

namespace Collections;

public class TestCollections
{
    private List<Car> cars = new List<Car>();
    private List<string> carStrings = new List<string>();
    private Dictionary<Vehicle, Car> carsByVehicle = new Dictionary<Vehicle, Car>();
    private Dictionary<string, Car> carsByString = new Dictionary<string, Car>();

    public List<Car> Cars => cars;
    public List<string> CarStrings => carStrings;
    public Dictionary<Vehicle, Car> CarsByVehicle => carsByVehicle;
    public Dictionary<string, Car> CarsByString => carsByString;

    public TestCollections(int count)
    {
        while (Cars.Count < count)
        {
            var car = new Car();
            car.RandomInit();
            Add(car);
        }
    }

    public void Add(Car car)
    {
        var baseVehicle = car.BaseVehicle;
        if (CarsByVehicle.ContainsKey(baseVehicle))
            return;
        Cars.Add(car);
        CarStrings.Add(car.ToString());
        CarsByVehicle.Add(baseVehicle, car);
        CarsByString.Add(baseVehicle.ToString(), car);
    }

    public void Remove(Car car)
    {
        if (!Cars.Remove(car))
            return;
        var baseVehicle = car.BaseVehicle;
        CarStrings.Remove(car.ToString());
        CarsByVehicle.Remove(baseVehicle);
        CarsByString.Remove(baseVehicle.ToString());
    }
}
