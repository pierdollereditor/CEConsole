namespace CEConsole;

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        Console.Write(prompt);

        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out var result))
                return result;

            Console.WriteLine("Введите целое число.");
            Console.Write(prompt);
        }
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }

    public static bool Confirm(string prompt = "Подтвердите удаление")
    {
        while (true)
        {
            Console.Write($"{prompt} (y/n): ");
            var input = Console.ReadLine()?.Trim().ToLowerInvariant();

            switch (input)
            {
                case "y":
                case "yes":
                case "да":
                case "д":
                    return true;
                case "n":
                case "no":
                case "нет":
                case "н":
                    return false;
                case null:
                    return false;
                default:
                    Console.WriteLine("Введите y или n.");
                    break;
            }
        }
    }
}
