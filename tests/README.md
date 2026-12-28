# Tests & Code Coverage

Two complementary suites, both executed by the `unit-tests` job in [`.github/workflows/validate.yml`](../.github/workflows/validate.yml):

## 1. C# / xUnit suite — `UnityLearn.Tests/` (the real game code)

Compiles the **actual Unity scripts** (linked, not copied) and tests them headlessly:

| Production file (linked) | Test file | Covers |
|---|---|---|
| `projects/junior-programmer/Assets/Scripts/OOP/CharacterStats.cs` | `CharacterStatsTests.cs` | Encapsulation: clamping, min-damage-through-defense, health events, death-once, heal rules, reset |
| `projects/junior-programmer/Assets/Scripts/OOP/ObjectPool.cs` | `ObjectPoolTests.cs` | Prewarm, get/activate/pose, empty-pool instantiation, release/recycle, double-release guard, ReleaseAll |
| `projects/junior-programmer/Assets/Scripts/OOP/Weapon.cs` | `CharacterStatsTests.cs` (`WeaponTests`) | ScriptableObject defaults via stub |
| `projects/junior-programmer/Assets/Scripts/OOP/IDamageable.cs` | `ObjectPoolTests.cs` | `TryDamage` adapter on missing/null targets |

`UnityStub.cs` provides the minimal `UnityEngine` surface (Mathf, Vector3, Quaternion, Object.Instantiate, GameObject/Transform/Component, ScriptableObject) so the game scripts run under plain .NET 8 — no Unity Editor or licence needed in CI. Unity Test Framework (EditMode) tests inside each Unity project remain the way to test Editor-only code; this suite targets the portable game logic.

```bash
dotnet test tests/UnityLearn.Tests --collect:"XPlat Code Coverage"
python3 tools/coverage_report.py --fail-under 70   # table + summary + badge
```

## 2. Python mirror suite — `test_monorepo.py` (runs anywhere)

No .NET required: verifies monorepo invariants (catalog ↔ folders, manifests, Unity versions, populated curricula, balanced braces in all C#) and a line-faithful Python mirror of `CharacterStats` rules.

```bash
python3 tests/test_monorepo.py
```

## Coverage reporting

- **coverlet** collects Cobertura + lcov during `dotnet test`.
- **`tools/coverage_report.py`** renders a per-file table for the linked production scripts, writes `coverage-summary.md` (appended to the Actions job summary), an optional shields.io `coverage-badge.json`, and fails CI below `--fail-under` (default **70%**).
- Artifacts (Cobertura XML, lcov, summary, badge) upload per-run; results also publish to **Codecov** when the repo is connected there (non-blocking if not).
