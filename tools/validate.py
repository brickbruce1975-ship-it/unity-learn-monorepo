#!/usr/bin/env python3
"""
Unity Learn Monorepo — structural validator (used by GitHub Actions CI).

Validates every project under projects/:
  1. Required Unity layout: Assets/, Packages/manifest.json,
     ProjectSettings/ProjectVersion.txt, README.md, docs/CURRICULUM.md
  2. manifest.json is valid JSON with a non-empty "dependencies" object;
     every dependency value looks like a semver or a registry URL.
  3. ProjectVersion.txt parses and matches the expected Unity version
     family (configurable via --expect-version, default 6000.*).
  4. No committed Unity junk: Library/, Temp/, obj/, *.csproj, *.sln, .DS_Store
  5. Every .cs file: balanced braces, no merge-conflict markers,
     no absolute local paths (/home/, C:\\Users\\).
  6. Root: projects.json catalog matches the folders on disk; launcher,
     study plan and README present.

Exit code 0 = all checks pass, 1 = failures (printed to stdout).
Usage: python3 tools/validate.py [--expect-version 6000.] [--strict]
"""
import argparse, json, os, re, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SEMVER = re.compile(r"^\d+\.\d+\.\d+(?:-[0-9A-Za-z.-]+)?$")
JUNK_DIRS = {"Library", "Temp", "Obj", "Build", "Builds", "Logs", "UserSettings"}
JUNK_SUFFIXES = (".csproj", ".sln", ".suo", ".user", ".pidb", ".booproj", ".svd", ".pdb", ".mdb")
errors, warnings = [], []

def err(msg): errors.append(msg)
def warn(msg): warnings.append(msg)

