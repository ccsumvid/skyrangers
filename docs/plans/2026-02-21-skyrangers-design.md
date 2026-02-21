# Sky Rangers — Game Design Document
**Date:** 2026-02-21
**Status:** Approved

---

## Overview

Sky Rangers is a top-down aerial combat mobile game for iOS and Android, built in Unity. Players select a bird, each with unique passive stats, and fly through 25 levels across 5 worlds, defeating enemy formations to complete missions.

---

## Platform

- **Engine:** Unity
- **Target:** iOS and Android (mobile)
- **Controls:** Virtual joystick (movement) + auto-fire combat

---

## Scene Flow

```
OpeningScreen → BirdSelectionScene → LevelSelectScene → GameplayScene
```

A `GameManager` singleton persists across scenes, storing:
- Selected bird
- Current level progress
- Stars earned per level

---

## Birds

Each bird has passive stats that persist throughout gameplay. No active abilities.

| Bird | HP | Speed | Damage | Fire Rate | Passive Trait |
|---|---|---|---|---|---|
| Eagle | 150 | Medium | High (20/shot) | 0.5s | Enemies within 3 units move 30% slower |
| Hummingbird | 80 | Fast (1.5x) | Medium (12/shot) | 0.25s | 2x fire rate |
| Owl | 100 | Medium | Medium (15/shot) | 0.5s | Enemy detection range reduced by 50% |

---

## Gameplay

### Movement
- Virtual joystick at bottom-left of screen
- Bird moves in all 8 directions
- Camera follows the player's bird

### Combat
- Bird auto-fires a projectile toward the nearest enemy every N seconds (N = fire rate)
- Enemies move toward the player and shoot back
- Mission ends in **victory** when all enemies are defeated
- Mission ends in **failure** when bird HP reaches 0

### Scoring (Stars)
Stars awarded per level (1-3):
- 1 star: Completed the level
- 2 stars: Completed with >50% HP remaining
- 3 stars: Completed with >75% HP remaining

---

## Level Structure

**25 levels total: 5 worlds x 5 levels each**

Levels unlock sequentially within and across worlds.

### World 1 — Sky Fields
Open sky terrain. Tutorial mechanics. Basic drone enemies.
- 1-1: Tutorial (movement, combat basics)
- 1-2: Patrol drones
- 1-3: Formation attack
- 1-4: Moving enemies
- 1-5: World boss (Drone Commander)

### World 2 — Storm Zone
Stormy skies. Faster enemies. Moving lightning cloud obstacles.
- 2-1 through 2-4: Escalating enemy speed and numbers
- 2-5: World boss (Storm Eagle)

### World 3 — Enemy Fortress
Dense enemy formations. Turret enemies that don't move.
- 3-1 through 3-4: Turrets + moving drones
- 3-5: World boss (Fortress Guardian)

### World 4 — Thunder Peaks
Electric hazard zones on map. Contact causes damage. Fast bosses.
- 4-1 through 4-4: Electric zones + fast enemies
- 4-5: World boss (Thunder Hawk)

### World 5 — The Stratosphere
Hardest world. All enemy types combined. Final boss.
- 5-1 through 5-4: Mixed elite enemies
- 5-5: Final boss (Sky Overlord)

---

## Enemies

### Basic Drone
- HP: 30
- Speed: Slow
- Behavior: Move toward player, shoot every 2s

### Fast Drone
- HP: 20
- Speed: Fast
- Behavior: Strafe around player, shoot every 1.5s

### Turret
- HP: 60
- Speed: Stationary
- Behavior: Rotate to face player, shoot every 1s

### Boss (per world)
- HP: 300-500 (scales per world)
- Unique attack patterns per boss
- Drops 3-star reward if defeated without taking damage

---

## Technical Architecture

### Scripts

| Script | Purpose |
|---|---|
| `GameManager.cs` | Singleton, persists across scenes, stores game state |
| `BirdData.cs` | ScriptableObject defining bird stats |
| `BirdSelection.cs` | (exists) Bird selection UI logic |
| `OpeningScreen.cs` | (exists) Opening screen, start button |
| `LevelSelect.cs` | Level grid UI, star display, unlock logic |
| `PlayerController.cs` | Joystick input, bird movement, auto-fire |
| `EnemyController.cs` | Enemy AI, movement, shooting |
| `ProjectileController.cs` | Projectile movement and collision |
| `LevelManager.cs` | Wave/enemy spawning, win/lose detection |
| `UIManager.cs` | In-game HUD (HP bar, pause, win/lose screen) |

### Data Flow

1. Player selects bird → `GameManager.SelectedBird` set
2. Player selects level → `GameManager.CurrentLevel` set
3. `LevelManager` spawns enemies for current level
4. `PlayerController` reads bird stats from `GameManager.SelectedBird`
5. On win/lose → `GameManager` updates stars, `UIManager` shows result screen

---

## Out of Scope (v1)

- Multiplayer / PvP
- In-app purchases / monetization
- Bird upgrades or progression
- Cutscenes or story
- Sound design (placeholder audio only)
