
namespace CSharpBasics.Arrays;

public class ArrayDemo
{
	public static void Run()
	{
		Console.WriteLine("\n--- SQUAD NAMES ---");

		string[] squads =
		{
			"Quantum",
			"Start Stack",
			"Binary Marvels",
			"Vibranium Core"
		};

		foreach (var squad in squads)
		{
			Console.WriteLine(squad);
		}
	}
}
