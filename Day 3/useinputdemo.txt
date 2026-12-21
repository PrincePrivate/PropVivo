
namespace CSharpBasics.UserInput;

public class UserInputDemo
{
    public static void Run()
    {
        Console.WriteLine("\n--- USER INFORMATION ---");

        Console.Write("Enter your name: ");
        string name = Console.ReadLine() ?? "Guest";

        Console.Write("Enter your birth year: ");

        bool validYear = int.TryParse(
            Console.ReadLine(),
            out int birthYear
        );

        if (validYear && birthYear > 0 &&
            birthYear <= DateTime.Now.Year)
        {
            int age = DateTime.Now.Year - birthYear;

            Console.WriteLine(
                $"Hi {name}, you are roughly {age} years old."
            );
        }
        else
        {
            Console.WriteLine("Please enter a valid birth year.");
        }
    }
}
