# Orpheus Unreturned

A Unity 3D action-adventure game with enemy AI, stamina-based combat, and multi-scene level flow.

## Overview

Explore environments, fight enemies with melee combat, and manage stamina during encounters. Enemies use a state-machine AI (patrol → chase → attack) built on Unity NavMesh. Multiple enemy types (skeleton, shadow) extend a shared base controller. Includes main menu, pause system, teleport transitions, and trigger-based enemy spawning.

## Tech Stack

- **Engine:** Unity 6 (6000.3.10f1)
- **Render Pipeline:** Universal Render Pipeline (URP)
- **AI:** Unity NavMesh, Animator state machines
- **Camera:** Cinemachine
- **Input:** Unity Input System

## Code Highlights

| Script | Responsibility |
|--------|----------------|
| `GameManagerScript` | Global game state (menu, playing, paused, game over) |
| `Entity` / `EntitySO` | Shared health/damage base class and ScriptableObject data |
| `PlayerController` | Movement, stamina, combat input |
| `EnemyController` | NavMesh AI state machine (patrol, chase, attack, death) |
| `SkeletonEnemyController` / `ShadowEnemyController` | Enemy-specific behavior |
| `EnemySpawnTriggerController` / `Spawner` | Trigger-based enemy spawning |
| `Teleport` / `BeforeTeleportCameraController` | Scene transitions with camera handoff |

## Repository Note

This repo contains **source code only** for portfolio purposes. Art assets, audio, animations, and third-party packages are not included.

## Author

Ogulcan Ismik
