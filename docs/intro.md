# Project Introduction

## Overview

Godot Test 1 is a small Godot 4.5 C# prototype built to explore Godot's scene workflow, C# scripting model, and basic game state management.

AI-assisted learning prototype.

The project starts from a simple draggable icon and gradually expands into a small playable loop with a title screen, options panel, gameplay scene, goal condition, game over scene, and return-to-title flow.

## Motivation

This project was created as a focused learning prototype by a developer with Unity experience. The goal is not visual polish, but a clear and incremental exploration of how to build gameplay systems in Godot using C#.

The current implementation emphasizes:

- Scene switching
- AutoLoad-based global state
- C# scripts attached to Godot nodes
- UI and gameplay interaction
- Small but testable gameplay rules
- Git-based project hygiene

## Gameplay Loop

The current gameplay loop is:

1. Start from the main menu.
2. Optionally adjust the goal size.
3. Enter the gameplay scene.
4. Drag the icon around the screen.
5. Avoid touching the red danger border.
6. Move the icon fully into the green goal frame.
7. Hold it inside the goal for 5 seconds.
8. Clear the level or trigger game over.

The green goal frame changes color when the icon is correctly inside it. A circular countdown indicator appears near the goal while the timer is active. If the icon leaves the goal frame, the countdown resets.

## Scene Flow

The project currently uses three main scenes:

```text
MainMenu.tscn
-> node_2d.tscn
-> GameOver.tscn
```

`GameManager.cs` is registered as an AutoLoad singleton and owns the high-level scene flow.

Current flow methods include:

- `GoToMainMenu()`
- `StartGame()`
- `ShowGameOver()`
- `ChangeState(GameState nextState)`

This provides a simple foundation similar to a Unity-style `GameManager`, while using Godot's scene loading API.

## Core Systems

### GameManager

`GameManager.cs` manages:

- Current game state
- Scene switching
- Game over count
- Shared gameplay settings
- Goal size multiplier

The goal size multiplier is configured from the main menu and read by the gameplay scene when it builds the goal frame.

### Main Menu

`MainMenu.tscn` provides:

- Start button
- Options button
- Options overlay
- Goal size slider
- Goal size numeric input

The goal size can be adjusted from `1.01x` to `2.00x`, with a default of `1.10x`.

### Gameplay Scene

`node_2d.tscn` contains the current gameplay prototype:

- Draggable icon
- Red danger frame
- Green goal frame
- Return-to-title button
- Clear overlay
- Circular goal countdown timer

The icon only scales up while hovered. When dragged, it returns to normal size so the player can judge the hitbox more precisely.

### Game Over Scene

`GameOver.tscn` displays:

- Game over message
- Total game over count
- Back-to-title button

## Technical Notes

The project currently keeps most gameplay logic in `Node2d.cs`. This is acceptable for the current prototype stage, but future work should split reusable objects into their own scenes and scripts.

Likely next steps include:

- `Icon.tscn` / `Icon.cs`
- `GoalZone.tscn` / `GoalZone.cs`
- `DangerFrame.tscn`
- `LevelConfig` data

This would make the gameplay scene easier to extend and would reduce the amount of responsibility inside `Node2d.cs`.

## Level Design Direction

The current prototype uses one gameplay scene with configurable values. For future level design, the recommended direction is a hybrid approach:

```text
Game.tscn
  Shared gameplay logic, UI, and state handling

Level scenes or level data
  Per-level placement, obstacles, timing, and goal configuration
```

This keeps shared systems reusable while still allowing level-specific layout and design.

## Future Ideas

- Add a moving scan line inside the goal zone that resets the countdown
- Add patrol enemies that trigger game over on contact
- Add multiple level configurations
- Add a level select screen
- Add screenshots or GIFs to the README
- Improve visual style and UI consistency

## Current Status

This is an early gameplay prototype intended for learning, iteration, and portfolio documentation.
