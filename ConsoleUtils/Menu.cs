namespace ConsoleUtils;

public class Menu(params KeyValuePair<string, Action>[] actions)
{
    public void Show()
    {
        int command;
        do
        {
            for (int i = 0; i < actions.Length; i++)
                Console.WriteLine($"{i + 1}. {actions[i].Key}");
            Console.WriteLine("0. Back");

            ConsoleInput.Input(out command);
            if (1 <= command && command <= actions.Length)
            {
                try
                {
                    actions[command - 1].Value();
                }
                catch (Exception e)
                {
                    Console.WriteLine($"\nUnexpected error: {e.Message}");
                }
            }
            else if (command != 0)
            {
                Console.WriteLine("Unknown command");
            }
        } while (command != 0);
    }
}
