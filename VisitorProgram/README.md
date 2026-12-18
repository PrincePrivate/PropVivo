# Society Visitor - Console Application

A C# console application for registering society visitors, checking visitors in and out, and viewing visitor records.

## Requirements

- .NET 8 SDK

## Run

From the repository root:

```bash
dotnet run --project VisitorProgram/VisitorProgram.csproj
```

## Features

1. Register a visitor and automatically record the check-in date/time.
2. Validate required names, age, purpose, number of persons, and owner's unit number.
3. Check out a visitor using their visitor ID and record the check-out date/time.
4. View all visitor records.
5. Search for a visitor by ID.
6. Track visitor status as `In` or `Out`.

## Structure

```text
VisitorProgram/
├── VisitorProgram.csproj
├── Program.cs
├── README.md
├── Models/
│   └── Visitor.cs
└── Services/
    ├── InputHelper.cs
    └── VisitorService.cs
```

## Storage note

Visitor records are stored in an in-memory array with a capacity of 100 records. Data is cleared when the application exits; file or database persistence is not implemented.
