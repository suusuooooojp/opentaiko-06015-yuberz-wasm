#!/usr/bin/env python3
"""Apply patches/opentaiko-0.5.2.1-browser-wasm.patch cleanly onto OpenTaiko-0.5.2.1/."""
import pathlib
import subprocess
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
REPO = ROOT / "OpenTaiko-0.5.2.1"
PATCH = ROOT / "patches" / "opentaiko-0.5.2.1-browser-wasm.patch"

if not REPO.is_dir():
    sys.exit(f"[apply-patches] Missing source directory: {REPO} (run scripts/fetch-sources.sh first)")
if not PATCH.is_file():
    sys.exit(f"[apply-patches] Missing patch file: {PATCH}")

check_rev = subprocess.run(
    ["git", "-C", str(REPO), "apply", "--reverse", "--check", "--ignore-space-change", str(PATCH)],
    capture_output=True,
    text=True,
)
if check_rev.returncode == 0:
    print("[apply-patches] Patch is already applied.")
    sys.exit(0)

res = subprocess.run(
    ["git", "-C", str(REPO), "apply", "--ignore-space-change", "--whitespace=nowarn", str(PATCH)],
    capture_output=True,
    text=True,
)
if res.returncode != 0:
    sys.stderr.write(res.stdout + res.stderr)
    sys.exit(res.returncode)

print(f"[apply-patches] Successfully applied {PATCH.name}")
