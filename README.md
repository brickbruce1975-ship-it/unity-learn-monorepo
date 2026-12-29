# Unity Learn — Monorepo (All 6 Pathways)

[![code coverage](https://img.shields.io/endpoint?url=https://raw.githubusercontent.com/brickbruce1975-ship-it/unity-learn-monorepo/main/docs/coverage-badge.json)](docs/coverage-badge.json)

One repo containing code companions for **every Unity Learn pathway**: 375 curriculum items, 46 units/missions, 50+ C# scripts — each project below is a complete, openable Unity 6.3 LTS project with a tick-off curriculum tracker and one-click scene builders.

| Project | Pathway | Scripts | Curriculum | Highlights |
|---|---|---|---|---|
| `projects/essentials` | Unity Essentials (2 wks) | 5 | 27 items | Living-room scene: movement, collectibles, bouncy ball |
| `projects/junior-programmer` | Junior Programmer (12 wks) | 20 | 69 items | Car/animals/runner prototypes + **Unit 8 OOP practice suite** |
| `projects/game-development` | Game Development (12 wks) | 11 | 110 items | Roll-a-Ball + 2D flyer, NavMesh AI, GDD template |
| `projects/creative-core` | Creative Core (10 wks) | 6 | 94 items | Still-life builder, material/light/camera rigs |
| `projects/vr-development` | VR Development (6 wks) | 6 | 31 items | Haptics, scanner, balloon inflator, keypad door |
| `projects/mobile-ar` | Mobile AR (8 wks) | 4 | 44 items | Face-filter switcher, image tracking, plane placement |

## Unified launcher

```bash
python3 tools/launch.py            # interactive menu — pick a pathway, opens in Unity
python3 tools/launch.py list       # all projects + script/curriculum counts
python3 tools/launch.py open junior-programmer
python3 tools/launch.py path vr-development
python3 tools/launch.py unity-editor   # detect installed Unity versions
```

## Study plan

See **[docs/STUDY_PLAN.md](docs/STUDY_PLAN.md)** — per-pathway hour estimates (≈166–239 h total for all six), recommended order, phase checkpoints, and a sustainable weekly rhythm.

## How to use

1. Install **Unity 6.3 LTS** from [Unity Hub](https://unity.com/download).
2. Clone this repo, then either use the launcher above or **Unity Hub → Add → Add project from disk** on any folder under `projects/`.
3. In the Editor, use the **Unity Learn ▸ Build …** menu in each project to generate its playable scene, press Play, and follow along with the pathway on [learn.unity.com](https://learn.unity.com/pathways) — ticking off `docs/CURRICULUM.md` as you go.

VR and Mobile AR projects need a headset/phone plus their XR/AR packages (pre-listed in each `Packages/manifest.json`; setup steps in their READMEs).

## Junior Programmer Unit 8 — OOP practice (`projects/junior-programmer/Assets/Scripts/OOP/`)

| Concept (Unit 8) | Script |
|---|---|
| Encapsulation | `CharacterStats.cs` — private fields, clamped damage/heal, events |
| Abstraction | `Character.cs` (abstract base), `IDamageable.cs` (interface contract) |
| Inheritance + Polymorphism | `PlayerCharacter.cs`, `EnemyCharacter.cs`, `PolymorphismDemo.cs` |
| Data-driven design | `Weapon.cs` (ScriptableObject) |
| Generics + pooling (profiling) | `ObjectPool<T>.cs`, `ProfilerGuard.cs` |
| Events / decoupled UI | `HealthBarUI.cs` |

Menu **Unity Learn ▸ Build OOP Practice Arena** creates the demo scene (WASD + Space attacks, enemies aggro, **T** = battle round, **L** = roster).

---
Original companion code written to mirror the Unity Learn pathways; course content itself lives at learn.unity.com. Merged from the six standalone repos `unity-learn-essentials`, `unity-learn-junior-programmer`, `unity-learn-game-development`, `unity-learn-creative-core`, `unity-learn-vr-development`, `unity-learn-mobile-ar`.
