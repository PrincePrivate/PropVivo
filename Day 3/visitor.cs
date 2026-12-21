
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter number of visitors: ");
        int n;

        while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
        {
            Console.Write("Invalid input! Enter a valid number: ");
        }

        string[,] visitors = new string[n, 9];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("Visitorss" + (i + 1));

            Console.Write("enter FirSt name: ");
            visitors[i, 0] = Console.ReadLine() ?? "";

            bool validName = true;

            for (int j = 0; j < visitors[i, 0].Length; j++)
            {
                if (!char.IsLetter(visitors[i, 0][j]) && visitors[i, 0][j] != ' ')
                    validName = false;
            }

            while (visitors[i, 0] == "" || validName==false)
            {
                Console.Write("Invalid name, Eter letters only: ");
                visitors[i, 0] = Console.ReadLine() ?? "";
                validName = true;

                for (int j = 0; j < visitors[i, 0].Length; j++)
                {
                    if (!char.IsLetter(visitors[i, 0][j]) && visitors[i, 0][j] != ' ')
                        validName = false;
                }
            }

            Console.Write("enter last nam,e: ");
            visitors[i, 1] = Console.ReadLine() ?? "";

            validName = true;

            for (int j = 0; j < visitors[i, 1].Length; j++)
            {
                if (!char.IsLetter(visitors[i, 1][j]) && visitors[i, 1][j] != ' ')
                    validName = false;
            }

            while (visitors[i, 1] == "" || !validName)
            {
                Console.Write("Invalid name! Enter letters only: ");
                visitors[i, 1] = Console.ReadLine() ?? "";
                validName = true;

                for (int j = 0; j < visitors[i, 1].Length; j++)
                {
                    if (!char.IsLetter(visitors[i, 1][j]) && visitors[i, 1][j] != ' ')
                        validName = false;
                }
            }

            Console.Write("Enter Age: ");
            int age;

            while (!int.TryParse(Console.ReadLine(), out age) || age <= 0)
            {
                Console.Write("Invalid age! Enter numbers only: ");
            }

            visitors[i, 2] = age.ToString();

            Console.Write("Enter Purpose of Visit: ");
            visitors[i, 3] = Console.ReadLine() ?? "";

            while (visitors[i, 3].Trim() == "")
            {
                Console.Write("Purpose is empty. Enter again: ");
                visitors[i, 3] = Console.ReadLine() ?? "";
            }

            Console.Write("Enter Number of Persons Visiting: ");
            int persons;

            while (!int.TryParse(Console.ReadLine(), out persons) || persons <= 0)
            {
                Console.Write("Invalid input! Enter numbers only: ");
            }

            visitors[i, 4] = persons.ToString();

            Console.Write("Enter Owners Unit Number: ");
            visitors[i, 5] = Console.ReadLine() ?? "";

            while (visitors[i, 5].Trim() == "")
            {
                Console.Write("Unit number cannot be empty. Enter again: ");
                visitors[i, 5] = Console.ReadLine() ?? "";
            }

            visitors[i, 6] = DateTime.Now.ToString();

            Console.Write("Has the visitor exited? (yes/no): ");
            string exit = (Console.ReadLine() ?? "").Trim().ToLower();

            while (exit != "yes" && exit != "no")
            {
                Console.Write("Invalid input! Enter yes or no: ");
                exit = (Console.ReadLine() ?? "").Trim().ToLower();
            }

            if (exit == "yes")
            {
                visitors[i, 7] = DateTime.Now.ToString();
                visitors[i, 8] = "Out";
            }
            else
            {
                visitors[i, 7] = "-";
                visitors[i, 8] = "In";
            }
        }

        Console.WriteLine("\nVisitor Records");

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("\nVisitor " + (i + 1));
            Console.WriteLine("First Name: " + visitors[i, 0]);
            Console.WriteLine("Last Name: " + visitors[i, 1]);
            Console.WriteLine("Age: " + visitors[i, 2]);
            Console.WriteLine("Purpose: " + visitors[i, 3]);
            Console.WriteLine("Persons Visiting: " + visitors[i, 4]);
            Console.WriteLine("Owner's Unit: " + visitors[i, 5]);
            Console.WriteLine("In Time: " + visitors[i, 6]);
            Console.WriteLine("Out Time: " + visitors[i, 7]);
            Console.WriteLine("Status: " + visitors[i, 8]);
        }
    }
}
