// GITHUB CODE

using System;

namespace visitorapp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();

                Console.WriteLine("========================================");
                Console.WriteLine("       SOCIETY VISITOR MANAGEMENT");
                Console.WriteLine("========================================");

                Console.WriteLine("\nWelcome to Visitor Management System!");

                Console.WriteLine("\n1. Register Visitor");
                Console.WriteLine("2. Check Out Visitor");
                Console.WriteLine("3. View All Visitors");
                Console.WriteLine("4. Search Visitor");
                Console.WriteLine("5. Exit");

                Console.Write("\nEnter your choice: ");

                string? input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        Console.WriteLine("\nRegister Visitor Selected");
                        break;

                    case "2":
                        Console.WriteLine("\nCheck Out Visitor Selected");
                        break;

                    case "3":
                        Console.WriteLine("\nView All Visitors Selected");
                        break;

                    case "4":
                        Console.WriteLine("\nSearch Visitor Selected");
                        break;

                    case "5":
                        isRunning = false;
                        Console.WriteLine("\nThank you for using our system!");
                        break;

                    default:
                        Console.WriteLine("\nInvalid choice! Please try again.");
                        break;
                }

                if (isRunning)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }
    }
}