def check_project(name, expect_prefix):
    base = os.path.join(ROOT, "projects", name)
    for rel in ["Assets", "Packages/manifest.json",
                "ProjectSettings/ProjectVersion.txt", "README.md",
                "docs/CURRICULUM.md"]:
        if not os.path.exists(os.path.join(base, rel)):
            err(f"[{name}] missing required path: {rel}")

    # EditMode test infrastructure (Unity Test Framework): every project
    # must ship an EditMode test assembly referencing its runtime asmdef.
    test_dir = os.path.join(base, "Assets", "Tests", "EditMode")
    if not os.path.isdir(test_dir):
        err(f"[{name}] missing EditMode test folder: Assets/Tests/EditMode")
    else:
        test_asmdefs = [f for f in os.listdir(test_dir) if f.endswith(".asmdef")]
        test_sources = [f for f in os.listdir(test_dir) if f.endswith(".cs")]
        if not test_asmdefs:
            err(f"[{name}] no EditMode test asmdef under Assets/Tests/EditMode")
        if not test_sources:
            err(f"[{name}] no EditMode test sources under Assets/Tests/EditMode")
        manifest = {}
        manifest_path = os.path.join(base, "Packages/manifest.json")
        if os.path.exists(manifest_path):
            try:
                manifest = json.load(open(manifest_path, encoding="utf-8"))
            except Exception:
                manifest = {}
        if "com.unity.test-framework" not in (manifest.get("dependencies") or {}):
            err(f"[{name}] manifest.json: com.unity.test-framework missing "
                f"(required for EditMode tests)")

    manifest_path = os.path.join(base, "Packages/manifest.json")
    if os.path.exists(manifest_path):
        try:
            manifest = json.load(open(manifest_path, encoding="utf-8"))
        except Exception as e:
            err(f"[{name}] Packages/manifest.json is invalid JSON: {e}")
            manifest = {}
        deps = manifest.get("dependencies")
        if not isinstance(deps, dict) or not deps:
            err(f"[{name}] manifest.json: 'dependencies' missing or empty")
        else:
            for pkg, ver in deps.items():
                if not isinstance(ver, str) or not ver:
                    err(f"[{name}] dependency '{pkg}' has empty version")
                elif not (SEMVER.match(ver) or ver.startswith("http")
                          or ver.startswith("file:") or ver.startswith("git")):
                    warn(f"[{name}] dependency '{pkg}' version '{ver}' is not semver/URL")

    version_path = os.path.join(base, "ProjectSettings/ProjectVersion.txt")
    if os.path.exists(version_path):
        text = open(version_path, encoding="utf-8").read()
        m = re.search(r"m_EditorVersion:\s*(\S+)", text)
        if not m:
            err(f"[{name}] ProjectVersion.txt: no m_EditorVersion line")
        elif expect_prefix and not m.group(1).startswith(expect_prefix):
            err(f"[{name}] Unity version {m.group(1)} does not start with expected '{expect_prefix}'")

    # Junk + C# hygiene scan
    for dirpath, dirnames, filenames in os.walk(base):
        for d in list(dirnames):
            if d in JUNK_DIRS:
                err(f"[{name}] committed Unity junk directory: {os.path.relpath(os.path.join(dirpath, d), ROOT)}")
                dirnames.remove(d)
        for fn in filenames:
            p = os.path.join(dirpath, fn)
            rel = os.path.relpath(p, ROOT)
            if fn.endswith(JUNK_SUFFIXES) or fn == ".DS_Store":
                err(f"[{name}] committed junk file: {rel}")
            if fn.endswith(".cs"):
                src = open(p, encoding="utf-8", errors="replace").read()
                if src.count("{") != src.count("}"):
                    err(f"[{name}] unbalanced braces in {rel}")
                for marker in ("<<<<<<<", "=======", ">>>>>>>"):
                    if marker in src and marker != "=======":
                        err(f"[{name}] merge-conflict marker '{marker}' in {rel}")
                if re.search(r"/home/[a-z]+/|C:\\Users\\", src):
                    err(f"[{name}] absolute local path leaked into {rel}")

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--expect-version", default="6000.",
                    help="Expected Unity version prefix (default: 6000.)")
    ap.add_argument("--strict", action="store_true",
                    help="Treat warnings as errors")
    args = ap.parse_args()

    projects_dir = os.path.join(ROOT, "projects")
    on_disk = sorted(d for d in os.listdir(projects_dir)
                     if os.path.isdir(os.path.join(projects_dir, d))) \
        if os.path.isdir(projects_dir) else []
    if not on_disk:
        err("projects/ directory missing or empty")

    catalog_path = os.path.join(ROOT, "projects.json")
    if not os.path.exists(catalog_path):
        err("projects.json catalog missing at repo root")
    else:
        catalog = json.load(open(catalog_path, encoding="utf-8"))
        for name in on_disk:
            if name not in catalog:
                err(f"projects.json: folder '{name}' not in catalog")
            elif catalog[name].get("path") != f"projects/{name}":
                err(f"projects.json: '{name}' path mismatch ({catalog[name].get('path')})")
        for name in catalog:
            if name not in on_disk:
                err(f"projects.json: catalog entry '{name}' has no folder on disk")

    for rel in ["README.md", "docs/STUDY_PLAN.md", "tools/launch.py", "tools/validate.py"]:
        if not os.path.exists(os.path.join(ROOT, rel)):
            err(f"missing monorepo file: {rel}")

    # Coverage badge served to the README via shields.io (docs/coverage-badge.json);
    # refreshed by the `badge` CI job after each successful unit-tests run.
    badge_path = os.path.join(ROOT, "docs", "coverage-badge.json")
    if not os.path.exists(badge_path):
        err("missing monorepo file: docs/coverage-badge.json")
    else:
        try:
            badge = json.load(open(badge_path, encoding="utf-8"))
            if badge.get("label") != "coverage" or not badge.get("message"):
                err("docs/coverage-badge.json: not a valid shields.io badge")
        except Exception as e:
            err(f"docs/coverage-badge.json is invalid JSON: {e}")

    for name in on_disk:
        check_project(name, args.expect_version)

    for w in warnings: print(f"WARN  {w}")
    for e in errors: print(f"ERROR {e}")
    total = len(on_disk)
    print(f"\nValidated {total} project(s): {len(errors)} error(s), {len(warnings)} warning(s).")
    if errors or (args.strict and warnings):
        print("VALIDATION FAILED")
        sys.exit(1)
    print("VALIDATION PASSED")

if __name__ == "__main__":
    main()
