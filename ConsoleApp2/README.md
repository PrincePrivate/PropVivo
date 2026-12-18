# C# Basics Console Demos

A small .NET console application with independent demonstrations of core C# concepts.

## Requirements

- .NET 10 SDK

Check your installation:

```bash
dotnet --version
```

## Run the complete application

From this directory:

```bash
dotnet run --project ConsoleApp2.csproj
```

The entry point is `Program.cs`. Each concept lives in its own class under `Demos/` and implements `IDemo`.

## Run one demo at a time

The demos are designed to run individually. To run a single demo, temporarily edit the `demos` array in `Program.cs` to include only the class you want.

Examples:

```csharp
var demos = new IDemo[] { new AttendanceDemo() };
```

```csharp
var demos = new IDemo[] { new LoopDemo() };
```

```csharp
var demos = new IDemo[] { new ArrayDemo() };
```

```csharp
var demos = new IDemo[] { new UserInputDemo() };
```

Then run:

```bash
dotnet run --project ConsoleApp2.csproj
```

## Build without running

```bash
dotnet build ConsoleApp2.csproj
```

## Structure

```text
ConsoleApp2/
├── ConsoleApp2.csproj
├── Program.cs
├── README.md
└── Demos/
    ├── IDemo.cs
    ├── AttendanceDemo.cs
    ├── LoopDemo.cs
    ├── ArrayDemo.cs
    └── UserInputDemo.cs
```
