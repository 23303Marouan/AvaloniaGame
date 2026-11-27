# Tower Defense

A real-time tower defense game written in C# with [Avalonia UI](https://avaloniaui.net/).

> Work in progress.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Getting started

Clone the repository and run the following commands from the root folder:

```bash
# Build the whole solution
dotnet build TowerDefense.slnx

# Launch the game
dotnet run --project MonJeu

# Run the unit tests
dotnet test TowerDefense.slnx
```

## Project structure

| Project        | Description                                                        |
|----------------|--------------------------------------------------------------------|
| `MonJeu`       | Avalonia desktop application (views and view models, MVVM).        |
| `MonJeu.Core`  | Game logic, independent from Avalonia so it can be unit tested.    |
| `MonJeu.Tests` | xUnit tests for `MonJeu.Core`.                                     |
