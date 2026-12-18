
namespace CSharpBasics.Loops;

public class LoopDemo
{
	public static void Run()
	{
		Console.WriteLine("\n--- FOR LOOP ---");

		for (int i = 1; i <= 3; i++)
		{
			Console.WriteLine($"Attempt {i}");
		}

		Console.WriteLine("\n--- WHILE LOOP ---");

		int battery = 10;

		while (battery > 0)
		{
			Console.WriteLine(
				$"Your battery percentage is {battery}%"
			);

			battery--;
		}

		Console.WriteLine("Battery is empty!");
	}
}
