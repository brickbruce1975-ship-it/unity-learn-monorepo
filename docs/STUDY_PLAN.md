# Unity Learn — Complete Study Plan (All 6 Pathways)

One plan for the whole monorepo: **375 curriculum items across 46 units/missions** in 6 pathways. Estimates blend Unity's own published durations (weeks/XP on each pathway page) with per-item averages from the trackers in `projects/*/docs/CURRICULUM.md`.

## Time estimates at a glance

| # | Pathway | Unity's estimate | Items | Realistic hours* | Pace @ 5 h/wk |
|---|---|---|---|---|---|
| 1 | Unity Essentials | 2 weeks · +600 XP | 27 | **6–9 h** | ~2 weeks |
| 2 | Junior Programmer | 12 weeks · +3000 XP | 69 | **45–65 h** | ~10–13 weeks |
| 3 | Game Development | 12 weeks · +600 XP | 110 | **40–55 h** | ~8–11 weeks |
| 4 | Creative Core | 10 weeks · +3000 XP | 94 | **30–45 h** | ~6–9 weeks |
| 5 | VR Development | 6 weeks · +600 XP | 31 | **20–30 h** | ~4–6 weeks |
| 6 | Mobile AR Development | 8 weeks · +600 XP | 44 | **25–35 h** | ~5–7 weeks |
| | **Total** | | **375** | **≈166–239 h** | **≈33–48 weeks @ 5 h/wk** |

\* "Realistic hours" = tutorial time + hands-on coding/scene time + quizzes/labs. Unity's week figures assume a steady study habit; the hour ranges are what completing every item (including challenges/labs) typically takes a beginner. At **10 h/week** the full set fits in ~17–24 weeks; at **2 h/week**, ~83–120 weeks — pick a pace and protect it.

## Recommended order (prerequisites baked in)

```
1. Unity Essentials ──► 2. Junior Programmer ──► 3. Game Development (cert prep)
        │                       │
        └──────► 4. Creative Core (no-code art track, parallel OK after #1)
        └──────► 5. VR Development (needs #1 + basic code from #2 for Mission 4)
        └──────► 6. Mobile AR (needs #1; device required)
```

Essentials first is mandatory — every other pathway assumes it. Junior Programmer before Game Development if you want the coding depth; Creative Core can run in parallel with Junior Programmer (it's the art/VFX counterpart).

## Phase plan

### Phase 0 — Setup (1 evening)
- Install Unity Hub + Unity 6.3 LTS; clone this monorepo; open each project once via `python3 tools/launch.py` to let packages import.
- Create your Unity ID; claim the free Student/Educator plan if eligible.

### Phase 1 — Unity Essentials (~1–2 weeks @ 5 h/wk)
Units: Editor Essentials → 3D Essentials → Audio Essentials → Programming Essentials → 2D Essentials → Publishing Essentials.
Repo: `projects/essentials` — menu **Unity Learn → Build Living Room Scene**, drive the vacuum with WASD, collect the gems.
✅ Checkpoint: you can navigate the Editor, move/rotate objects, add a Rigidbody + script, and publish a WebGL build.

### Phase 2 — Junior Programmer (~10–13 weeks @ 5 h/wk) — the coding core
Units: Player Control → Basic Gameplay → Sound and Effects → Gameplay Mechanics → User Interface → Publishing → Scene Flow & Data → **OOP Principles**.
Repo: `projects/junior-programmer` — build the Unit 1 car scene and Unit 2 animals scene; finish with **Unit 8 OOP practice** (`Assets/Scripts/OOP/`, menu **Build OOP Practice Arena**): encapsulation (`CharacterStats`), abstraction (`Character`, `IDamageable`), inheritance/polymorphism (`PlayerCharacter`/`EnemyCharacter`/`PolymorphismDemo`), generics + pooling (`ObjectPool<T>`), events (`HealthBarUI`), profiling (`ProfilerGuard`).
✅ Checkpoint: portfolio-ready prototypes + the Unit 8 "Programming theory in action" submission.

### Phase 3 — Game Development (~8–11 weeks @ 5 h/wk) — ship a real game
Missions: Get started → 3D Roll-a-Ball → 2D game → Planning/GDD → Audio → VFX → UI → Animation → Materials → Lighting → Iterate → Certification prep.
Repo: `projects/game-development` — both prototype games build from the menu; fill in `docs/GAME_DESIGN_DOCUMENT.md` during the planning mission and apply every later unit to *your* game.
✅ Checkpoint: a polished, published game + Unity Certified Associate: Game Developer exam readiness.

### Phase 4 — Creative Core (~6–9 weeks @ 5 h/wk) — art direction track
Units: Intro → Shaders & Materials → Lighting → Animation → VFX → Cameras → Post-processing → Audio → UI → Prototyping.
Repo: `projects/creative-core` — still-life builder + material/light/camera scripts to experiment with live.
✅ Checkpoint: guided project demonstrating materials, lighting, VFX and camera work.

### Phase 5 — VR Development (~4–6 weeks @ 5 h/wk) — needs a headset
Missions: VR Basics (locomotion, grabbing, sockets) → Events & Interactions (audio/haptics, ray interactors) → Ergonomics & Optimization → Custom VR (scanner, balloon inflator, escape room).
Repo: `projects/vr-development` — import XRI samples, build the escape-room test scene, deploy via OpenXR.
✅ Checkpoint: comfortable, 72+ fps VR app with custom coded interactions.

### Phase 6 — Mobile AR (~5–7 weeks @ 5 h/wk) — needs a phone
Units: Get started → basic face filter → interactive face filter → marker-based AR → plane detection → experience design.
Repo: `projects/mobile-ar` — AR starter scene builder; `FaceFilterSwitcher` is the code version of the Visual Scripting glasses app.
✅ Checkpoint: deployed iOS/Android AR app with tracking + UI.

## Weekly rhythm that works

- **3 sessions/week × ~1.5–2 h**: one tutorial block, one build-along block in the matching repo project, one review/challenge block.
- End every session by ticking items in that project's `docs/CURRICULUM.md` and committing to Git (this monorepo is your lab notebook — commit early, commit often).
- **Rule of thumb per item:** tutorials ≈10–20 min, labs/challenges ≈45–90 min, quizzes ≈10 min. Budget accordingly and don't skip labs — they're where the skills stick.

## Milestones (XP badges)

| Milestone | After | Badge |
|---|---|---|
| Editor-confident creator | Phase 1 | Unity Essentials (+600 XP) |
| Job-ready junior programmer | Phase 2 | Junior Programmer (+3000 XP) |
| Published game dev + cert-ready | Phase 3 | Game Development (+600 XP) |
| Real-time 3D artist | Phase 4 | Creative Core (+3000 XP) |
| VR developer | Phase 5 | VR Development (+600 XP) |
| AR developer | Phase 6 | Mobile AR (+600 XP) |
