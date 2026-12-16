namespace Transport;

public static class ConsoleInput
{
    public static int ReadInt(string prompt, int min, int max)
    {
        int value;
        bool isCorrect;
        do
        {
            Console.WriteLine($"{prompt} ({min}-{max}):");
            isCorrect = int.TryParse(Console.ReadLine(), out value) && min <= value && value <= max;
            if (!isCorrect)
                Console.WriteLine($"Enter an integer from {min} to {max}");
        } while (!isCorrect);

        return value;
    }

    public static string ReadText(string prompt)
    {
        string line;
        do
        {
            Console.WriteLine(prompt);
            line = (Console.ReadLine() ?? "").Trim();
            if (line == "")
                Console.WriteLine("Must not be empty");
        } while (line == "");

        return line;
    }
}
