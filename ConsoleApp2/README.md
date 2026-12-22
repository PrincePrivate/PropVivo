# C# Basics Console Demos

Small .NET console project with each C# topic implemented in its own class file. Select exactly one demo each time you run the application.

## Requirements

- .NET 10 SDK

Verify the SDK:

```bash
dotnet --version
```

Run commands from the `ConsoleApp2` directory.

## Run one demo at a time

```bash
dotnet run -- attendance
dotnet run -- loops
dotnet run -- arrays
dotnet run -- input
```

Or, from the repository root:

```bash
dotnet run --project ConsoleApp2/ConsoleApp2.csproj -- attendance
dotnet run --project ConsoleApp2/ConsoleApp2.csproj -- loops
dotnet run --project ConsoleApp2/ConsoleApp2.csproj -- arrays
dotnet run --project ConsoleApp2/ConsoleApp2.csproj -- input
```

Each command invokes only the selected demo. Running without an argument displays the available choices:

```bash
dotnet run
```

## Build

```bash
dotnet build
```

## Project structure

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

- `Program.cs`: command-line selection and application entry point.
- `Demos/IDemo.cs`: common contract for each demo.
- Each demo class has its own `Run()` method and focuses on one concept.
