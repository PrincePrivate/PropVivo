namespace CSharpBasics.Demos;

public sealed class LoopDemo : IDemo
{
    public void Run()
    {
        Console.WriteLine("\n--- FOR LOOP ---");
        for (int attempt = 1; attempt <= 3; attempt++)
            Console.WriteLine($"Attempt {attempt}");

        Console.WriteLine("\n--- WHILE LOOP ---");
        int battery = 10;
        while (battery > 0)
        {
            Console.WriteLine($"Your battery percentage is {battery}%");
            battery--;
        }

        Console.WriteLine("Battery is empty!");
    }
}
