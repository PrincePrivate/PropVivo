namespace VisitorProgram.Services;

public static class InputHelper
{
    public static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine()?.Trim();

            if (!string.IsNullOrWhiteSpace(value))
                return value;

            Console.WriteLine("This field is required. Please try again.");
        }
    }

    public static string ReadName(string prompt)
    {
        while (true)
        {
            string value = ReadRequiredText(prompt);

            if (value.All(char.IsLetter))
                return value;

            Console.WriteLine("Name must contain letters only.");
        }
    }

    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value;

            Console.WriteLine($"Enter a valid number between {min} and {max}.");
        }
    }
}
