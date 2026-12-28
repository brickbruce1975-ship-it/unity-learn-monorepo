# Game Development — Code Companion

Code for the [Game Development pathway](https://learn.unity.com/pathway/game-development) (Beginner · 12 weeks · +600 XP) — the pathway that takes you from two prototype games to a polished, publishable final game and Unity Certified Associate prep:

| Unit | Scripts |
|---|---|
| 2 · Basic 3D game (Roll-a-Ball) | `RollBallPlayer.cs`, `CameraFollow.cs`, `Pickup.cs`, `ScoreCounter.cs`, `EnemyChase.cs` (NavMesh AI) |
| 3 · Basic 2D game | `Player2D.cs`, `Obstacle2D.cs` (random size/speed/direction), `GameManager2D.cs` (score + restart) |
| 5 · Audio | `AudioTrigger.cs` (dynamic/3D sound effects) |
| 6–11 · VFX, UI, Animation, Materials, Lighting, Iterate | Done in-editor — see the curriculum tracker; attach `Pickup.collectParticles` / `collectSound` to wire Unit 5–6 effects into the ball game |

Full tick-off list of every mission/tutorial/quiz: [docs/CURRICULUM.md](docs/CURRICULUM.md). Also includes a [Game Design Document template](docs/GAME_DESIGN_DOCUMENT.md) for Unit 4 (Planning a game).

## Run it in Unity

1. Install **Unity 6.3 LTS** via [Unity Hub](https://unity.com/download); **Add → Add project from disk**, pick this folder, let it import.
2. Menu **Unity Learn → Build Roll-a-Ball Scene** (or **Build 2D Flyer Scene**), then press **Play** — **WASD/arrows** roll/steer; collect all 12 pickups to win.
3. For `EnemyChase`, select the ground, open **Window → AI → Navigation**, and click **Bake** once, then add the component to an enemy cube.

## Learn alongside

Follow the pathway on Unity Learn mission-by-mission (audio, VFX, UI, animation, materials/shaders, lighting, certification prep). Use these scripts as the reference implementation for your own game — the pathway's core loop is: prototype → GDD → apply each new skill system to *your* game.

## 🎓 Study & certification prep

This pathway targets the **Unity Certified Associate: Game Developer** exam (100 questions / 90 min / 500 of 700 to pass):

- **[docs/CERTIFICATION_PREP_GUIDE.md](docs/CERTIFICATION_PREP_GUIDE.md)** — domain-by-domain map (all 5 UCA sections → missions → repo scripts), 12-week study plan, pacing strategy, and the high-yield contrasts the exam loves.
- **[docs/UCA_PRACTICE_QUIZ.md](docs/UCA_PRACTICE_QUIZ.md)** — 20-question timed practice quiz with answer key.
