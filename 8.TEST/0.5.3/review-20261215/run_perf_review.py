import argparse
import json
import os
import shutil
import subprocess
import threading
import time
from datetime import datetime
from pathlib import Path


ROOT = Path(__file__).resolve().parents[3]
HERE = Path(__file__).resolve().parent
GAME = Path(os.environ.get("STS2_GAME_DIR", r"C:\Game\Steam\steamapps\common\Slay the Spire 2"))
APPDATA_SOURCE = ROOT / "TMP" / "0.5.0" / "review-20261213" / "appdata-on"
WORK = ROOT / "TMP" / "0.5.3" / "review-20261215"
APPDATA = WORK / "appdata-review"
SETTINGS_ON = ROOT / "8.TEST" / "0.5.2" / "review-20261214" / "settings.cmi-on.save"
SETTINGS_OFF = ROOT / "8.TEST" / "0.5.2" / "review-20261214" / "settings.cmi-off.save"
QUIT_SOURCE = ROOT / "TMP" / "0.5.2" / "game-mod-backup" / "QuitProbe-after-tests"

CMI_MARKERS = (
    "[CharacterModIsolation] [init] CharacterModIsolation",
    "[CharacterModIsolation] [patches] installed=",
    "[CharacterModIsolation] [auto] built.",
    "[CharacterModIsolation] [init] main menu ready",
    "[CharacterModIsolation] [cache]",
)
GAME_MARKERS = (
    "[Startup] Time to main menu:",
    "main menu loaded (essential)",
    "main menu loaded (complete)",
    "[QuitProbe] loaded",
    "[QuitProbe] quit scheduled",
    "[QuitProbe] calling quit",
)
ALL_MARKERS = CMI_MARKERS + GAME_MARKERS


def prepare_profile() -> None:
    if APPDATA.exists():
        return
    WORK.mkdir(parents=True, exist_ok=True)
    shutil.copytree(APPDATA_SOURCE, APPDATA)
    profiles = [p.parent for p in APPDATA.glob("SlayTheSpire2/steam/*/settings.save") if p.parent.name.isdigit()]
    if len(profiles) != 1:
        raise SystemExit(f"expected one numeric test profile, got {len(profiles)}")
    settings_path = profiles[0] / "settings.save"
    settings = json.loads(settings_path.read_text(encoding="utf-8-sig"))
    mods = settings.setdefault("mod_settings", {}).setdefault("mod_list", [])
    # Remove evidence-injection probes if a preserved profile ever contains their entries.
    mods[:] = [m for m in mods if m.get("id") not in ("P0Probe", "MPTestProbe", "FaultInjectionProbe")]
    settings["mod_settings"]["mod_list"] = mods
    settings_path.write_text(json.dumps(settings, ensure_ascii=False, indent=2), encoding="utf-8")
    write_cmi_settings(profiles[0])


def profile_path() -> Path:
    prepare_profile()
    profiles = [p.parent for p in APPDATA.glob("SlayTheSpire2/steam/*/settings.save") if p.parent.name.isdigit()]
    if len(profiles) != 1:
        raise SystemExit(f"expected one numeric test profile, got {len(profiles)}")
    return profiles[0]


def write_cmi_settings(profile: Path) -> None:
    target = profile / "mod_data" / "CharacterModIsolation" / "settings.json"
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_text(json.dumps({
        "SchemaVersion": 1,
        "Source": 0,
        "MasterEnabled": True,
        "MultiplayerEnabled": False,
        "FilterCards": True,
        "FilterRelics": True,
        "FilterPotions": True,
        "FilterEvents": True,
        "FilterEncounters": True,
        "FilterAncients": True,
        "FilterActs": True,
        "VerboseLog": False,
        "ManualModIds": [],
        "ManualOnlyDetected": False,
    }, ensure_ascii=False, indent=2), encoding="utf-8")


def restore_settings(label: str) -> None:
    profile = profile_path()
    source = SETTINGS_ON if label == "on" else SETTINGS_OFF
    shutil.copyfile(source, profile / "settings.save")
    write_cmi_settings(profile)


def deploy_quit_probe(name: str) -> tuple[Path, Path]:
    target = GAME / "mods" / "QuitProbe"
    if target.exists():
        raise SystemExit(f"QuitProbe target already exists; inspect before another run: {target}")
    backup = WORK / "game-mod-backup" / f"QuitProbe-after-{name}"
    if backup.exists():
        raise SystemExit(f"backup path already exists: {backup}")
    target.mkdir()
    for file_name in ("QuitProbe.dll", "mod_manifest.json"):
        shutil.copyfile(QUIT_SOURCE / file_name, target / file_name)
    return target, backup


