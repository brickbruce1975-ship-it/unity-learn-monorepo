#!/usr/bin/env python3
"""
Unity Learn Monorepo — unified launcher.

Usage:
  python3 tools/launch.py                 # interactive menu
  python3 tools/launch.py list            # list all 6 projects + stats
  python3 tools/launch.py open <name>     # open in Unity Editor (needs Unity installed)
  python3 tools/launch.py path <name>     # print absolute path of a project
  python3 tools/launch.py unity-editor    # detect installed Unity editors

Project names: essentials, junior-programmer, game-development,
creative-core, vr-development, mobile-ar
"""
import json, os, platform, shutil, subprocess, sys, glob

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CATALOG = json.load(open(os.path.join(ROOT, "projects.json")))

def stats(rel):
    base = os.path.join(ROOT, rel)
    cs = len(glob.glob(base + "/Assets/**/*.cs", recursive=True))
    curr = os.path.join(base, "docs/CURRICULUM.md")
    items = open(curr).read().count("- [ ]") if os.path.exists(curr) else 0
    return cs, items

def find_unity():
    cands = []
    sysname = platform.system()
    if sysname == "Windows":
        roots = [r"C:\Program Files\Unity\Hub\Editor", os.path.expanduser(r"~\AppData\Local\Unity\Hub\Editor")]
        for r in roots:
            if os.path.isdir(r):
                for v in sorted(os.listdir(r)):
                    exe = os.path.join(r, v, "Editor", "Unity.exe")
                    if os.path.exists(exe): cands.append((v, exe))
    elif sysname == "Darwin":
        r = "/Applications/Unity/Hub/Editor"
        if os.path.isdir(r):
            for v in sorted(os.listdir(r)):
                exe = os.path.join(r, v, "Unity.app/Contents/MacOS/Unity")
                if os.path.exists(exe): cands.append((v, exe))
    else:
        for base in [os.path.expanduser("~/Unity/Hub/Editor"), "/opt/unity/Editor", "/usr/share/unity-editor"]:
            if os.path.isdir(base):
                for v in sorted(os.listdir(base)):
                    exe = os.path.join(base, v, "Editor/Unity")
                    if os.path.exists(exe): cands.append((v, exe))
        unity = shutil.which("unity-editor") or shutil.which("unityhub")
        if unity: cands.append(("PATH", unity))
    return cands

def cmd_list():
    print(f"{'Project':<20} {'Scripts':>8} {'Curriculum':>11}  Path")
    print("-" * 78)
    for name, meta in CATALOG.items():
        cs, items = stats(meta["path"])
        print(f"{name:<20} {cs:>8} {items:>11}  {meta['path']}")

def cmd_path(name):
    if name not in CATALOG: sys.exit(f"Unknown project '{name}'. Try: {', '.join(CATALOG)}")
    print(os.path.join(ROOT, CATALOG[name]["path"]))

def cmd_open(name):
    if name not in CATALOG: sys.exit(f"Unknown project '{name}'. Try: {', '.join(CATALOG)}")
    project = os.path.join(ROOT, CATALOG[name]["path"])
    editors = find_unity()
    if not editors:
        print("No Unity Editor found automatically.")
        print(f"Project path: {project}")
        print("Install Unity 6.3 LTS from https://unity.com/download then open it via Unity Hub -> Add -> Add project from disk.")
        return
    ver, exe = editors[-1]
    print(f"Opening {name} with Unity {ver} ...")
    subprocess.Popen([exe, "-projectPath", project])

def menu():
    names = list(CATALOG)
    while True:
        print("\n=== Unity Learn Monorepo — choose a pathway project ===")
        for i, n in enumerate(names, 1):
            cs, items = stats(CATALOG[n]["path"])
            print(f"  {i}. {n:<20} ({cs} scripts · {items} curriculum items)")
        print("  0. Quit")
        try:
            choice = input("Enter number: ").strip()
        except (EOFError, KeyboardInterrupt):
            return
        if choice in ("0", "q", ""): return
        if choice.isdigit() and 1 <= int(choice) <= len(names):
            cmd_open(names[int(choice) - 1])
        else:
            print("Invalid choice.")

if __name__ == "__main__":
    args = sys.argv[1:]
    if not args: menu()
    elif args[0] == "list": cmd_list()
    elif args[0] == "unity-editor":
        found = find_unity()
        print("\n".join(f"{v}: {e}" for v, e in found) or "No Unity Editor detected on this machine.")
    elif args[0] == "path" and len(args) == 2: cmd_path(args[1])
    elif args[0] == "open" and len(args) == 2: cmd_open(args[1])
    else: sys.exit(__doc__)
