TimeSlip — Version One

A fast-paced SNES-style trench-dodging prototype built in Unity.
Version One focuses purely on the core gameplay loop:

Fly a ship down a scrolling corridor

Avoid bouncing obstacles

Die instantly on collision

Press R to restart

This version is intentionally minimal, stable, and serves as the foundation for future iterations.

Gameplay Overview

You control a small ship flying through a narrow corridor with walls on both sides.
Obstacles bounce around unpredictably inside the corridor.
If you hit anything — walls or obstacles — the ship is destroyed and the game freezes.

Controls

Action	Keyboard	Gamepad
Move	WASD / Arrow Keys	Left Stick
Restart	R	(none)
Features (Version One)
Core Systems

Player movement using Unity’s Input System

Xbox controller and keyboard support

Continuous wall scrolling to simulate forward movement

Environment

Black background + SNES-style side walls

Walls are physical barriers and lethal on contact

Obstacles

Small and medium variants

Random initial direction

Bounce off walls and off each other

Always move at constant speed

Tagged Hazard – hitting them kills the player

Game Manager

Ensures the game always starts unpaused

Press R to reset the scene

Console logs reason for death (“GAME OVER: hit WallName”)

Project Structure
TimeSlip_V1
│
├── Assets
│   ├── Prefabs
│   ├── Scripts
│   │   ├── PlayerController.cs
│   │   ├── Obstacle.cs
│   │   ├── ObstacleSpawner.cs
│   │   ├── ScrollingWall.cs
│   │   ├── GameManager.cs
│   ├── Sprites
│   ├── Scenes
│   │   ├── GameScene_V1.unity
│   └── Version1_Notes.txt
│
├── ProjectSettings
├── Packages
└── .gitignore

Limitations (Intentional for V1)

To keep Version One focused, these features are not included yet:

Score or survival timer

Proper physics reflection / realistic bounce

Time-slip mechanic

Animations or particles

UI (game over screen, start screen, pause screen)

Audio

Touchscreen controls for Android

Difficulty scaling or procedural corridors

These are planned for Version Two and beyond.

Roadmap
Version Two (Planned)

Improved bounce physics

Score system (survival time)

Visual “Game Over” banner

Basic UI + start screen

Cleaner movement for player

Touch controls (virtual joystick)

Preliminary Time-Slip mechanic:

Slow motion toggle

Time meter

Visual distortion pulse

Future Versions

Powerups

Enemy ships or hazards

Particle effects & animations

Procedural corridor width changes

Background parallax

Sound effects and music

Building / Running the Project
In Unity

Open Unity (2021+ recommended)

Load the project folder

Open GameScene_V1.unity

Hit Play

Controls

Move: WASD / Arrow Keys / Left Stick

Restart: R

Android Builds

Switch platform to Android under Build Settings — Version One works on Android but does not yet have touch controls (V2 item).

Version Tag

This repo includes a git tag:

v1.0 – TimeSlip Core Prototype


Use this to always return to a stable, simple version before starting new iterations.

Credits

Created by Jason Ingram
Pixel placeholder art used temporarily for early prototyping.
Built using the Unity Engine.