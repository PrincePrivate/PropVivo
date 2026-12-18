using CSharpBasics.Demos;

Console.WriteLine("===== C# BASICS =====");

var demos = new IDemo[]
{
    new AttendanceDemo(),
    new LoopDemo(),
    new ArrayDemo(),
    new UserInputDemo()
};

foreach (var demo in demos)
{
    demo.Run();
}

Console.WriteLine("\n===== PROGRAM COMPLETED =====");
