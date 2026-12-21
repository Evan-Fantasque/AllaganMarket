import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import sys
import time
from zipfile import ZipFile

PLUGIN = "AllaganMarketCN"
RAW = "https://raw.githubusercontent.com/Evan-Fantasque/AllaganMarket/plugin-repo"


def version(value):
    if not re.fullmatch(r"\d+\.\d+\.\d+\.\d+", value):
        raise ValueError("Expected a four-part assembly version")
    return tuple(map(int, value.split(".")))


def publish(dist, feed):
    source = dist / "latest.zip"
    plugin = json.loads((dist / f"{PLUGIN}.json").read_text(encoding="utf-8-sig"))
    if plugin["InternalName"] != PLUGIN or plugin["DalamudApiLevel"] != 15:
        raise ValueError("Wrong identity or API level")
    with ZipFile(source) as archive:
        # DalamudPackager on Windows writes backslashes. ZipFile only normalizes
        # those on Windows, while the publish runner uses Linux.
        entries = {i.orig_filename.replace("\\", "/"): i for i in archive.infolist()}
        files = list(entries)
        if archive.testzip() or len(files) != len(archive.infolist()):
            raise ValueError("Invalid package")
        if json.loads(archive.read(f"{PLUGIN}.json")) != plugin:
            raise ValueError("Manifest mismatch")
        if not {f"{PLUGIN}.dll", "LICENSE.md", "Images/logo_small.png"} <= set(files):
            raise ValueError(f"Missing required files in {files}")
        if any(name.endswith((".zip", ".csv", "AllaganMarket.dll", "AllaganMarket.json"))
               or name.startswith(("/", "\\")) or ".." in Path(name).parts for name in files):
            raise ValueError("Stale package, data file or unsafe path")
        icon = archive.read(entries["Images/logo_small.png"])
    manifest = feed / "pluginmaster.json"
    build = plugin["AssemblyVersion"]
    current = version(build)
    entries = json.loads(manifest.read_text(encoding="utf8")) if manifest.exists() else []
    names = [item["InternalName"] for item in entries]
    if len(set(names)) != len(names):
        raise ValueError("Duplicate plugin identities")
    if PLUGIN in names:
        index = names.index(PLUGIN)
        if version(entries[index]["AssemblyVersion"]) >= current:
            print("Version already published or newer. No changes.")
            return
        entries[index] = plugin
    else:
        entries.append(plugin)

    folder = feed / PLUGIN / build
    folder.mkdir(parents=True, exist_ok=False)
    shutil.copyfile(source, folder / "latest.zip")
    (folder / "icon.png").write_bytes(icon)
    (folder / "SHA256SUMS").write_text(
        hashlib.sha256(source.read_bytes()).hexdigest() + "  latest.zip\n", encoding="ascii")
    (folder / "source.txt").write_text(
        "https://github.com/Evan-Fantasque/AllaganMarket/tree/" + os.environ["GITHUB_SHA"] + "\n",
        encoding="ascii")
    base = f"{RAW}/{PLUGIN}/{build}"
    url = base + "/latest.zip"
    plugin.update(DownloadLinkInstall=url, DownloadLinkUpdate=url, DownloadLinkTesting=url,
                  IconUrl=base + "/icon.png", DownloadCount=0, LastUpdate=int(time.time()),
                  IsHide=False, IsTestingExclusive=False)
    manifest.write_text(json.dumps(entries, ensure_ascii=False, indent=2) + "\n", encoding="utf8")
    print(f"Prepared {PLUGIN} {build}")


if __name__ == "__main__":
    publish(Path(sys.argv[1]), Path(sys.argv[2]))
