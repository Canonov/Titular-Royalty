"""Build a RimWorld ZIP using .rwignore and optional .rwignore-local overrides."""

import argparse
import os
from pathlib import Path
import subprocess
import sys
import tempfile
from zipfile import ZipFile, ZIP_DEFLATED

ROOT = Path(__file__).resolve().parent
MOD = "Titular-Royalty"
REQUIRED = {
    "About/About.xml",
    "LoadFolders.xml",
    "Current/Assemblies/TitularRoyalty.dll",
    "1.6/Assemblies/TitularRoyalty.dll",
    "1.6/Assemblies/1SettingsHelper.dll",
}


def package_files(output):
    # An empty index makes tracked files and generated DLLs follow identical rules.
    env = {k: v for k, v in os.environ.items() if not k.startswith("GIT_")}
    env.update(GIT_CONFIG_GLOBAL=os.devnull, GIT_CONFIG_NOSYSTEM="1")
    with tempfile.TemporaryDirectory() as repo:
        subprocess.run(["git", "init", "--quiet", "--bare", "--template=", repo],
                       check=True, env=env)
        rules = ["--exclude-from", str(ROOT / ".rwignore")]
        local = ROOT / ".rwignore-local"
        if local.is_file():
            rules.extend(["--exclude-from", str(local)])
        paths = subprocess.check_output(
            ["git", "--git-dir", repo, "--work-tree", str(ROOT), "ls-files",
             "--others", "-z", *rules, "--exclude=/.rwignore-local"],
            cwd=ROOT, env=env,
        )

    files = []
    for name in os.fsdecode(paths).split("\0"):
        if not name:
            continue
        path = ROOT / name
        if path.is_symlink() or path == output:
            continue
        files.append(name)

    missing = REQUIRED.difference(files)
    if missing:
        raise ValueError("Missing or excluded runtime files: " + ", ".join(sorted(missing)))
    return files


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rimworld-dir", type=Path, help="RimWorld 1.7 installation")
    parser.add_argument("--output", type=Path, default=ROOT / "artifacts" / f"{MOD}.zip",
                        help="ZIP path (default: artifacts/Titular-Royalty.zip)")
    parser.add_argument("--skip-build", action="store_true", help="Use existing assemblies")
    args = parser.parse_args()
    output = args.output.absolute()
    if output.suffix.lower() != ".zip":
        parser.error("--output must be a .zip file")

    if not args.skip_build:
        command = ["dotnet", "build", "TitularRoyalty.sln", "-c", "Release"]
        if args.rimworld_dir:
            command.append(f"-p:RimWorldDir={args.rimworld_dir.resolve()}")
        subprocess.run(command, cwd=ROOT / "Source/TitularRoyalty", check=True)

    files = package_files(output)
    output.parent.mkdir(parents=True, exist_ok=True)
    # Replace an existing release only after the new archive closes successfully.
    with tempfile.TemporaryDirectory(dir=output.parent) as temp:
        archive = Path(temp) / output.name
        with ZipFile(archive, "w", compression=ZIP_DEFLATED) as package:
            for name in files:
                package.write(ROOT / name, f"{MOD}/{name}")
        archive.replace(output)
    print(f"Published {output} ({len(files)} files, {output.stat().st_size:,} bytes)")


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError, subprocess.CalledProcessError) as error:
        sys.exit(f"Packaging failed: {error}")
