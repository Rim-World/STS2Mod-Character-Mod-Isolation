import os
import shutil
import subprocess
import sys
import threading
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
REVIEW = ROOT / "TMP" / "0.5.0" / "review-20261213"
GAME = Path(r"C:\Game\Steam\steamapps\common\Slay the Spire 2")
TIMEOUT = 300


def main():
    label = sys.argv[1] if len(sys.argv) > 1 else "on"
    if label not in ("on", "off"):
        raise SystemExit("usage: run_quit.py on|off")
    state = "enabled" if label == "on" else "disabled"
    appdata_root = REVIEW / f"appdata-{label}"
    settings = REVIEW / f"settings.{state}.save"
    profiles = [p for p in appdata_root.glob("SlayTheSpire2/steam/*/settings.save") if p.parent.name.isdigit()]
    if len(profiles) != 1:
        raise SystemExit(f"expected one numeric profile, got {profiles}")
    settings_path = profiles[0]
    shutil.copyfile(settings, settings_path)

    out_path = REVIEW / f"quit-{label}-stdout.log"
    err_path = REVIEW / f"quit-{label}-stderr.log"
    env = os.environ.copy()
    env["APPDATA"] = str(appdata_root)
    env["SteamAppId"] = "2868840"

    start = time.perf_counter()
    with out_path.open("w", encoding="utf-8", newline="\n") as out, err_path.open("wb") as err:
        proc = subprocess.Popen(
            [str(GAME / "SlayTheSpire2.exe"), "--headless"],
            cwd=str(GAME),
            env=env,
            stdout=subprocess.PIPE,
            stderr=err,
            text=True,
            encoding="utf-8",
            errors="replace",
            bufsize=1,
        )
        assert proc.stdout is not None
        markers = {}
        lock = threading.Lock()

        def reader():
            for line in proc.stdout:
                elapsed = time.perf_counter() - start
                out.write(f"{elapsed:9.3f}\t{line.rstrip()}\n")
                out.flush()
                for marker in (
                    "main menu loaded (essential)",
                    "main menu loaded (complete)",
                    "[init] main menu ready",
                    "[QuitProbe] loaded",
                    "[QuitProbe] quit scheduled",
                    "[QuitProbe] calling quit",
                ):
                    if marker in line:
                        with lock:
                            markers.setdefault(marker, elapsed)

        thread = threading.Thread(target=reader, daemon=True)
        thread.start()
        deadline = start + TIMEOUT
        while time.perf_counter() < deadline and proc.poll() is None:
            time.sleep(0.2)
        if proc.poll() is None:
            proc.kill()
        try:
            proc.wait(timeout=15)
        except subprocess.TimeoutExpired:
            pass
        thread.join(timeout=5)
        exit_time = time.perf_counter() - start

    print(f"label={label} pid={proc.pid} exit={proc.returncode} wall={exit_time:.3f}s")
    for key in (
        "main menu loaded (essential)",
        "[QuitProbe] quit scheduled",
        "[QuitProbe] calling quit",
        "[init] main menu ready",
        "main menu loaded (complete)",
    ):
        print(f"{key!r}: {markers.get(key)}")
    quit_at = markers.get("[QuitProbe] calling quit")
    if quit_at is not None:
        print(f"quit_to_exit={exit_time - quit_at:.3f}s")


if __name__ == "__main__":
    main()
