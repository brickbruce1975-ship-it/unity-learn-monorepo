#!/usr/bin/env python3
"""
Coverage reporting for the Unity Learn monorepo CI.

Reads the Cobertura XML produced by `dotnet test --collect:"XPlat Code
Coverage"` (coverlet) and:
  1. prints a per-file line-coverage table for the linked production
     scripts (CharacterStats.cs, ObjectPool.cs, Weapon.cs, ...),
  2. writes a Markdown summary (coverage-summary.md) for the GitHub
     Actions job summary,
  3. optionally writes a shields.io badge JSON (coverage-badge.json)
     that can be committed/served as a coverage badge,
  4. exits non-zero if overall line coverage drops below --fail-under.

Usage:
  python3 tools/coverage_report.py [path/to/coverage.cobertura.xml]
      [--fail-under 70] [--badge-out coverage-badge.json]
"""
import argparse, os, sys
import xml.etree.ElementTree as ET

def pct(covered, total):
    # 0 lines = no data collected: report 0% so the gate fails loudly
    # instead of silently "passing" at 100%.
    return 0.0 if total == 0 else round(100.0 * covered / total, 1)

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("cobertura", nargs="?",
                    default="tests/UnityLearn.Tests/TestResults/coverage.cobertura.xml")
    ap.add_argument("--fail-under", type=float, default=70.0)
    ap.add_argument("--badge-out", default="")
    ap.add_argument("--summary-out", default="coverage-summary.md")
    args = ap.parse_args()

    if not os.path.exists(args.cobertura):
        print(f"ERROR: coverage file not found: {args.cobertura}")
        print("Run tests first: dotnet test tests/UnityLearn.Tests --collect:\"XPlat Code Coverage\"")
        sys.exit(2)

    root = ET.parse(args.cobertura).getroot()
    # Dedupe by (file, line number): Cobertura can repeat a file across
    # several <class> entries (nested/compiler types), which would
    # otherwise double-count and exceed 100%.
    line_hits = {}
    for cls in root.iter("class"):
        filename = cls.get("filename", "?")
        short = os.path.basename(filename)
        bucket = line_hits.setdefault(short, {})
        for ln in cls.findall(".//line"):
            number = ln.get("number", "?")
            hits = int(ln.get("hits", "0"))
            bucket[number] = max(bucket.get(number, 0), hits)
    files = {name: (sum(1 for h in hits.values() if h > 0), len(hits))
             for name, hits in line_hits.items()}

    # Only report the game's own scripts, not the UnityEngine stub/tests.
    prod = {k: v for k, v in files.items()
            if k in ("CharacterStats.cs", "Character.cs", "ObjectPool.cs", "Weapon.cs", "IDamageable.cs")}
    if not prod:
        prod = files

    # files values are (covered, total) — sum each component correctly.
    total_cov = sum(v[0] for v in prod.values())
    total_lines = sum(v[1] for v in prod.values())
    overall = pct(total_cov, total_lines)

    print(f"{'File':<22} {'Covered':>8} {'Lines':>6} {'Coverage':>9}")
    print("-" * 48)
    md = ["## Code coverage (linked Unity game scripts)", "",
          "| File | Lines covered | Total lines | Coverage |", "|---|---|---|---|"]
    for name in sorted(prod):
        cov, tot = prod[name]
        p = pct(cov, tot)
        print(f"{name:<22} {cov:>8} {tot:>6} {p:>8.1f}%")
        md.append(f"| {name} | {cov} | {tot} | {p:.1f}% |")
    print("-" * 48)
    print(f"{'TOTAL':<22} {total_cov:>8} {total_lines:>6} {overall:>8.1f}%")
    md += ["", f"**Overall line coverage: {overall:.1f}%** (threshold: {args.fail_under:.0f}%)", ""]

    if args.summary_out:
        open(args.summary_out, "w").write("\n".join(md) + "\n")
        print(f"Wrote {args.summary_out}")

    if args.badge_out:
        import json
        color = "brightgreen" if overall >= 90 else "green" if overall >= 75 else "yellow" if overall >= args.fail_under else "red"
        badge = {"schemaVersion": 1, "label": "coverage",
                 "message": f"{overall:.1f}%", "color": color}
        open(args.badge_out, "w").write(json.dumps(badge, indent=2) + "\n")
        print(f"Wrote {args.badge_out}")

    if overall < args.fail_under:
        print(f"FAIL: coverage {overall:.1f}% below threshold {args.fail_under:.0f}%")
        sys.exit(1)
    print(f"PASS: coverage {overall:.1f}% >= {args.fail_under:.0f}%")

if __name__ == "__main__":
    main()
