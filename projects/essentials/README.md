# Unity Essentials — Code Companion

Code for the [Unity Essentials pathway](https://learn.unity.com/pathway/unity-essentials) (Foundational · 2 weeks · +600 XP): Editor, 3D, Audio, Programming, 2D and Publishing essentials, learned room-by-room in a house.

## What's inside

| Script | Mission | What it does |
|---|---|---|
| `Assets/Scripts/PlayerMovement.cs` | Programming Essentials | WASD/arrows drive a Rigidbody character |
| `Assets/Scripts/RotatingCollectible.cs` | Programming Essentials | Spins a collectible around Y |
| `Assets/Scripts/Collectible.cs` | Programming Essentials | Trigger pickup + particle burst, then destroy |
| `Assets/Scripts/BouncyBall.cs` | 3D Essentials | Physics material with bounce + launch impulse |
| `Assets/Editor/SceneBuilder.cs` | All units | One-click living-room scene (menu below) |

Full tick-off list of every tutorial/quiz in the pathway: [docs/CURRICULUM.md](docs/CURRICULUM.md).

## Run it in Unity

1. Install **Unity 6.3 LTS** from [Unity Hub](https://unity.com/download), then **Add → Add project from disk** and pick this folder. Let it import (first open takes a few minutes).
2. In the Editor menu choose **Unity Learn → Build Living Room Scene**. It creates and opens `Assets/Scenes/EssentialsRoom.unity`.
3. Press **Play**. Drive with **WASD / arrow keys**, roll into the gems to collect them, and watch the bouncy ball.

## Learn alongside

Follow the pathway on Unity Learn for the guided steps (install, editor navigation, furniture/prefabs, audio soundscape, 2D room, publishing). This repo gives you the finished, commented code for each mission so you can compare, tweak values in the Inspector, and extend the challenges ("More things to try").

Audio Essentials is done in-editor (Audio Sources on the kitchen scene) — see the curriculum tracker for that unit's tutorials.
