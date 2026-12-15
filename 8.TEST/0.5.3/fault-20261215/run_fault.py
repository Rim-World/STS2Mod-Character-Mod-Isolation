import argparse
import json
import os
import re
import shutil
import subprocess
import threading
import time
from datetime import datetime
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
HERE = Path(__file__).resolve().parent
TEST_VERSION = ROOT / "8.TEST" / "0.5.3"
GAME = Path(os.environ.get("STS2_GAME_DIR", r"C:\Game\Steam\steamapps\common\Slay the Spire 2"))
APPDATA_BASE = ROOT / "TMP" / "0.5.0" / "review-20261213" / "appdata-on"
BUILD_DIR = ROOT / "TMP" / "0.5.3" / "fault-build" / "bin"


def prepare_profile(target: Path, disabled: set[str]) -> None:
    if target.exists():
        raise SystemExit(f"test profile already exists: {target}")
    target.parent.mkdir(parents=True, exist_ok=True)
    shutil.copytree(APPDATA_BASE, target)
    profiles = [p.parent for p in target.glob("SlayTheSpire2/steam/*/settings.save") if p.parent.name.isdigit()]
    if len(profiles) != 1:
        raise SystemExit(f"expected one numeric test profile, got {len(profiles)}")
    profile = profiles[0]
    settings_path = profile / "settings.save"
    settings = json.loads(settings_path.read_text(encoding="utf-8-sig"))
    mods = settings.setdefault("mod_settings", {}).setdefault("mod_list", [])
    for mod in mods:
        if mod.get("id") in disabled:
            mod["is_enabled"] = False
    mods = [m for m in mods if m.get("id") not in ("P0Probe", "MPTestProbe", "FaultInjectionProbe")]
    mods.append({"id": "FaultInjectionProbe", "is_enabled": True, "source": "mods_directory"})
    settings["mod_settings"]["mod_list"] = mods
    settings_path.write_text(json.dumps(settings, ensure_ascii=False, indent=2), encoding="utf-8")
    cmi = profile / "mod_data" / "CharacterModIsolation" / "settings.json"
    cmi.parent.mkdir(parents=True, exist_ok=True)
    cmi.write_text(json.dumps({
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


def deploy_probe(name: str) -> tuple[Path, Path]:
    dll = BUILD_DIR / "FaultInjectionProbe.dll"
    if not dll.exists():
        raise SystemExit(f"probe build missing: {dll}")
    target = GAME / "mods" / "FaultInjectionProbe"
    if target.exists():
        raise SystemExit(f"probe target already exists; inspect before another run: {target}")
    target.mkdir()
    shutil.copyfile(dll, target / "FaultInjectionProbe.dll")
    shutil.copyfile(TEST_VERSION / "FaultInjectionProbe" / "mod_manifest.json", target / "mod_manifest.json")
    backup = ROOT / "TMP" / "0.5.3" / "game-mod-backup" / f"FaultInjectionProbe-after-{name}"
    if backup.exists():
        raise SystemExit(f"backup path already exists: {backup}")
    return target, backup


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--name", required=True)
    parser.add_argument("--target", default="DEFECT")
    parser.add_argument("--suite", choices=("cards", "noncards"), default="noncards")
    parser.add_argument("--seed", default="20261215")
    parser.add_argument("--timeout", type=int, default=420)
    parser.add_argument("--profile", help="existing prepared test APPDATA; otherwise create appdata-fault-<name>")
    parser.add_argument("--disable", default="Loadout",
                        help="comma-separated unrelated mod ids to disable in the new test profile")
    args = parser.parse_args()

    started_at = datetime.now().astimezone().isoformat(timespec="seconds")
    stdout_path = HERE / f"fault-{args.name}.stdout"
    stderr_path = HERE / f"fault-{args.name}.stderr"
    game_log = HERE / f"fault-{args.name}.game.log"
    summary_path = HERE / f"fault-{args.name}.summary.out"
    for path in (stdout_path, stderr_path, game_log, summary_path):
        if path.exists():
            raise SystemExit(f"output already exists: {path}")

    profile = Path(args.profile) if args.profile else ROOT / "TMP" / "0.5.3" / f"appdata-fault-{args.name}"
    if args.profile:
        if not profile.exists():
            raise SystemExit(f"profile missing: {profile}")
    else:
        prepare_profile(profile, {item.strip() for item in args.disable.split(",") if item.strip()})

    deployed, backup = deploy_probe(args.name)
    moved = False
    proc = None
    out = None
    err = None
    timed_out = False
    exit_code = None
    total = 0.0
    try:
        env = os.environ.copy()
        env["APPDATA"] = str(profile)
        env["SteamAppId"] = "2868840"
        env["CMI_FAULT_TARGET"] = args.target
        env["CMI_FAULT_SUITE"] = args.suite
        cmd = [str(GAME / "SlayTheSpire2.exe"), "--headless", "--autoslay",
               f"--seed={args.seed}", "--mode=standard", f"--log-file={game_log}"]
        t0 = time.perf_counter()
        with stdout_path.open("w", encoding="utf-8", newline="\n") as out, stderr_path.open("wb") as err:
            proc = subprocess.Popen(cmd, cwd=str(GAME), env=env, stdout=subprocess.PIPE,
                                    stderr=err, text=True, encoding="utf-8", errors="replace", bufsize=1)
            assert proc.stdout is not None

            def reader() -> None:
                for line in proc.stdout:
                    elapsed = time.perf_counter() - t0
                    out.write(f"{elapsed:9.3f}\t{line.rstrip()}\n")
                    out.flush()

            thread = threading.Thread(target=reader, daemon=True)
            thread.start()
            deadline = t0 + args.timeout
            while time.perf_counter() < deadline and proc.poll() is None:
                time.sleep(0.25)
            if proc.poll() is None:
                timed_out = True
                proc.kill()
            try:
                proc.wait(timeout=20)
            except subprocess.TimeoutExpired:
                pass
            thread.join(timeout=8)
            total = time.perf_counter() - t0
            exit_code = proc.returncode
    finally:
        if proc is not None and proc.poll() is None:
            proc.kill()
            proc.wait(timeout=20)
        if deployed.exists():
            backup.parent.mkdir(parents=True, exist_ok=True)
            shutil.move(str(deployed), str(backup))
            moved = True
        if backup.exists():
            print(f"probe moved out of game: {backup.name}")

    text = stdout_path.read_text(encoding="utf-8", errors="replace")
    errors = stderr_path.read_text(encoding="utf-8", errors="replace")
    combined_lines = text.splitlines() + errors.splitlines()
    probe_lines = [line for line in combined_lines if "[FaultProbe]" in line]
    checks = [line for line in probe_lines if " CHECK " in line]
    failures = [line for line in checks if " status=FAIL " in line]
    complete = [line for line in probe_lines if "tests complete" in line]
    cmi_fault_logs = [line for line in combined_lines
                      if "[CharacterModIsolation]" in line and "FaultInjectedException" in line]
    floors = [int(match.group(1)) for match in re.finditer(r"\[AutoSlay\] Entering .*?Floor (\d+)", text)]
    fatal = [line for line in (text + "\n" + errors).splitlines()
             if any(marker in line for marker in ("Unhandled exception", "OutOfMemoryException",
                                                   "CLR: Assert failure", "Fatal error. System."))]
    passed = sum(1 for line in checks if " status=PASS " in line)
    counts_ok = bool(complete) and " fail=0" in complete[-1]
    minimum_fault_logs = 2 if args.suite == "cards" else 10
    result_ok = (not timed_out and exit_code == 0 and counts_ok and not failures and not fatal
                 and len(cmi_fault_logs) >= minimum_fault_logs and bool(floors) and max(floors) >= 2)

    lines = [
        "RQ-012 fault injection driver summary",
        f"started_at={started_at}",
        f"finished_at={datetime.now().astimezone().isoformat(timespec='seconds')}",
        f"name={args.name} suite={args.suite} target_character={args.target} seed={args.seed} disabled_mods={args.disable}",
        f"exit_code={exit_code} timed_out={timed_out} wall={total:.3f}s probe_moved_out={moved}",
        f"probe_passed={passed} probe_failed={len(failures)} complete={complete[-1] if complete else 'missing'}",
        f"cmi_fault_log_lines={len(cmi_fault_logs)} autoslay_max_floor={max(floors) if floors else 'missing'} fatal_lines={len(fatal)}",
        f"result={'PASS' if result_ok else 'FAIL'}",
        "",
    ]
    if failures:
        lines.append("FAILED CHECKS")
        lines.extend(failures)
        lines.append("")
    lines.append("CHECK LINES")
    lines.extend(checks)
    lines.append("")
    lines.append("CMI FAULT LOG LINES")
    lines.extend(cmi_fault_logs)
    lines.append("")
    if fatal:
        lines.append("FATAL LINES")
        lines.extend(fatal)
        lines.append("")
    lines.extend(["PROBE LINES", *probe_lines])
    summary_path.write_text("\n".join(lines) + "\n", encoding="utf-8")
    print("\n".join(lines[:8 + len(failures)]))
    return 0 if result_ok else 1


if __name__ == "__main__":
    raise SystemExit(main())
