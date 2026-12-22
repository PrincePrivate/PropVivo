namespace CSharpBasics.Demos;

public sealed class AttendanceDemo : IDemo
{
    public void Run()
    {
        Console.WriteLine("\n--- ATTENDANCE CHECK ---");

        const int attendance = 78;
        Console.WriteLine(attendance >= 75
            ? "ELIGIBLE for exam"
            : "Attendance Shortage");

        string status = attendance >= 75 ? "Pass" : "Detained";
        Console.WriteLine($"Status: {status}");
    }
}
