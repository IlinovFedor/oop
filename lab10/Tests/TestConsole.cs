namespace Tests;

// Console is shared by all tests, which xUnit runs in parallel, so calls are made one at a time.
public static class TestConsole
{
    private static readonly object locker = new();

    public static string Run(Action action, params string[] inputLines)
    {
        lock (locker)
        {
            var oldIn = Console.In;
            var oldOut = Console.Out;
            var output = new StringWriter();
            try
            {
                Console.SetIn(new StringReader(string.Join(Environment.NewLine, inputLines)));
                Console.SetOut(output);
                action();
            }
            finally
            {
                Console.SetIn(oldIn);
                Console.SetOut(oldOut);
            }
            return output.ToString().Trim();
        }
    }
}
