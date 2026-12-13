import os
import shutil
import subprocess
import threading
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
REVIEW = ROOT / "8.TEST" / "0.5.2" / "review-20261214"
GAME = Path(os.environ.get("STS2_GAME_DIR", r"C:\Game\Steam\steamapps\common\Slay the Spire 2"))
APPDATA_ROOT = REVIEW / "appdata-orobas"
SETTINGS = REVIEW / "settings.enabled.save"
TARGET = "MGR_MOD_CHARACTER_MGR_CHARACTER"
WAIT_AFTER_MARKER = 35
TIMEOUT = 280


def main():
    profiles = [p for p in APPDATA_ROOT.glob("SlayTheSpire2/steam/*/settings.save")
                if p.parent.name.isdigit()]
    if len(profiles) != 1:
        raise SystemExit(f"expected one numeric profile, got {profiles}")
    shutil.copyfile(SETTINGS, profiles[0])
    out_path = REVIEW / "p0-mgr-actual-clean.stdout"
    err_path = REVIEW / "p0-mgr-actual-clean.stderr"
    env = os.environ.copy()
    env["APPDATA"] = str(APPDATA_ROOT)
    env["SteamAppId"] = "2868840"
    env["CMI_PROBE_TARGET"] = TARGET
    env["CMI_PROBE_P4"] = "1"
    env["CMI_PROBE_MANUAL"] = "1"
    start = time.perf_counter()
    with out_path.open("w", encoding="utf-8", newline="\n") as out, err_path.open("wb") as err:
        proc = subprocess.Popen(
            [str(GAME / "SlayTheSpire2.exe"), "--headless", "--autoslay",
             "--seed=20261214", "--mode=standard"],
            cwd=str(GAME), env=env, stdout=subprocess.PIPE, stderr=err,
            text=True, encoding="utf-8", errors="replace", bufsize=1,
        )
        assert proc.stdout is not None
        marker_at = None
        marker = "[P0Probe] p4 run character="

        def reader():
            nonlocal marker_at
            for line in proc.stdout:
                elapsed = time.perf_counter() - start
                out.write(f"{elapsed:9.3f}\t{line.rstrip()}\n")
                out.flush()
                if marker in line and marker_at is None:
                    marker_at = elapsed

        thread = threading.Thread(target=reader, daemon=True)
        thread.start()
        deadline = start + TIMEOUT
        while time.perf_counter() < deadline and proc.poll() is None:
            if marker_at is not None and time.perf_counter() - start > marker_at + WAIT_AFTER_MARKER:
                break
            time.sleep(0.2)
        if proc.poll() is None:
            proc.kill()
        try:
            proc.wait(timeout=15)
        except subprocess.TimeoutExpired:
            pass
        thread.join(timeout=5)
        total = time.perf_counter() - start
    output = out_path.read_text(encoding="utf-8", errors="replace")
    errors = err_path.read_text(encoding="utf-8", errors="replace")
    failures = [line for line in (output + "\n" + errors).splitlines()
                if any(marker in line for marker in (
                    "p4 orobas failed", "p4 orobas-event failed",
                    "p4 audit failed", "policy-state failed"))]
    print(f"pid={proc.pid} exit={proc.returncode} total={total:.3f}s marker={marker_at}")
    if failures:
        print("PROBE FAILURE:")
        for line in failures:
            print(line)
        raise SystemExit(1)
    for line in output.splitlines():
        if any(key in line for key in (
            "[P0Probe] p4 run character", "[P0Probe] p4 orobas",
            "[P0Probe] p4 color-event", "[CharacterModIsolation] [filter]",
            "[CharacterModIsolation] [context]",
        )):
            print(line)


if __name__ == "__main__":
    main()
