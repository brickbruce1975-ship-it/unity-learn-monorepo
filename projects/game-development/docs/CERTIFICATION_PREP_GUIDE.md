# Game Development Pathway — Study & Certification Prep Guide

**Pathway:** [Game Development](https://learn.unity.com/pathway/game-development) (Beginner · 12 weeks · +600 XP) · **Target exam:** Unity Certified Associate (UCA): Game Developer

This guide maps every pathway mission to (a) what to study, (b) the repo code to practise with, and (c) the UCA exam domains it satisfies — so by the end of the pathway you have a shipped game *and* exam readiness.

---

## 1. The exam at a glance (verify before booking)

| Fact | Detail |
|---|---|
| Format | **100 multiple-choice questions, 90 minutes** (~54 s/question — pace matters) |
| Scoring | Scaled **200–700; 500 to pass** (≈70% correct) |
| Provider | Pearson VUE / Certiport test centres or online proctoring |
| Official prep | [UCA Game Developer](https://unity.com/products/unity-certifications/associate-game-developer) + [UCA Certification Prep Course on Unity Learn](https://learn.unity.com/course/uca-game-developer-certification-prep-course) (~19 h courseware) |
| Prerequisites (Unity's words) | Can build complex games in C# · have built a game for publication · understand end-to-end production · confident debugging/iterating |

> ⚠️ Always confirm current format, price and domains on Unity's certification page before booking — exams are revised periodically. The domain map below is built from the current published objectives (see §7 sources).

## 2. UCA exam domains → pathway missions → repo code

The exam is organised in five objective sections. Use this table as your master checklist: tick a domain only when you can *explain it without looking* and *do it in the Editor*.

### Domain 1 — Working in the Game Industry
*Industry awareness, employment preparedness, game art principles, game design principles*

| Exam objective | Study in pathway | Practise in repo |
|---|---|---|
| Job titles, production phases, AAA vs indie, publishers, AI use | Mission 4 (Planning) · Mission 11 (Iterate/production cycle) | `docs/GAME_DESIGN_DOCUMENT.md` §6 milestones |
| NDA, copyright, trademark, IP | Mission 4 · Creative Core intro (copyright unit) | — (know the definitions cold) |
| Constructive criticism, collaboration, pair programming | Mission 11 | — |
| Character/environment design, colour theory, LOD, greyboxing, 2D/3D/2.5D, orthographic/isometric | Mission 9 (Materials) · Mission 3 (2D) | Still-life/greybox your Roll-a-Ball arena first, dress it later |
| Player perspective, mechanics, genres, gameplay loop, digital vs analog controls | Mission 4 (Game Design/Genres/Platforms) | Fill GDD §2–3 before building |

### Domain 2 — Unity Fundamentals
*Hub, Editor interface, GameObjects, materials, prefabs/ScriptableObjects/scenes, Input System, Gaming Services*

| Exam objective | Study in pathway | Practise in repo |
|---|---|---|
| Unity Hub: installs, licences, modules, project management | Mission 1 | Open all 6 monorepo projects via `tools/launch.py` |
| Editor: Hierarchy/Inspector/Project/Scene/Console, Gizmos, Package Manager, Build Profiles, Project Settings | Mission 1 · Mission 7 (UI) | Rebuild any builder scene by hand once |
| GameObjects: Layers, Tags, Transforms, parenting, built-in types | Missions 1–2 | `SceneBuilder.cs` — read how it parents/scales objects |
| URP/Lit materials: Surface Options/Inputs, Detail Inputs | Mission 9 | `Pickup.cs` materials; Creative Core still life |
| Prefabs (incl. variants/nested), ScriptableObjects, import settings, Sprite Editor/9-slicing, Asset Store | Missions 2–3 · Mission 9 | Make the 2D obstacle a prefab; Junior Programmer `Weapon.cs` is your ScriptableObject model |
| Input System: action maps, actions, callbacks (`WasPressedThisFrame()`, `IsPressed()`) | Mission 2–3 (legacy input in tutorials — learn the new Input System API too, the exam asks it) | `RollBallPlayer.cs` — then rewire one action via Input Actions asset |
| Gaming Services: Ads, Build Automation, DevOps Version Control, LiveOps, Multiplayer | Mission 11 (Explore Unity Gaming Services) | This repo's GitHub Actions CI is the DevOps mindset applied |

### Domain 3 — Essential Unity Systems
*Physics, navigation, audio, animation, UI*

| Exam objective | Study in pathway | Practise in repo |
|---|---|---|
| Physics: colliders, triggers, Raycast, Rigidbody, Collision Layer Matrix, 2D vs 3D physics | Mission 2 · Mission 3 | `RollBallPlayer.cs` (Rigidbody forces), `Pickup.cs` (triggers), `Obstacle2D.cs` (2D) |
| Navigation: NavMesh agents/surface, obstacle avoidance, Max Slope, Bake settings | Mission 2 (Adding AI Navigation) | `EnemyChase.cs` — bake the NavMesh, tune agent speed/stopping distance |
| Audio: sources/listener, clips, looping, volume, Mixers, reverb zones, spatialisation, file types | Mission 5 | `AudioTrigger.cs` — pitch-randomised dynamic SFX; add an AudioMixer group |
| Animation: Animator Controller states (Default/Any State), parameters, transitions/conditions | Mission 8 | Attach an Animator to a pickup/enemy; drive with `SetTrigger` |
| UI: Canvas, Rect Transform, anchors, TextMesh Pro, buttons/sliders/images; UI Toolkit | Mission 7 | `ScoreCounter.cs` — rebuild with anchors + TMP, add a pause menu |

### Domain 4 — Scene Composition and Rendering
*Scene tools, VFX/post-processing, lighting/GI*

| Exam objective | Study in pathway | Practise in repo |
|---|---|---|
| ProBuilder, Terrain tools, Tilemaps + terrain settings | Missions 9–10 (scene building) | Greybox the arena with ProBuilder shapes |
| Particles & post-processing: emitters, settings-by-result, Volume profiles | Mission 6 | `Pickup.collectParticles` — environmental + burst systems |
| Lighting: GI, baked lightmaps + Lightmap UVs, realtime vs baked, shadow types, light types (directional/point/spot/area), cookies, culling masks, light/reflection probes | Mission 10 | Bake your arena; add a light probe + reflection probe; compare |

### Domain 5 — Programming in Unity
*C# purpose & lifecycle, Input System API, debugging*

| Exam objective | Study in pathway | Practise in repo |
|---|---|---|
| MonoBehaviour lifecycle (Awake → OnEnable → Start → Update → FixedUpdate → LateUpdate → OnDestroy), methods/variables, public vs private, `[SerializeField]`/`[Tooltip]`/`[Header]`, Transform/Vector3/Quaternion, deltaTime, GetComponent | Missions 2–3 + Junior Programmer Units 1–2, 7–8 | Every script in `Assets/Scripts/` — annotate each lifecycle method you use |
| Input System Action API in code | Mission 2–3 (bridge) | Rewire `Player2D` to `InputAction` callbacks |
| Debugging: errors vs warnings, `Debug.Log`, Console settings | Mission 4 (troubleshooting) · Mission 11 | Break `EnemyChase` on purpose (no baked NavMesh) and read the warning |

---

## 3. Week-by-week study plan (12 weeks @ ~4–5 h/week ≈ 50 h)

Assumes Unity Essentials done first. Each week = pathway mission + repo build + exam-domain note.

| Week | Pathway mission | Repo deliverable | Exam focus |
|---|---|---|---|
| 1 | Get started in Unity | Hand-build (no builder) a primitive structure; open monorepo projects | Domain 2: Hub/Editor |
| 2 | Create a basic 3D game (Roll-a-Ball) | Playable ball game; add NavMesh enemy | Domains 2, 3 (physics/nav), 5 (lifecycle) |
| 3 | Create a basic 2D game | Flyer with random obstacles; publish WebGL | Domains 2 (prefabs/sprites), 3 (2D physics) |
| 4 | Planning a game | Completed GDD for *your* game; Git workflow habit | Domain 1 (design/industry) |
| 5 | Audio | Soundscape pass on your game (music + dynamic + 3D SFX) | Domain 3 (audio) |
| 6 | Visual effects | Burst + environmental particles; one post-processing volume | Domain 4 (VFX) |
| 7 | User interfaces | Title/score/pause UI with anchors + TMP; world-space UI challenge | Domain 3 (UI) |
| 8 | Animation | Animator controller: states, transitions, parameters | Domain 3 (animation) |
| 9 | Shaders & Materials | Still-life challenge; URP/Lit surface/detail inputs mastered | Domains 2, 4 (materials) |
| 10 | Lighting | Baked GI + probes + shadows pass on your game | Domain 4 (lighting/GI) |
| 11 | Iterate on your game | Production-cycle review; Gaming Services tour; pro tips | Domains 1, 2 (services) |
| 12 | Prepare for certification + publishing | Final build published; mock-exam week (see §4) | All domains — timed practice |

**Time-saving rule:** the pathway's "Add X to your game" tutorials are the whole point — never do the sample-scene version *and* your-game version at full length. Do the sample once, then apply.

## 4. Certification sprint (final 2–3 weeks, overlaps Week 12)

1. **Gap hunt (2 h):** Work the domain table in §2. For each objective write one sentence explaining it aloud. Any sentence you can't finish = study target.
2. **Unity's official prep (parallel):** Complete the [UCA Certification Prep Course](https://learn.unity.com/course/uca-game-developer-certification-prep-course) on Unity Learn; redo any pathway quiz you scored <80% on (trackers in `docs/CURRICULUM.md`).
3. **Timed mocks (3 × 90 min):** 100 questions in 90 minutes, no notes. Review every miss by domain; re-drill that domain in the repo (e.g. missed physics → rebuild `Pickup` collision matrix exercise).
4. **Editor fluency drills (30 min/day):** From memory — create a prefab variant, set up an Input Action map, bake a NavMesh, bake a lightmap with probes, slice a spritesheet with 9-slicing. The exam is multiple-choice, but hands-on fluency is what makes the right answer obvious.
5. **Book the exam** once two consecutive mocks score ≥70% (aim ≥75% for margin).

### Pacing strategy for exam day
- 100 questions / 90 min → **target 45 s per question**; flag-and-return anything taking >90 s.
- First pass: answer everything you know cold. Second pass: flagged questions. Never leave blanks — there's no penalty beyond a wrong answer.
- Read for keywords: *"trigger vs collision"*, *"FixedUpdate vs Update"*, *"baked vs realtime"*, *"prefab variant vs nested"* — the exam loves these contrasts (see §5).

## 5. High-yield contrasts (the exam's favourite traps)

| Contrast | Know this |
|---|---|
| Update vs FixedUpdate vs LateUpdate | Rendering/gameplay logic → Update; physics → FixedUpdate; camera follow → LateUpdate |
| Collision vs Trigger | Colliders collide physically; triggers (`isTrigger`) fire `OnTriggerEnter` with no physical response — pickups use triggers |
| Prefab variant vs nested prefab | Variant inherits from a base prefab and overrides properties; nested = prefab inside a prefab instance |
| Baked GI vs Realtime lighting | Baked precomputes lightmaps (static, cheap at runtime); realtime updates every frame (dynamic, costly) |
| Lightmap UVs | Baked GI needs a second UV channel — bad UVs = smeared light leaks |
| AudioSource vs AudioListener | Source *plays* sound in 3D space; Listener (on the camera) *hears* it; Mixers route/groups volume |
| NavMeshAgent vs NavMeshObstacle | Agents move along the mesh; obstacles carve dynamic holes in it |
| Default State vs Any State | Default = state entered on Animator start; Any State can transition from anywhere (conditions still apply) |
| Anchor vs Pivot (Rect Transform) | Anchors define where the rect attaches to the parent; pivot is the local origin point for rotation/scale |
| Public vs `[SerializeField] private` | Both show in Inspector; private+SerializeField is the professional encapsulation pattern |

## 6. Portfolio & publishing checklist (exam prerequisite: "built a game for publication")

- [ ] Final game builds clean (Windows/WebGL) with no Console errors
- [ ] Published somewhere playable (itch.io / Unity Play) — keep the link
- [ ] GDD (`docs/GAME_DESIGN_DOCUMENT.md`) completed and honest about scope
- [ ] Git history tells the story: prototype → systems → polish commits
- [ ] 60-second gameplay video/GIF for applications

## 7. Sources

- Pathway: https://learn.unity.com/pathway/game-development
- Exam overview & topics: https://unity.com/products/unity-certifications/associate-game-developer
- Detailed objectives (Pearson/Certiport PDF): https://www.pearson.com/content/dam/pearson-sites/shared/documents/pdf/certiport/certiport-unity-ucu-game-dev-exam-objectives-detailed.pdf
- Official prep course: https://learn.unity.com/course/uca-game-developer-certification-prep-course

*Verify format/pricing on Unity's certification page before booking.*
