using VisitorProgram.Models;

namespace VisitorProgram.Services;

public class VisitorService
{
    private const int Capacity = 100;
    private readonly Visitor?[] _visitors = new Visitor[Capacity];
    private int _visitorCount;
    private int _nextId = 1;

    public void RegisterVisitor()
    {
        if (_visitorCount >= Capacity)
        {
            Console.WriteLine("Visitor storage is full.");
            return;
        }

        Console.WriteLine("\n--- VISITOR CHECK IN ---");

        var visitor = new Visitor
        {
            VisitorId = _nextId++,
            FirstName = InputHelper.ReadName("First name: "),
            LastName = InputHelper.ReadName("Last name: "),
            Age = InputHelper.ReadInt("Age: ", 1, 120),
            Purpose = InputHelper.ReadRequiredText("Purpose of visit: "),
            PersonsVisiting = InputHelper.ReadInt("Number of persons visiting: ", 1, 50),
            OwnerUnitNumber = InputHelper.ReadRequiredText("Owner's unit number: "),
            InDateTime = DateTime.Now,
            OutDateTime = null,
            Status = "In"
        };

        _visitors[_visitorCount++] = visitor;

        Console.WriteLine("\nVisitor registered successfully.");
        Console.WriteLine($"Visitor ID: {visitor.VisitorId}");
        Console.WriteLine($"Check-in time: {visitor.InDateTime:dd-MMM-yyyy hh:mm tt}");
        Console.WriteLine($"Status: {visitor.Status}");
    }

    public void CheckOutVisitor()
    {
        Console.WriteLine("\n--- VISITOR CHECK OUT ---");
        int id = InputHelper.ReadInt("Enter visitor ID: ", 1, int.MaxValue);
        Visitor? visitor = FindById(id);

        if (visitor is null)
        {
            Console.WriteLine("Visitor ID not found.");
            return;
        }

        if (visitor.Status == "Out")
        {
            Console.WriteLine("This visitor has already checked out.");
            return;
        }

        visitor.OutDateTime = DateTime.Now;
        visitor.Status = "Out";

        Console.WriteLine($"Check-out completed for {visitor.FirstName} {visitor.LastName}.");
        Console.WriteLine($"Check-out time: {visitor.OutDateTime:dd-MMM-yyyy hh:mm tt}");
    }

    public void DisplayAllVisitors()
    {
        Console.WriteLine("\n--- ALL VISITORS ---");

        if (_visitorCount == 0)
        {
            Console.WriteLine("No visitor records available.");
            return;
        }

        for (int i = 0; i < _visitorCount; i++)
            DisplayVisitor(_visitors[i]!);
    }

    public void SearchVisitor()
    {
        Console.WriteLine("\n--- SEARCH VISITOR ---");
        int id = InputHelper.ReadInt("Enter visitor ID: ", 1, int.MaxValue);
        Visitor? visitor = FindById(id);

        if (visitor is null)
        {
            Console.WriteLine("Visitor ID not found.");
            return;
        }

        DisplayVisitor(visitor);
    }

    private Visitor? FindById(int id)
    {
        for (int i = 0; i < _visitorCount; i++)
        {
            if (_visitors[i]!.VisitorId == id)
                return _visitors[i];
        }

        return null;
    }

    private static void DisplayVisitor(Visitor visitor)
    {
        Console.WriteLine("\n--------------------------------------");
        Console.WriteLine($"Visitor ID       : {visitor.VisitorId}");
        Console.WriteLine($"Name             : {visitor.FirstName} {visitor.LastName}");
        Console.WriteLine($"Age              : {visitor.Age}");
        Console.WriteLine($"Purpose          : {visitor.Purpose}");
        Console.WriteLine($"Persons visiting : {visitor.PersonsVisiting}");
        Console.WriteLine($"Owner unit       : {visitor.OwnerUnitNumber}");
        Console.WriteLine($"In date/time     : {visitor.InDateTime:dd-MMM-yyyy hh:mm tt}");
        Console.WriteLine($"Out date/time    : {(visitor.OutDateTime.HasValue ? visitor.OutDateTime.Value.ToString("dd-MMM-yyyy hh:mm tt") : "Not checked out")}");
        Console.WriteLine($"Status           : {visitor.Status}");
    }
}
