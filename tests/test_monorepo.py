#!/usr/bin/env python3
"""
Python mirror test-suite for the Unity Learn monorepo.

Why two suites?
  * tests/UnityLearn.Tests (C#/xUnit) compiles the REAL game scripts
    (CharacterStats, ObjectPool, Weapon) against a UnityEngine stub and
    runs under `dotnet test` in GitHub Actions.
  * This suite runs anywhere Python does — no .NET SDK required — and
    verifies: (1) the monorepo structure/catalog invariants the C# suite
    can't see, and (2) a line-faithful Python mirror of CharacterStats
    game logic, so the encapsulation rules are regression-tested even on
    machines without dotnet.

Run:  python3 tests/test_monorepo.py        (exit 0 = pass)
CI:   executed by the `unit-tests` job in .github/workflows/validate.yml
"""
import json, os, re, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
FAILURES = []

def check(name, cond, detail=""):
    status = "PASS" if cond else "FAIL"
    print(f"[{status}] {name}" + (f" — {detail}" if detail and not cond else ""))
    if not cond:
        FAILURES.append(name)

# ---------- 1. Structure invariants (mirror of tools/validate.py) ----------
catalog = json.load(open(os.path.join(ROOT, "projects.json")))
disk = sorted(d for d in os.listdir(os.path.join(ROOT, "projects"))
              if os.path.isdir(os.path.join(ROOT, "projects", d)))
check("catalog matches folders on disk", sorted(catalog.keys()) == disk,
      f"catalog={sorted(catalog)} disk={disk}")

for name in disk:
    base = os.path.join(ROOT, "projects", name)
    manifest = json.load(open(os.path.join(base, "Packages/manifest.json")))
    check(f"{name}: manifest has dependencies", bool(manifest.get("dependencies")))
    version = open(os.path.join(base, "ProjectSettings/ProjectVersion.txt")).read()
    check(f"{name}: Unity 6000.x", "m_EditorVersion: 6000." in version)
    curriculum = open(os.path.join(base, "docs/CURRICULUM.md")).read()
    check(f"{name}: curriculum populated", curriculum.count("- [ ]") >= 10)

# ---------- 2. CharacterStats logic mirror ----------
# Faithful port of projects/junior-programmer/Assets/Scripts/OOP/CharacterStats.cs
class CharacterStats:
    def __init__(self, max_health, attack_power, defense):
        self.max_health = max(1, max_health)
        self.attack_power = max(0, attack_power)
        self.defense = max(0, defense)
        self.current_health = self.max_health
        self.on_health_changed = []
        self.on_died = []

    @property
    def is_alive(self):
        return self.current_health > 0

    @property
    def health_fraction(self):
        return 0.0 if self.max_health == 0 else self.current_health / self.max_health

    def _set_health(self, new):
        old = self.current_health
        self.current_health = min(max(new, 0), self.max_health)
        for cb in self.on_health_changed:
            cb(old, self.current_health)

    def take_damage(self, raw):
        if not self.is_alive:
            return 0
        dealt = max(1, raw - self.defense)
        self._set_health(self.current_health - dealt)
        if self.current_health == 0:
            for cb in self.on_died:
                cb()
        return dealt

    def heal(self, amount):
        if self.is_alive:
            self._set_health(self.current_health + amount)

    def reset_to_full(self):
        self._set_health(self.max_health)

s = CharacterStats(-50, -5, -99)
check("stats: constructor clamps negatives", (s.max_health, s.attack_power, s.defense) == (1, 0, 0))

s = CharacterStats(100, 10, 5)
check("stats: min damage 1 through defense", s.take_damage(3) == 1 and s.current_health == 99)

s = CharacterStats(100, 10, 2)
events = []
s.on_health_changed.append(lambda o, n: events.append((o, n)))
check("stats: damage event (old,new)", s.take_damage(12) == 10 and events == [(100, 90)])

s = CharacterStats(30, 10, 0)
deaths = []
s.on_died.append(lambda: deaths.append(1))
s.take_damage(999)
check("stats: overkill clamps + dies once", s.current_health == 0 and deaths == [1])
check("stats: corpse takes no damage, no 2nd death", s.take_damage(50) == 0 and deaths == [1])
s.heal(50)
check("stats: heal cannot revive", s.current_health == 0)

s = CharacterStats(100, 10, 0)
s.take_damage(40)
s.heal(999)
check("stats: heal clamps at max", s.current_health == 100)

s = CharacterStats(200, 10, 0)
s.take_damage(50)
check("stats: health fraction", abs(s.health_fraction - 0.75) < 1e-9)

# ---------- 3. C# sources stay parseable ----------
cs_files = []
for dirpath, _, files in os.walk(os.path.join(ROOT, "projects")):
    cs_files += [os.path.join(dirpath, f) for f in files if f.endswith(".cs")]
check("at least 50 C# scripts present", len(cs_files) >= 50, f"found {len(cs_files)}")
for path in cs_files:
    src = open(path, encoding="utf-8", errors="replace").read()
    if src.count("{") != src.count("}"):
        check(f"braces balanced: {os.path.basename(path)}", False)

# ---------- 4. Test project wiring ----------
csproj = os.path.join(ROOT, "tests/UnityLearn.Tests/UnityLearn.Tests.csproj")
logic_csproj = os.path.join(ROOT, "tests/UnityLearn.GameLogic/UnityLearn.GameLogic.csproj")
check("xUnit test project exists", os.path.exists(csproj))
check("GameLogic library project exists", os.path.exists(logic_csproj))
if os.path.exists(logic_csproj):
    text = open(logic_csproj).read()
    for linked in ["CharacterStats.cs", "ObjectPool.cs", "Weapon.cs"]:
        check(f"GameLogic csproj links {linked}", linked in text)

print(f"\n{len(FAILURES)} failure(s).")
sys.exit(1 if FAILURES else 0)
