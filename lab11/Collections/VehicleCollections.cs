using System.Collections;
using Transport;

namespace Collections;

public static class VehicleCollections
{
    public static bool Add(Hashtable table, Vehicle vehicle)
    {
        if (table.ContainsKey(vehicle))
            return false;
        table.Add(vehicle, vehicle.ToString());
        return true;
    }

    public static Vehicle[] ToArray(Hashtable table)
    {
        var vehicles = new Vehicle[table.Count];
        table.Keys.CopyTo(vehicles, 0);
        return vehicles;
    }

    public static Vehicle[] ToSortedArray(Hashtable table)
    {
        var vehicles = ToArray(table);
        Array.Sort(vehicles);
        return vehicles;
    }

    public static Hashtable DeepClone(Hashtable table)
    {
        var clone = new Hashtable();
        foreach (DictionaryEntry entry in table)
            Add(clone, (Vehicle)((Vehicle)entry.Key).Clone());
        return clone;
    }

    public static void Sort(Queue<Vehicle> queue)
    {
        var vehicles = queue.ToArray();
        Array.Sort(vehicles);
        queue.Clear();
        foreach (var vehicle in vehicles)
            queue.Enqueue(vehicle);
    }

    public static Queue<Vehicle> DeepClone(Queue<Vehicle> queue)
    {
        var clone = new Queue<Vehicle>();
        foreach (var vehicle in queue)
            clone.Enqueue((Vehicle)vehicle.Clone());
        return clone;
    }
}
