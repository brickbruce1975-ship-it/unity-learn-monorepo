# Junior Programmer — Code Companion

Complete C# for the [Junior Programmer pathway](https://learn.unity.com/pathway/junior-programmer) (Beginner · 12 weeks · +3000 XP) — the classic Create-with-Code prototypes, coded and commented:

| Unit | Scripts | Prototype |
|---|---|---|
| 1 Player Control | `PlayerController.cs`, `FollowPlayerCamera.cs`, `PlaneController.cs` | Drive a car on a floating road; Challenge: fly a plane |
| 2 Basic Gameplay | `TopDownPlayer.cs`, `MoveForward.cs`, `SpawnManager.cs`, `DetectCollisions.cs` | Feed the Animals — throw food, random stampede, game over |
| 3 Sound and Effects | `MoveLeft.cs`, `RepeatBackground.cs`, `PlayerJump.cs` | Endless runner with repeating background + jump (add AudioSource/particles in-scene) |
| 5 User Interface | `GameManagerScore.cs` | Score Text + game-over state |
| 7 Scene Flow & Data | `MainManager.cs` | Scene loading + JSON best-score persistence |

Full tick-off list of all 124+ tutorials/quizzes: [docs/CURRICULUM.md](docs/CURRICULUM.md).

## Run it in Unity

1. Install **Unity 6.3 LTS** via [Unity Hub](https://unity.com/download); **Add → Add project from disk**, pick this folder, let it import.
2. Menu **Unity Learn → Build Unit 1 Car Scene** (or **Build Unit 2 Animals Scene**). Each saves a playable scene under `Assets/Scenes/`.
3. Press **Play**: Unit 1 — **WASD/arrows** drive, camera follows. Unit 2 — **←/→** move, **Space** throws food, **S** spawns an animal manually.

## Learn alongside

Work through the pathway missions on Unity Learn for the step-by-step lessons, challenges (Play Fetch, Mod the Cube) and labs; use these files as the reference implementation and experiment with the Inspector variables (`speed`, `turnSpeed`, `spawnInterval`, …) the way the lessons teach.