def run_one(kind: str, label: str, repeat: int, timeout: int) -> dict:
    name = f"{kind}-{label}-r{repeat}"
    out_path = HERE / f"{name}.stdout"
    err_path = HERE / f"{name}.stderr"
    for path in (out_path, err_path):
        if path.exists():
            raise SystemExit(f"output already exists: {path}")
    restore_settings(label)
    env = os.environ.copy()
    env["APPDATA"] = str(APPDATA)
    env["SteamAppId"] = "2868840"
    cmd = [str(GAME / "SlayTheSpire2.exe"), "--headless"]
    started_at = datetime.now().astimezone().isoformat(timespec="seconds")
    start = time.perf_counter()
    markers = {}
    lock = threading.Lock()
    proc = None
    probe_backup = None
    probe_target = None
    try:
        if kind == "quit":
            probe_target, probe_backup = deploy_quit_probe(name)
        with out_path.open("w", encoding="utf-8", newline="\n") as out, err_path.open("wb") as err:
            proc = subprocess.Popen(cmd, cwd=str(GAME), env=env, stdout=subprocess.PIPE,
                                    stderr=err, text=True, encoding="utf-8",
                                    errors="replace", bufsize=1)
            assert proc.stdout is not None

            def reader() -> None:
                for line in proc.stdout:
                    elapsed = time.perf_counter() - start
                    out.write(f"{elapsed:9.3f}\t{line.rstrip()}\n")
                    out.flush()
                    for marker in ALL_MARKERS:
                        if marker in line:
                            with lock:
                                markers.setdefault(marker, elapsed)

            thread = threading.Thread(target=reader, daemon=True)
            thread.start()
            deadline = start + timeout
            while time.perf_counter() < deadline and proc.poll() is None:
                with lock:
                    if kind == "startup" and "main menu loaded (complete)" in markers:
                        break
                time.sleep(0.2)
            if kind == "startup" and proc.poll() is None:
                time.sleep(1.0)
            timed_out = proc.poll() is None and not (
                kind == "startup" and "main menu loaded (complete)" in markers)
            if proc.poll() is None:
                proc.kill()
            try:
                proc.wait(timeout=20)
            except subprocess.TimeoutExpired:
                pass
            thread.join(timeout=8)
            wall = time.perf_counter() - start
    finally:
        if proc is not None and proc.poll() is None:
            proc.kill()
            try:
                proc.wait(timeout=20)
            except subprocess.TimeoutExpired:
                pass
        if probe_target is not None and probe_target.exists():
            probe_backup.parent.mkdir(parents=True, exist_ok=True)
            shutil.move(str(probe_target), str(probe_backup))

    result = {
        "name": name,
        "kind": kind,
        "label": label,
        "repeat": repeat,
        "started_at": started_at,
        "finished_at": datetime.now().astimezone().isoformat(timespec="seconds"),
        "exit_code": proc.returncode if proc is not None else None,
        "wall_s": round(wall, 3),
        "timed_out": bool(timed_out),
        "forced_stop": kind == "startup",
        "markers": {k: round(v, 3) for k, v in markers.items()},
        "probe_moved_to": (probe_backup.relative_to(ROOT).as_posix()
                           if probe_backup is not None and probe_backup.exists() else None),
    }
    quit_at = markers.get("[QuitProbe] calling quit")
    if kind == "quit" and quit_at is not None:
        result["quit_to_exit_s"] = round(wall - quit_at, 3)
    return result


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--kind", choices=("startup", "quit"), required=True)
    parser.add_argument("--repeats", type=int, default=3)
    parser.add_argument("--timeout", type=int, default=300)
    parser.add_argument("--repeat-index", type=int, help="run one specific repeat index only")
    parser.add_argument("--only-label", choices=("on", "off"), help="with --repeat-index, run only this arm")
    parser.add_argument("--summary-name", help="override the summary JSON filename")
    args = parser.parse_args()
    print(f"prepare profile...", flush=True)
    prepare_profile()
    print(f"profile ready: {APPDATA}", flush=True)
    results = []
    # Alternate labels to reduce drift between the two arms.
    indices = [args.repeat_index] if args.repeat_index is not None else list(range(1, args.repeats + 1))
    for repeat in indices:
        order = ("on", "off") if repeat % 2 == 1 else ("off", "on")
        if args.only_label is not None:
            order = (args.only_label,)
        for label in order:
            print(f"start {args.kind} {label} r{repeat}", flush=True)
            result = run_one(args.kind, label, repeat, args.timeout)
            results.append(result)
            print(json.dumps(result, ensure_ascii=False), flush=True)
    target = HERE / (args.summary_name or f"perf-{args.kind}.json")
    if target.exists():
        raise SystemExit(f"summary already exists: {target}")
    target.write_text(json.dumps(results, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(f"summary written: {target}", flush=True)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
