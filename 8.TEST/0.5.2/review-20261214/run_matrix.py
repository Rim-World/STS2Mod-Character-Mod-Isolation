import argparse
import json
import os
import shutil
import subprocess
import threading
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
WORK = ROOT / "TMP" / "0.5.2" / "matrix"
REVIEW = ROOT / "8.TEST" / "0.5.2" / "review-20261214"
GAME = Path(os.environ.get("STS2_GAME_DIR", r"C:\Game\Steam\steamapps\common\Slay the Spire 2"))
APPDATA_ROOT = ROOT / "TMP" / "0.5.0" / "review-20261213" / "appdata-on"
BASE_SETTINGS = REVIEW / "settings.enabled.save"
CMI_BASE = WORK / "cmi-auto.json"
PROFILE = None


def profile() -> Path:
    global PROFILE
    if PROFILE is not None:
        return PROFILE
    candidates = [p for p in APPDATA_ROOT.glob("SlayTheSpire2/steam/*/settings.save")
                  if p.parent.name.isdigit()]
    if len(candidates) != 1:
        raise SystemExit(f"expected one numeric profile, got {candidates}")
    PROFILE = candidates[0].parent
    return PROFILE


def restore(settings_source: Path, cmi_source: Path) -> None:
    shutil.copyfile(settings_source, profile() / "settings.save")
    target = profile() / "mod_data" / "CharacterModIsolation" / "settings.json"
    target.parent.mkdir(parents=True, exist_ok=True)
    shutil.copyfile(cmi_source, target)
    # Keep the immediate backup out of the next run's loader path.
    backup = target.with_suffix(".json.backup")
    if backup.exists():
        shutil.copyfile(cmi_source, backup)


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--name", required=True)
    parser.add_argument("--target", default="DEFECT")
    parser.add_argument("--seed", default="20261214")
    parser.add_argument("--mode", default="standard")
    parser.add_argument("--wait", type=int, default=55)
    parser.add_argument("--full", action="store_true")
    parser.add_argument("--manual", action="store_true")
    parser.add_argument("--manual-ids", default="")
    parser.add_argument("--categories", action="store_true")
    parser.add_argument("--perf", action="store_true")
    parser.add_argument("--no-p4", action="store_true")
    parser.add_argument("--settings", default=str(BASE_SETTINGS))
    parser.add_argument("--cmi", default=str(CMI_BASE))
    args = parser.parse_args()

    restore(Path(args.settings), Path(args.cmi))
    out_path = REVIEW / f"matrix-{args.name}.stdout"
    err_path = REVIEW / f"matrix-{args.name}.stderr"
    env = os.environ.copy()
    env["APPDATA"] = str(APPDATA_ROOT)
    env["SteamAppId"] = "2868840"
    env["CMI_PROBE_TARGET"] = args.target
    env["CMI_PROBE_P4"] = "0" if args.no_p4 else "1"
    if args.manual:
        env["CMI_PROBE_MANUAL"] = "1"
    else:
        env.pop("CMI_PROBE_MANUAL", None)
    if args.manual_ids:
        env["CMI_PROBE_MANUAL_IDS"] = args.manual_ids
    else:
        env.pop("CMI_PROBE_MANUAL_IDS", None)
    env["CMI_PROBE_CATEGORIES"] = "1" if args.categories else "0"
    env["CMI_PROBE_PERF"] = "1" if args.perf else "0"

    cmd = [str(GAME / "SlayTheSpire2.exe"), "--headless", "--autoslay",
           f"--seed={args.seed}", f"--mode={args.mode}",
           f"--log-file={REVIEW / ('matrix-' + args.name + '.game.log')}"]
    start = time.perf_counter()
    marker_at = None
    marker = "[P0Probe] context active="
    with out_path.open("w", encoding="utf-8", newline="\n") as out, err_path.open("wb") as err:
        proc = subprocess.Popen(cmd, cwd=str(GAME), env=env, stdout=subprocess.PIPE,
                                stderr=err, text=True, encoding="utf-8",
                                errors="replace", bufsize=1)
        assert proc.stdout is not None

        def reader() -> None:
            nonlocal marker_at
            for line in proc.stdout:
                elapsed = time.perf_counter() - start
                out.write(f"{elapsed:9.3f}\t{line.rstrip()}\n")
                out.flush()
                if marker in line and marker_at is None:
                    marker_at = elapsed

        thread = threading.Thread(target=reader, daemon=True)
        thread.start()
        deadline = start + (1500 if args.full else 300)
        while time.perf_counter() < deadline:
            if proc.poll() is not None:
                break
            if not args.full and marker_at is not None and time.perf_counter() - start > marker_at + args.wait:
                break
            time.sleep(0.2)
        timed_out = proc.poll() is None
        if timed_out:
            proc.kill()
        try:
            proc.wait(timeout=20)
        except subprocess.TimeoutExpired:
            pass
        thread.join(timeout=8)
        total = time.perf_counter() - start

    output = out_path.read_text(encoding="utf-8", errors="replace")
    errors = err_path.read_text(encoding="utf-8", errors="replace")
    failure_markers = (
        "p4 orobas failed", "p4 orobas-event failed", "p4 audit failed",
        "policy-state failed", "[P0Probe] category failed",
        "[P0Probe] manual settings failed", "[P0Probe] audit failed",
        "Unhandled exception", "OutOfMemoryException",
    )
    failures = [line for line in (output + "\n" + errors).splitlines()
                if any(marker in line for marker in failure_markers)]
    print(f"name={args.name} pid={proc.pid} exit={proc.returncode} "
          f"wall={total:.3f}s marker={marker_at} timed_out={timed_out}")
    if failures:
        print("FAILURES:")
        for line in failures[:30]:
            print(line)
        return 1
    for line in output.splitlines():
        if any(key in line for key in (
            "[P0Probe] context", "[P0Probe] run-start", "[P0Probe] cover",
            "[P0Probe] p4 run character", "[P0Probe] p4 splash-audit",
            "[P0Probe] p4 splash-play", "[P0Probe] p4 combat-generation",
            "[P0Probe] p4 color-event", "[P0Probe] p4 color-reward",
            "[P0Probe] p4 kaleidoscope", "[P0Probe] p4 orobas",
            "[P0Probe] manual settings", "[P0Probe] category",
            "[CharacterModIsolation] [patches] installed",
            "[CharacterModIsolation] [auto] built",
            "[CharacterModIsolation] [context] active",
        )):
            print(line)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
