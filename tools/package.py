# Build the mod and pack it as a drag-and-drop zip (SPT_Runtime/user/mods/<mod>).
# Same as package.ps1, but runs on Linux and macOS too.
# usage: python tools/package.py [--version 0.5.0]
import argparse
import os
import shutil
import subprocess
import sys
import zipfile

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
MOD_NAME = "ShinnisQuestsBackport"


def run(cmd):
    if subprocess.call(cmd):
        sys.exit(f"failed: {' '.join(cmd)}")


def zip_dir(dist, zip_path):
    # zipfile always writes "/" separators, so the zip works on Linux servers too
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
        for base, _, files in os.walk(os.path.join(dist, "SPT_Runtime")):
            for f in files:
                path = os.path.join(base, f)
                z.write(path, os.path.relpath(path, dist))


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--version", default="0.5.0")
    a = ap.parse_args()

    dist = os.path.join(ROOT, "dist")
    mod_dir = os.path.join(dist, "SPT_Runtime", "user", "mods", MOD_NAME)

    run(["dotnet", "build", os.path.join(ROOT, "src"), "-c", "Release", "-nologo", "-v", "q"])

    shutil.rmtree(mod_dir, ignore_errors=True)
    os.makedirs(mod_dir)
    shutil.copytree(os.path.join(ROOT, "src", "db"), os.path.join(mod_dir, "db"))
    shutil.copy(os.path.join(ROOT, "src", "bin", "Release", f"{MOD_NAME}.dll"), mod_dir)
    shutil.copy(os.path.join(ROOT, "src", "config.json"), mod_dir)

    zip_path = os.path.join(dist, f"{MOD_NAME}-{a.version}.zip")
    if os.path.exists(zip_path):
        os.remove(zip_path)
    zip_dir(dist, zip_path)
    print(f"packed {zip_path}")


if __name__ == "__main__":
    main()
