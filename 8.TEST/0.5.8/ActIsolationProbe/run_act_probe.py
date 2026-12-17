import argparse
import hashlib
import json
import os
import shutil
import subprocess
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
HERE = Path(__file__).resolve().parent
GAME = Path(os.environ.get("STS2_GAME_DIR", r"C:\Game\Steam\steamapps\common\Slay the Spire 2"))
SOURCE_APPDATA = ROOT / "TMP" / "0.5.3" / "review-20261215" / "appdata-review"
PROBE_DLL = HERE / "bin" / "Release" / "ActIsolationProbe.dll"
ALIAS = "CMIActTest"
PROBE_ID = "ActIsolationProbe"
CANDIDATE_DIR = GAME / "mods" / ALIAS
PROBE_DIR = GAME / "mods" / PROBE_ID


def sha256(path):
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for chunk in iter(lambda: handle.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest().upper()


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--name", required=True)
    parser.add_argument("--candidate", required=True)
    parser.add_argument("--timeout", type=int, default=180)
    args = parser.parse_args()
    candidate = Path(args.candidate).resolve()
    run_root = ROOT / "TMP" / "0.5.8" / "wtw-act-fix-20261217" / "runs" / args.name
    if run_root.exists():
        raise SystemExit(f"run directory already exists: {run_root}")
    for path in (candidate, PROBE_DLL, SOURCE_APPDATA, CANDIDATE_DIR, PROBE_DIR):
        if path.exists() and path not in (candidate, PROBE_DLL, SOURCE_APPDATA):
            raise SystemExit(f"temporary mod path already exists: {path}")
    run_root.mkdir(parents=True)
    appdata = run_root / "appdata"
    shutil.copytree(SOURCE_APPDATA, appdata, dirs_exist_ok=True)
    settings_path = next(appdata.glob("SlayTheSpire2/steam/*/settings.save"))
    settings = json.loads(settings_path.read_text(encoding="utf-8-sig"))
    mod_list = settings["mod_settings"]["mod_list"]
    for mod in mod_list:
        mod["is_enabled"] = False
    for mod_id, source in (("STS2-RitsuLib", "steam_workshop"), ("wtw", "steam_workshop"),
                           (ALIAS, "mods_directory"), (PROBE_ID, "mods_directory")):
        matches = [mod for mod in mod_list if mod.get("id") == mod_id and mod.get("source") == source]
        if matches:
            matches[0]["is_enabled"] = True
        else:
            mod_list.append({"id": mod_id, "is_enabled": True, "source": source})
    settings["mod_settings"]["mod_list"] = mod_list
    settings_path.write_text(json.dumps(settings, ensure_ascii=False, indent=2), encoding="utf-8")

    CANDIDATE_DIR.mkdir()
    manifest = json.loads((ROOT / "9.SRC" / "mod_manifest.json").read_text(encoding="utf-8-sig"))
    manifest["id"] = ALIAS
    manifest["name"] = "CMI Act Isolation Test Candidate"
    (CANDIDATE_DIR / "mod_manifest.json").write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8")
    shutil.copyfile(candidate, CANDIDATE_DIR / f"{ALIAS}.dll")
    shutil.copyfile(ROOT / "9.SRC" / "CharacterModIsolation.pck", CANDIDATE_DIR / f"{ALIAS}.pck")
    shutil.copyfile(ROOT / "9.SRC" / "mod_image.png", CANDIDATE_DIR / "mod_image.png")
    PROBE_DIR.mkdir()
    shutil.copyfile(PROBE_DLL, PROBE_DIR / "ActIsolationProbe.dll")
    shutil.copyfile(HERE / "mod_manifest.json", PROBE_DIR / "mod_manifest.json")

    stdout_path = run_root / "stdout.txt"
    stderr_path = run_root / "stderr.txt"
    game_log = run_root / "game.log"
    result_path = run_root / "result.json"
    env = os.environ.copy()
    env["APPDATA"] = str(appdata)
    env["SteamAppId"] = "2868840"
    env["CMI_ACT_PROBE"] = "1"
    env["CMI_ACT_PROBE_OUT"] = str(result_path)
    cmd = [str(GAME / "SlayTheSpire2.exe"), "--headless", f"--log-file={game_log}"]
    started = time.perf_counter()
    timed_out = False
    forced_after_result = False
    with stdout_path.open("w", encoding="utf-8", newline="\n") as out, stderr_path.open("wb") as err:
        proc = subprocess.Popen(cmd, cwd=str(GAME), env=env, stdout=out, stderr=err)
        deadline = time.monotonic() + args.timeout
        while time.monotonic() < deadline and proc.poll() is None and not result_path.exists():
            time.sleep(0.2)
        if proc.poll() is None:
            if result_path.exists():
                try:
                    proc.wait(timeout=5)
                except subprocess.TimeoutExpired:
                    forced_after_result = True
                    proc.kill()
                    proc.wait(timeout=20)
            else:
                timed_out = True
                proc.kill()
                proc.wait(timeout=20)
    elapsed = round(time.perf_counter() - started, 1)
    for source, target in ((CANDIDATE_DIR, run_root / "staged-candidate"), (PROBE_DIR, run_root / "staged-probe")):
        if source.exists():
            shutil.move(str(source), str(target))
    summary = {
        "name": args.name,
        "candidate": str(candidate),
        "candidate_sha256": sha256(candidate),
        "probe_sha256": sha256(PROBE_DLL),
        "exit_code": proc.returncode,
        "timed_out": timed_out,
        "forced_after_result": forced_after_result,
        "elapsed_seconds": elapsed,
        "result_path": str(result_path),
        "result_exists": result_path.exists(),
        "installed_dll_sha256": sha256(GAME / "mods" / "CharacterModIsolation" / "CharacterModIsolation.dll"),
    }
    (run_root / "summary.json").write_text(json.dumps(summary, ensure_ascii=False, indent=2), encoding="utf-8")
    print(json.dumps(summary, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
