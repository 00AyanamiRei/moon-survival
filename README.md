# Moon Survival

A sci-fi survival game prototype built with Unity. Explore the lunar environment, collect all required energy crystals, avoid hostile aliens, and reach the portal before time runs out.

# Energy Collector (Moon Survival)

**[Play in Browser on itch.io](https://00ayanamirei.itch.io/energy-collector)**

## Gameplay

- Collect the required number of crystals to activate the exit portal.
- A countdown limits the duration of each run.
- Patrolling aliens detect and chase the player within range.
- Alien attacks apply knockback to the player's Rigidbody.
- Falling below the playable area respawns the player.
- Entering the portal after all crystals are collected wins the game.
- Running out of time ends the run.

## Difficulty Levels

| Difficulty | Time | Aliens | Alien Speed | Damage Multiplier | Crystals |
| --- | ---: | ---: | ---: | ---: | ---: |
| Easy | 120 seconds | 2 | 0.5x | 0.5x | 4 |
| Normal | 60 seconds | 3 | 1.0x | 1.0x | 6 |
| Hard | 55 seconds | 3 | 1.2x | 1.2x | 7 |
| Nightmare | 45 seconds | 4 | 1.6x | 1.5x | 8 |

The selected difficulty is stored with `PlayerPrefs`.

## Controls

| Action | Control |
| --- | --- |
| Move | WASD |
| Jump | Space |
| Sprint | Shift |

## Requirements

- Unity Editor `6000.3.11f1`
- Universal Render Pipeline
- Unity Input System
- TextMesh Pro

The project dependencies are declared in `Packages/manifest.json`.

## Getting Started

1. Clone or download the repository.
2. Open the repository root in Unity Hub.
3. Select Unity Editor `6000.3.11f1`.
4. Open `Assets/Scenes/MenuScene.unity`.
5. Enter Play Mode.

The build scene list contains:

- `Assets/Scenes/MenuScene.unity`
- `Assets/Scenes/MainScene.unity`

## Project Structure

- `Assets/Scripts/Player/` - player movement and player-related logic
- `Assets/Scripts/Collectibles/` - crystal behavior and collection effects
- `Assets/Scripts/Alien/` - alien patrol, detection, pursuit, and attack behavior
- `Assets/Scripts/Environment/` - obstacles and moving environment objects
- `Assets/Scripts/Game/` - game state, difficulty, spawning, timers, and UI coordination
- `Assets/Scripts/Portal/` - portal activation and completion logic
- `Assets/Scripts/UI/` - menu and difficulty selection
- `Assets/Scenes/` - menu and gameplay scenes
- `Assets/Prefabs/` - reusable gameplay objects
- `Assets/Stylized_Astronaut/` - astronaut character assets
