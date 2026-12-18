// Society Visitor - Console Application
// Concepts: variables, if-else, loops, console input/output, and arrays.

using System;

Console.WriteLine("==================================");
Console.WriteLine("     SOCIETY VISITOR PROGRAM");
Console.WriteLine("==================================");

const int maxVisitors = 100;
const int totalFields = 9;

// Each row stores one visitor:
// 0 First Name, 1 Last Name, 2 Age, 3 Purpose,
// 4 Number of Persons, 5 Owner Unit, 6 In Time,
// 7 Out Time, 8 Status.
string[,] visitors = new string[maxVisitors, totalFields];
int visitorCount = 0;
bool running = true;

while (running)
{
    Console.WriteLine("\n----------- MENU -----------");
    Console.WriteLine("1. Register Visitor");
    Console.WriteLine("2. Check Out Visitor");
    Console.WriteLine("3. View All Visitors");
    Console.WriteLine("4. Exit");
    Console.Write("Enter your choice: ");

    string choice = Console.ReadLine() ?? "";

    if (choice == "1")
    {
        if (visitorCount >= maxVisitors)
        {
            Console.WriteLine("Visitor storage is full.");
            continue;
        }

        Console.WriteLine("\n--- VISITOR REGISTRATION ---");

        Console.Write("Enter first name: ");
        string firstName = (Console.ReadLine() ?? "").Trim();

        Console.Write("Enter last name: ");
        string lastName = (Console.ReadLine() ?? "").Trim();

        Console.Write("Enter age: ");
        string ageText = Console.ReadLine() ?? "";

        Console.Write("Enter purpose of visit: ");
        string purpose = (Console.ReadLine() ?? "").Trim();

        Console.Write("Enter number of persons visiting: ");
        string personsText = Console.ReadLine() ?? "";

        Console.Write("Enter owner's unit number: ");
        string ownerUnit = (Console.ReadLine() ?? "").Trim();

        // Required-field validation.
        if (firstName == "" || lastName == "" || ageText == "" ||
            purpose == "" || personsText == "" || ownerUnit == "")
        {
            Console.WriteLine("All fields are required. Visitor not registered.");
            continue;
        }

        int age;
        int persons;

        if (!int.TryParse(ageText, out age) || age <= 0)
        {
            Console.WriteLine("Please enter a valid age.");
            continue;
        }

        if (!int.TryParse(personsText, out persons) || persons <= 0)
        {
            Console.WriteLine("Please enter a valid number of persons.");
            continue;
        }

        visitors[visitorCount, 0] = firstName;
        visitors[visitorCount, 1] = lastName;
        visitors[visitorCount, 2] = age.ToString();
        visitors[visitorCount, 3] = purpose;
        visitors[visitorCount, 4] = persons.ToString();
        visitors[visitorCount, 5] = ownerUnit;
        visitors[visitorCount, 6] = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
        visitors[visitorCount, 7] = "-";
        visitors[visitorCount, 8] = "In";

        visitorCount++;

        Console.WriteLine("\nVisitor registered successfully!");
        Console.WriteLine("Visitor ID: " + visitorCount);
        Console.WriteLine("Status: In");
    }
    else if (choice == "2")
    {
        if (visitorCount == 0)
        {
            Console.WriteLine("No visitors are registered.");
            continue;
        }

        Console.Write("Enter visitor ID to check out: ");
        string idText = Console.ReadLine() ?? "";
        int id;

        if (!int.TryParse(idText, out id) || id < 1 || id > visitorCount)
        {
            Console.WriteLine("Invalid visitor ID.");
            continue;
        }

        int index = id - 1;

        if (visitors[index, 8] == "Out")
        {
            Console.WriteLine("This visitor has already checked out.");
        }
        else
        {
            visitors[index, 7] = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
            visitors[index, 8] = "Out";
            Console.WriteLine("Visitor checked out successfully.");
        }
    }
    else if (choice == "3")
    {
        if (visitorCount == 0)
        {
            Console.WriteLine("No visitor records found.");
            continue;
        }

        Console.WriteLine("\n--- ALL VISITOR RECORDS ---");

        for (int i = 0; i < visitorCount; i++)
        {
            Console.WriteLine("\nVisitor ID: " + (i + 1));
            Console.WriteLine("Name: " + visitors[i, 0] + " " + visitors[i, 1]);
            Console.WriteLine("Age: " + visitors[i, 2]);
            Console.WriteLine("Purpose: " + visitors[i, 3]);
            Console.WriteLine("Number of Persons: " + visitors[i, 4]);
            Console.WriteLine("Owner's Unit Number: " + visitors[i, 5]);
            Console.WriteLine("In Date/Time: " + visitors[i, 6]);
            Console.WriteLine("Out Date/Time: " + visitors[i, 7]);
            Console.WriteLine("Status: " + visitors[i, 8]);
        }
    }
    else if (choice == "4")
    {
        running = false;
        Console.WriteLine("Thank you. Program closed.");
    }
    else
    {
        Console.WriteLine("Invalid choice. Please select 1, 2, 3, or 4.");
    }
}
