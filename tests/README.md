# Tests & Code Coverage

Three complementary suites:

1. **Headless C# / xUnit** (`UnityLearn.Tests/`) and **Python mirror** (`test_monorepo.py`) — both executed by the `unit-tests` job in [`.github/workflows/validate.yml`](../.github/workflows/validate.yml).
2. **In-Unity EditMode tests** — one per Unity project, run in the Editor via the Test Runner (they need the Unity Editor, so CI only structurally validates them — see below).

## 1. C# / xUnit suite — `UnityLearn.Tests/` (the real game code)

Compiles the **actual Unity scripts** (linked, not copied) and tests them headlessly:

| Production file (linked) | Test file | Covers |
|---|---|---|
| `projects/junior-programmer/Assets/Scripts/OOP/CharacterStats.cs` | `CharacterStatsTests.cs` | Encapsulation: clamping, min-damage-through-defense, health events, death-once, heal rules, reset |
| `projects/junior-programmer/Assets/Scripts/OOP/ObjectPool.cs` | `ObjectPoolTests.cs` | Prewarm, get/activate/pose, empty-pool instantiation, release/recycle, double-release guard, ReleaseAll |
| `projects/junior-programmer/Assets/Scripts/OOP/Weapon.cs` | `CharacterStatsTests.cs` (`WeaponTests`) | ScriptableObject defaults via stub |
| `projects/junior-programmer/Assets/Scripts/OOP/IDamageable.cs` | `ObjectPoolTests.cs` | `TryDamage` adapter on missing/null targets |

`UnityStub.cs` provides the minimal `UnityEngine` surface (Mathf, Vector3, Quaternion, Object.Instantiate, GameObject/Transform/Component, ScriptableObject) so the game scripts run under plain .NET 8 — no Unity Editor or licence needed in CI. This suite targets the portable game logic; the EditMode suites below cover the rest inside Unity itself.

```bash
dotnet test tests/UnityLearn.Tests --collect:"XPlat Code Coverage"
python3 tools/coverage_report.py --fail-under 70   # table + summary + badge
```

## 2. Python mirror suite — `test_monorepo.py` (runs anywhere)

No .NET required: verifies monorepo invariants (catalog ↔ folders, manifests, Unity versions, populated curricula, balanced braces in all C#), a line-faithful Python mirror of `CharacterStats` rules, the EditMode test wiring in every project, and the committed coverage badge.

```bash
python3 tests/test_monorepo.py
```

## 3. EditMode tests — inside each Unity project

Every project ships a Unity Test Framework EditMode suite under `Assets/Tests/EditMode/`, with a runtime asmdef (`Assets/Scripts/UnityLearn.<Pathway>.asmdef`) and an Editor-only test asmdef (`UnityLearn.<Pathway>.EditModeTests`, referencing the runtime assembly + `TestAssemblies`):

| Project | Test file(s) | Covers |
|---|---|---|
| `projects/essentials` | `EssentialsEditModeTests.cs` | PlayerMovement defaults + Rigidbody caching, Collectible trigger/tag guard, BouncyBall physics material |
| `projects/junior-programmer` | `JuniorProgrammerEditModeTests.cs`, `OopEditModeTests.cs` | Car/plane controllers, spawn manager, game manager + game-over event, MainManager save rules; Unit 8: CharacterStats, weapon/combo damage, polymorphism, ObjectPool, TryDamage |
| `projects/game-development` | `GameDevelopmentEditModeTests.cs` | ScoreCounter, CameraFollow offset, Pickup trigger guard, tutorial defaults, EnemyChase NavMesh requirement |
| `projects/creative-core` | `CreativeCoreEditModeTests.cs` | AnimatorDemo defaults, AudioAmbience crossfade math, CameraRig defaults, LightRigController, MaterialSwitcher |
| `projects/vr-development` | `VrDevelopmentEditModeTests.cs` | BalloonInflator flags/defaults, ComfortSettings defaults, KeypadDoor code entry/unlock/keycard, Scanner defaults |
| `projects/mobile-ar` | `MobileArEditModeTests.cs` | FaceFilterSwitcher set switching/clamping, PlayerPrefs persistence, material recolouring (AR Foundation scripts need a device/session and are tested on-device) |

Each suite also has a small `ReflectionTestUtil.cs` helper that invokes private lifecycle methods (`Awake`, `Start`, `OnTriggerEnter`, ...) and reads private fields — the Editor doesn't run `Start`/`Update` in EditMode, so tests drive them explicitly. All tests clean up the GameObjects/materials they create (`DestroyImmediate` in `[TearDown]`).

**Running them:** open any project in Unity 6.3, then **Window ▸ General ▸ Test Runner ▸ EditMode ▸ Run All**. `com.unity.test-framework` (1.6.0) is already in every `Packages/manifest.json`.

CI can't run the Unity Editor, so the `validate` and `unit-tests` jobs structurally enforce this suite instead: `tools/validate.py` requires the test folder, asmdefs, test sources and the test-framework package in every project (and a valid `docs/coverage-badge.json`), and `tests/test_monorepo.py` verifies each test asmdef references its runtime assembly + `TestAssemblies`, that test files use NUnit `[Test]` methods, and that the README badge points at the committed badge JSON.

## Coverage reporting

- **coverlet** collects Cobertura + lcov during `dotnet test`.
- **`tools/coverage_report.py`** renders a per-file table for the linked production scripts, writes `coverage-summary.md` (appended to the Actions job summary), an optional shields.io `coverage-badge.json`, and fails CI below `--fail-under` (default **70%**).
- Artifacts (Cobertura XML, lcov, summary, badge) upload per-run; results also publish to **Codecov** when the repo is connected there (non-blocking if not).

### README badge

The badge at the top of the [repo README](../README.md) is a [shields.io endpoint badge](https://shields.io/badges/endpoint-badge) served from the committed [`docs/coverage-badge.json`](../docs/coverage-badge.json). After every successful `unit-tests` run on `main`, the **`badge` job** (in the same workflow, with its own `contents: write` permission — the rest of the workflow stays read-only) downloads the coverage artifacts, regenerates the badge JSON, and commits it back as `github-actions[bot]` with `[skip ci]` when the percentage changed. PRs and forks never trigger it, so untrusted code can't write to `main`.

<!-- badge pipeline verified -->
