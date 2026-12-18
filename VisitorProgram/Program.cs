using VisitorProgram.Services;

var visitorService = new VisitorService();
bool running = true;

while (running)
{
    Console.WriteLine("\n======================================");
    Console.WriteLine("       SOCIETY VISITOR MANAGEMENT");
    Console.WriteLine("======================================");
    Console.WriteLine("1. Register visitor / Check IN");
    Console.WriteLine("2. Check OUT visitor");
    Console.WriteLine("3. View all visitors");
    Console.WriteLine("4. Search visitor by ID");
    Console.WriteLine("5. Exit");

    int choice = InputHelper.ReadInt("Choose an option: ", 1, 5);

    switch (choice)
    {
        case 1:
            visitorService.RegisterVisitor();
            break;
        case 2:
            visitorService.CheckOutVisitor();
            break;
        case 3:
            visitorService.DisplayAllVisitors();
            break;
        case 4:
            visitorService.SearchVisitor();
            break;
        case 5:
            running = false;
            Console.WriteLine("Thank you. Program closed.");
            break;
    }
}
