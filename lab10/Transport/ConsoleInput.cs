namespace Transport;

public static class ConsoleInput
{
    public static void ReadString(string prompt, Action<string> assign)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            var line = Console.ReadLine() ?? "";
            try
            {
                assign(line.Trim());
                return;
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }

    public static void ReadInt(string prompt, Action<int> assign)
    {
        ReadString(prompt, line =>
        {
            if (!int.TryParse(line, out var number))
                throw new ArgumentException("Enter an integer");
            assign(number);
        });
    }
}
