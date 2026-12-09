namespace Transport;

public class BrandComparer : IComparer<Vehicle>
{
    public int Compare(Vehicle? x, Vehicle? y)
    {
        if (ReferenceEquals(x, y))
            return 0;
        if (x == null)
            return -1;
        if (y == null)
            return 1;
        var result = string.Compare(x.Brand, y.Brand, StringComparison.Ordinal);
        if (result != 0)
            return result;
        return string.Compare(x.Model, y.Model, StringComparison.Ordinal);
    }
}
