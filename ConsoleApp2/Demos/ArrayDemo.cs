namespace CSharpBasics.Demos;

public sealed class ArrayDemo : IDemo
{
    public void Run()
    {
        Console.WriteLine("\n--- SQUAD NAMES ---");

        string[] squads =
        {
            "Quantum",
            "Start Stack",
            "Binary Marvels",
            "Vibranium Core"
        };

        foreach (string squad in squads)
            Console.WriteLine(squad);
    }
}
