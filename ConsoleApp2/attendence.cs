
namespace CSharpBasics.Attendance;

public class AttendanceDemo
{
    public static void Run()
    {
        Console.WriteLine("\n--- ATTENDANCE CHECK ---");

        int attendance = 78;

        if (attendance >= 75)
        {
            Console.WriteLine("ELIGIBLE for exam");
        }
        else
        {
            Console.WriteLine("Attendance Shortage");
        }

        string status = (attendance >= 75)
            ? "Pass"
            : "Detained";

        Console.WriteLine($"Status: {status}");
    }
}
