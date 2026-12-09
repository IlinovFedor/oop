namespace Transport;

public class Driver : IInit
{
    private static readonly Random random = new();
    private static readonly string[] lastNames = ["Ivanov", "Petrov", "Sidorov", "Kuznetsov", "Smirnov"];
    private static readonly string[] firstNames = ["Ivan", "Petr", "Sergey", "Alexey", "Dmitry"];
    private static readonly string[] patronymics = ["Ivanovich", "Petrovich", "Sergeevich", "Alexeevich", "Dmitrievich"];

    private string lastName = "";
    private string firstName = "";
    private string patronymic = "";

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

    public string Patronymic
    {
        get => patronymic;
        set => patronymic = CheckText(value, "Patronymic");
    }

    public Driver()
    {
        LastName = "Unknown";
        FirstName = "Unknown";
        Patronymic = "Unknown";
    }

    public Driver(string lastName, string firstName, string patronymic)
    {
        LastName = lastName;
        FirstName = firstName;
        Patronymic = patronymic;
    }

    public void Show()
    {
        Console.WriteLine($"Driver: {LastName} {FirstName} {Patronymic}");
    }

    public void Init()
    {
        ConsoleInput.ReadString("Last name: ", value => LastName = value);
        ConsoleInput.ReadString("First name: ", value => FirstName = value);
        ConsoleInput.ReadString("Patronymic: ", value => Patronymic = value);
    }

    public void RandomInit()
    {
        LastName = lastNames[random.Next(lastNames.Length)];
        FirstName = firstNames[random.Next(firstNames.Length)];
        Patronymic = patronymics[random.Next(patronymics.Length)];
    }

    private static string CheckText(string value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{name} must not be empty");
        return value;
    }
}
