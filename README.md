# Tower Defense

A real-time tower defense game written in C# with [Avalonia UI](https://avaloniaui.net/).
Build, upgrade and sell towers to stop the waves of enemies before they reach your base.

![Game screen](docs/images/partie.png)

The project report (in French) is in [docs/RAPPORT.md](docs/RAPPORT.md).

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

## How to play

1. Click **Jouer**, choose a level, then click **Jouer** again.
2. Select a tower in the shop (right panel) and click a green tile to build it.
3. Click **Lancer la vague** to start the next wave.
4. Click a tower to see its range, change its targeting strategy, upgrade it or sell it.
5. Use the spells: **Météorite** (click a point of the map) and **Blizzard** (slows every enemy).
6. Right click cancels the current action. **Pause** and **Vitesse** control the game speed.

You win when every wave is cleared, and lose when the base has no health left.
At the end of a game, enter your name to save your score in the high scores.

## Features

| Feature | Details |
|---|---|
| Map | Loaded from a text file (`MonJeu/Data/Maps`), shortest path computed with a breadth-first search |
| Towers | Archer (single target), Canon (area damage, ground only), Givre (single target + slow effect); 3 levels each, sold for 70 % of the gold spent |
| Targeting | Most advanced, nearest, weakest, strongest; can be changed at any time |
| Enemies | Fantassin, Coureur (fast), Blindé (resistant), Volant (flies over the map), Titan (boss) |
| Waves | Defined in the level files (`MonJeu/Data/Levels`), harder and harder |
| High scores | Saved in `TowerDefense/highscores.json` in the user application data folder |
| Extra feature | Player spells with cooldowns: Météorite (area damage and burn) and Blizzard (slows every enemy) |

## Project structure

| Project        | Description                                                        |
|----------------|--------------------------------------------------------------------|
| `MonJeu`       | Avalonia desktop application (views and view models, MVVM).        |
| `MonJeu.Core`  | Game logic, independent from Avalonia so it can be unit tested.    |
| `MonJeu.Tests` | xUnit tests for `MonJeu.Core`.                                     |

## Configuration files

Everything in `MonJeu/Data` can be changed without changing the code:

| File | Content |
|---|---|
| `enemies.json` | Enemy types: health, speed, reward, base damage, movement, resistances |
| `towers.json` | Tower types: attack (`single`, `splash`), effects added to the attack (`slow`, `burn`), damage type, levels (cost, damage, range, fire rate) |
| `Maps/*.txt` | Maps: `S` spawn, `B` base, `#` path, `.` buildable, `~` scenery |
| `Levels/*.json` | Levels: map, starting gold, base health and waves (every file is a level) |
