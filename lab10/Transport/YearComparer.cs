namespace Transport;

public class YearComparer : IComparer<Vehicle>
{
    public int Compare(Vehicle? x, Vehicle? y)
    {
        if (ReferenceEquals(x, y))
            return 0;
        if (x == null)
            return -1;
        if (y == null)
            return 1;
        return x.Year.CompareTo(y.Year);
    }
}
