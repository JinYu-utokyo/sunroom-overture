"""Check only the shipped runtime allowlist, independently of the installed client."""
from hashlib import sha256
import json
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[1]


def main():
    manifest = json.loads((ROOT / "runtime.json").read_bytes())
    failed = []
    for name, expected in manifest["files"].items():
        source = ROOT / name
        if not source.is_file() or source.is_symlink() or source.resolve().parent != ROOT:
            failed.append(name)
        elif sha256(source.read_bytes()).hexdigest() != expected:
            failed.append(name)
    if failed:
        print("Runtime files missing or changed:", *failed, sep="\n  ", file=sys.stderr)
        return 1
    print(f"Verified {len(manifest['files'])} runtime files for {manifest['version']}.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
