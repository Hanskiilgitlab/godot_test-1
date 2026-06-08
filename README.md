# Godot Test 1

A small Godot 4.5 C# prototype focused on scene flow, drag interaction, configurable goal mechanics, and simple game state management.

AI-assisted learning prototype.

This project is built as a learning and portfolio-friendly prototype by a developer with Unity experience exploring Godot's scene and scripting workflow.

## Features

- Main menu scene
- Options panel
- Adjustable goal size from `1.01x` to `2.00x`
- Draggable icon with hover scaling
- Red danger border that triggers game over
- Green goal zone with 5-second hold countdown
- Circular countdown indicator
- Level clear overlay
- Game over scene with game over counter
- Return-to-title flow

## Tech Stack

- Godot 4.5 Mono
- C#
- .NET 8
- Git / GitHub

## How to Run

1. Install Godot 4.5 Mono.
2. Clone this repository.
3. Open `project.godot` with Godot.
4. Build the C# project from Godot or with:

```powershell
dotnet build
```

5. Run the project.

## Gameplay

Drag the icon into the green goal zone and keep it there for 5 seconds.

Touching the red border triggers game over. The goal size can be adjusted from the options menu before starting the game.

## Project Structure

- `GameManager.cs`  
  Global game state, scene switching, shared settings, and game over count.

- `MainMenu.tscn` / `MainMenu.cs`  
  Title screen and options panel.

- `node_2d.tscn` / `Node2d.cs`  
  Main gameplay scene, drag interaction, danger border, goal logic, and clear overlay.

- `GameOver.tscn` / `GameOver.cs`  
  Game over screen and counter display.

- `GoalTimerView.cs`  
  Custom circular countdown UI.

## Documentation

- [Project Introduction](docs/intro.md)

## Current Status

Prototype / learning project.

## Future Plans

- Split gameplay objects into reusable scenes
- Add level configuration data
- Add enemies or obstacle mechanics
- Improve UI styling
- Add screenshots or GIFs
