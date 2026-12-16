using ConsoleUtils;

namespace Transport;

public class Driver : IInit
{
    private static readonly Random Random = new();
    private static readonly string[] LastNames = ["Ivanov", "Petrov", "Sidorov", "Kuznetsov", "Smirnov"];
    private static readonly string[] FirstNames = ["Ivan", "Petr", "Sergey", "Alexey", "Dmitry"];

    private string lastName = "";
    private string firstName = "";

    public string LastName
    {
        get => lastName;
        set => lastName = CheckText(value, "Last name");
    }

    public string FirstName
    {
        get => firstName;
        set => firstName = CheckText(value, "First name");
    }

    public Driver()
    {
        LastName = "Ivanov";
        FirstName = "Ivan";
    }

    public Driver(string lastName, string firstName)
    {
        LastName = lastName;
        FirstName = firstName;
    }

    public void Show()
    {
        Console.WriteLine($"Driver: {LastName} {FirstName}");
    }

    public void Init()
    {
        LastName = ConsoleInput.ReadText("Last name: ");
        FirstName = ConsoleInput.ReadText("First name: ");
    }

    public void RandomInit()
    {
        LastName = LastNames[Random.Next(LastNames.Length)];
        FirstName = FirstNames[Random.Next(FirstNames.Length)];
    }

    private static string CheckText(string value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{name} must not be empty");
        return value;
    }
}
