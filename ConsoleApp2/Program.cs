using CSharpBasics.Demos;

if (args.Length == 0)
{
    Console.WriteLine("Choose one demo to run:");
    Console.WriteLine("  attendance  - attendance and if/else");
    Console.WriteLine("  loops       - for and while loops");
    Console.WriteLine("  arrays      - arrays and foreach");
    Console.WriteLine("  input       - reading and validating user input");
    Console.WriteLine("\nExample: dotnet run --project ConsoleApp2.csproj -- attendance");
    return;
}

IDemo? demo = args[0].Trim().ToLowerInvariant() switch
{
    "attendance" => new AttendanceDemo(),
    "loops" or "loop" => new LoopDemo(),
    "arrays" or "array" => new ArrayDemo(),
    "input" or "user-input" => new UserInputDemo(),
    _ => null
};

if (demo is null)
{
    Console.Error.WriteLine($"Unknown demo: '{args[0]}'. Run without an argument to see available demos.");
    Environment.ExitCode = 1;
    return;
}

demo.Run();
