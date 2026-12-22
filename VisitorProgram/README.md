# Society Visitor - Console Application

A simple beginner-level C# console program based on the class challenge.

## Concepts used

- Variables and basic data types
- `if-else` conditions
- `while` and `for` loops
- `Console.ReadLine()` and `Console.WriteLine()`
- A two-dimensional array to store visitor records

## Requirements

- .NET 8 SDK

## Run

From the repository root:

```bash
dotnet run --project VisitorProgram/VisitorProgram.csproj
```

## Menu

1. **Register Visitor** — enter first name, last name, age, purpose, number of persons, and owner's unit number. The program records the check-in date/time and sets status to `In`.
2. **Check Out Visitor** — enter the visitor ID. The program records the check-out date/time and changes status to `Out`.
3. **View All Visitors** — displays all visitor records.
4. **Exit** — closes the program.

All listed visitor fields are required. Age and number of persons must be positive whole numbers.

## Files

```text
VisitorProgram/
├── VisitorProgram.csproj
├── Program.cs
└── README.md
```

## Array storage

Visitor records are stored in a two-dimensional array with space for 100 visitors. Records remain available while the program is running and are cleared when it exits. No database or file storage is used.
