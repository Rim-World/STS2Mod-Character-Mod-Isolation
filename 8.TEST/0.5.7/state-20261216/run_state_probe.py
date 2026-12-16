import hashlib
import json
import os
import shutil
import subprocess
import time
from datetime import datetime
from pathlib import Path


ROOT = Path(__file__).resolve().parents[3]
HERE = Path(__file__).resolve().parent
GAME = Path(os.environ.get("STS2_GAME_DIR", r"C:\Game\Steam\steamapps\common\Slay the Spire 2"))
SOURCE_APPDATA = ROOT / "TMP" / "0.5.3" / "review-20261215" / "appdata-review"
BUILD = ROOT / "TMP" / "0.5.7" / "build"
CANDIDATE = BUILD / "candidate-115" / "CharacterModIsolation.dll"
PROBE = BUILD / "state-probe" / "MultiplayerStateProbe.dll"
SRC = ROOT / "9.SRC"
PROBE_SOURCE = ROOT / "8.TEST" / "0.5.7" / "MultiplayerStateProbe"
CANDIDATE_ALIAS = "CharacterModIsolationStateTest"
PROBE_ID = "MultiplayerStateProbe"
EXPECTED_STATE_CASES = 33
EXPECTED_INSTALLED_0_5_3 = "82E3DFD0658567E385BF37C72036653973C9670CA01488BA5D7FF0F89D68D94F"


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for chunk in iter(lambda: handle.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest().upper()


def profile_path(appdata: Path) -> Path:
    profiles = [path.parent for path in appdata.glob("SlayTheSpire2/steam/*/settings.save")
                if path.parent.name.isdigit()]
    if len(profiles) != 1:
        raise RuntimeError(f"expected one numeric profile, got {len(profiles)}")
    return profiles[0]


def prepare_settings(profile: Path) -> None:
    settings_path = profile / "settings.save"
    settings = json.loads(settings_path.read_text(encoding="utf-8-sig"))
    mods = settings.setdefault("mod_settings", {}).setdefault("mod_list", [])
    mods = [mod for mod in mods if mod.get("id") not in
            ("P0Probe", "MPTestProbe", "FaultInjectionProbe", "QuitProbe", PROBE_ID)]
    for mod in mods:
        if mod.get("id") == "CharacterModIsolation":
            mod["is_enabled"] = False
    mods.append({"id": CANDIDATE_ALIAS, "is_enabled": True, "source": "mods_directory"})
    mods.append({"id": PROBE_ID, "is_enabled": True, "source": "mods_directory"})
    settings["mod_settings"]["mod_list"] = mods
    settings_path.write_text(json.dumps(settings, ensure_ascii=False, indent=2), encoding="utf-8")


def stage_mod(target: Path, source_name: str, alias: str) -> None:
    if target.exists():
        raise RuntimeError(f"target already exists; inspect before another run: {target}")
    target.mkdir()
    manifest = json.loads((SRC / "mod_manifest.json").read_text(encoding="utf-8-sig"))
    manifest["id"] = alias
    manifest["name"] = "Character Mod Isolation Followup Test Candidate"
    (target / "mod_manifest.json").write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8")
    if source_name == "candidate":
        # ModManager loads "<manifest id>.dll" and "<manifest id>.pck" by filename.
        # The assembly identity stays CharacterModIsolation; only the test alias differs.
        shutil.copyfile(CANDIDATE, target / f"{alias}.dll")
        shutil.copyfile(SRC / "CharacterModIsolation.pck", target / f"{alias}.pck")
        shutil.copyfile(SRC / "mod_image.png", target / "mod_image.png")
    else:
        shutil.copyfile(PROBE, target / "MultiplayerStateProbe.dll")
        shutil.copyfile(PROBE_SOURCE / "mod_manifest.json", target / "mod_manifest.json")


def main() -> int:
    import argparse
    global CANDIDATE, PROBE

    parser = argparse.ArgumentParser()
    parser.add_argument("--name", required=True)
    parser.add_argument("--timeout", type=int, default=240)
    parser.add_argument("--variant", choices=("115", "111"), default="115")
    parser.add_argument("--candidate-variant", choices=("115", "111"))
    parser.add_argument("--probe-variant", choices=("115", "111"))
    parser.add_argument("--candidate-path")
    parser.add_argument("--probe-path")
    args = parser.parse_args()
    candidate_variant = args.candidate_variant or args.variant
    probe_variant = args.probe_variant or args.variant
    release = json.loads((GAME / "release_info.json").read_text(encoding="utf-8-sig"))
    game_version = release.get("version")
    expected_game_version = {"115": "v0.115.0", "111": "v0.111.1"}[args.variant]
    if game_version != expected_game_version:
        raise SystemExit(f"requested variant {args.variant}, but game reports {game_version}")
    PROBE = BUILD / f"state-probe-{probe_variant}" / "MultiplayerStateProbe.dll"
    if args.probe_path:
        PROBE = Path(args.probe_path).resolve()
    if candidate_variant == "111":
        CANDIDATE = BUILD / "candidate-111" / "CharacterModIsolation.dll"
    if args.candidate_path:
        CANDIDATE = Path(args.candidate_path).resolve()
    started_at = datetime.now().astimezone().isoformat(timespec="seconds")
    stdout_path = HERE / f"state-{args.name}.stdout"
    stderr_path = HERE / f"state-{args.name}.stderr"
    game_log = HERE / f"state-{args.name}.game.log"
    summary_path = HERE / f"state-{args.name}.summary.json"
    for path in (stdout_path, stderr_path, game_log, summary_path):
        if path.exists():
            raise SystemExit(f"output already exists: {path}")
    for path in (CANDIDATE, PROBE, SOURCE_APPDATA, SRC / "CharacterModIsolation.pck"):
        if not path.exists():
            raise SystemExit(f"required input missing: {path}")

    installed = GAME / "mods" / "CharacterModIsolation" / "CharacterModIsolation.dll"
    installed_hash_before = sha256(installed)
    if installed_hash_before != EXPECTED_INSTALLED_0_5_3:
        raise SystemExit("installed 0.5.3 hash is not the expected baseline; stop before deploying")

    temp_root = ROOT / "TMP" / "0.5.7" / "state-runs" / args.name
    appdata = temp_root / "appdata"
    backup = temp_root / "backups"
    if temp_root.exists():
        raise SystemExit(f"temporary run directory already exists: {temp_root}")
    temp_root.mkdir(parents=True)
    shutil.copytree(SOURCE_APPDATA, appdata, dirs_exist_ok=True)
    profile = profile_path(appdata)
    prepare_settings(profile)

    candidate_dir = GAME / "mods" / CANDIDATE_ALIAS
    probe_dir = GAME / "mods" / PROBE_ID
    stage_mod(candidate_dir, "candidate", CANDIDATE_ALIAS)
    stage_mod(probe_dir, "probe", PROBE_ID)
    proc = None
    exit_code = None
    timed_out = False
    total = 0.0
    try:
        env = os.environ.copy()
        env["APPDATA"] = str(appdata)
        env["SteamAppId"] = "2868840"
        cmd = [str(GAME / "SlayTheSpire2.exe"), "--headless", f"--log-file={game_log}"]
        with stdout_path.open("w", encoding="utf-8", newline="\n") as out, stderr_path.open("wb") as err:
            start = time.perf_counter()
            proc = subprocess.Popen(cmd, cwd=str(GAME), env=env, stdout=out, stderr=err)
            try:
                proc.wait(timeout=args.timeout)
            except subprocess.TimeoutExpired:
                timed_out = True
                proc.kill()
                proc.wait(timeout=20)
            exit_code = proc.returncode
            total = time.perf_counter() - start
    finally:
        for source, category in ((probe_dir, "probe"), (candidate_dir, "candidate")):
            if source.exists():
                backup.mkdir(parents=True, exist_ok=True)
                destination = backup / f"{category}-{source.name}"
                if destination.exists():
                    raise RuntimeError(f"backup destination exists: {destination}")
                shutil.move(str(source), str(destination))

    installed_hash_after = sha256(installed)
    text = stdout_path.read_text(encoding="utf-8", errors="replace")
    err_text = stderr_path.read_text(encoding="utf-8", errors="replace")
    lines = (text + "\n" + err_text).splitlines()
    completed = [line for line in lines if "[MPStateProbe] state complete" in line]
    failed_cases = [line for line in lines if "[MPStateProbe] state name=" in line and "result=FAIL" in line]
    passed_cases = [line for line in lines if "[MPStateProbe] state name=" in line and "result=PASS" in line]
    first_marker_count = text.count("CMI_F12_PROBE_FIRST_MARKER") + err_text.count("CMI_F12_PROBE_FIRST_MARKER")
    suppressed_marker_count = (text.count("CMI_F12_PROBE_SUPPRESSED_MARKER") +
                               err_text.count("CMI_F12_PROBE_SUPPRESSED_MARKER"))
    new_epoch_marker_count = (text.count("CMI_F12_PROBE_NEW_EPOCH_MARKER") +
                              err_text.count("CMI_F12_PROBE_NEW_EPOCH_MARKER"))
    crash_markers = ("Unhandled exception", "OutOfMemoryException", "Fatal error. System.", "CLR: Assert failure")
    crashes = [line for line in lines if any(marker in line for marker in crash_markers)]
    candidate_version = json.loads((SRC / "mod_manifest.json").read_text(encoding="utf-8-sig"))["version"]
    candidate_marker = any(f"CharacterModIsolation {candidate_version}" in line and "[init]" in line
                           for line in lines)
    counts_ok = bool(completed) and f"pass={EXPECTED_STATE_CASES} fail=0" in completed[-1]
    markers_ok = (first_marker_count == 1 and suppressed_marker_count == 0 and
                  new_epoch_marker_count == 1)
    ok = (not timed_out and exit_code == 0 and counts_ok and markers_ok and not failed_cases and
          len(passed_cases) == EXPECTED_STATE_CASES and not crashes and candidate_marker and
          installed_hash_after == installed_hash_before)
    summary = {
        "started_at": started_at,
        "finished_at": datetime.now().astimezone().isoformat(timespec="seconds"),
        "name": args.name,
        "game_version": game_version,
        "candidate_variant": candidate_variant,
        "exit_code": exit_code,
        "timed_out": timed_out,
        "wall_seconds": round(total, 3),
        "probe_passed": len(passed_cases),
        "probe_failed": len(failed_cases),
        "expected_cases": EXPECTED_STATE_CASES,
        "state_complete": completed[-1] if completed else None,
        "failed_cases": failed_cases,
        "f12_first_marker_count": first_marker_count,
        "f12_suppressed_marker_count": suppressed_marker_count,
        "f12_new_epoch_marker_count": new_epoch_marker_count,
        "f12_markers_ok": markers_ok,
        "candidate_version_loaded": candidate_version if candidate_marker else None,
        "installed_0_5_3_before": installed_hash_before,
        "installed_0_5_3_after": installed_hash_after,
        "installed_0_5_3_unchanged": installed_hash_before == installed_hash_after,
        "probe_dll_sha256": sha256(PROBE),
        "candidate_dll_sha256": sha256(CANDIDATE),
        "result": "PASS" if ok else "FAIL",
    }
    summary_path.write_text(json.dumps(summary, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(summary, ensure_ascii=False, indent=2))
    if failed_cases or crashes:
        print("\n".join(failed_cases + crashes))
    return 0 if ok else 1


if __name__ == "__main__":
    raise SystemExit(main())
