#!/usr/bin/env python3
"""Run the same repository validation checks locally and in GitHub Actions."""
from __future__ import annotations
import argparse
import shlex
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]

def run(command: list[str]) -> int:
    print(f"\n> {shlex.join(command)}", flush=True)
    result = subprocess.run(command, cwd=ROOT, check=False)
    if result.returncode:
        print(f"Validation stopped: exit code {result.returncode}.", file=sys.stderr)
    return result.returncode

def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", required=True)
    parser.add_argument("--head", default="HEAD")
    parser.add_argument("--branch", default="")
    parser.add_argument("--check-branch", action="store_true")
    args = parser.parse_args()
    commands = [
        [sys.executable, "-m", "unittest", "discover", "-s", "tools/tests", "-p", "test_*.py", "-v"],
        [sys.executable, "tools/check_scenes.py"],
        [sys.executable, "tools/check_markdown.py"],
        [sys.executable, "tools/check_project_naming.py", "--base", args.base, "--head", args.head, "--branch", args.branch],
    ]
    if args.check_branch:
        commands[-1].append("--check-branch")
    for command in commands:
        code = run(command)
        if code:
            return code
    for diagnostic in ("IDE1006", "IDE0011", "IDE0040"):
        code = run(["dotnet", "format", "style", "Game.csproj", "--no-restore", "--verify-no-changes", "--diagnostics", diagnostic, "--severity", "warn"])
        if code:
            return code
    code = run(["dotnet", "format", "whitespace", "Game.csproj", "--no-restore", "--verify-no-changes"])
    if code:
        return code
    print("\nAll configured repository validation checks passed.")
    return 0

if __name__ == "__main__":
    raise SystemExit(main())
