import argparse
import os
import shutil
import subprocess
import threading
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
REVIEW = ROOT / "8.TEST" / "0.5.2" / "review-20261214"
WORK = ROOT / "TMP" / "0.5.2" / "perf"
GAME = Path(os.environ.get("STS2_GAME_DIR", r"C:\Game\Steam\steamapps\common\Slay the Spire 2"))
APPDATA_ROOT = ROOT / "TMP" / "0.5.0" / "review-20261213" / "appdata-on"


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("kind", choices=["startup", "quit"])
    parser.add_argument("label", choices=["on", "off"])
    args = parser.parse_args()
    settings = REVIEW / f"settings.cmi-{args.label}.save"
    profiles = [p for p in APPDATA_ROOT.glob("SlayTheSpire2/steam/*/settings.save")
                if p.parent.name.isdigit()]
    if len(profiles) != 1:
        raise SystemExit(f"expected one numeric profile, got {profiles}")
    shutil.copyfile(settings, profiles[0])
    out_path = REVIEW / f"perf-{args.kind}-{args.label}.stdout"
    err_path = REVIEW / f"perf-{args.kind}-{args.label}.stderr"
    env = os.environ.copy()
    env["APPDATA"] = str(APPDATA_ROOT)
    env["SteamAppId"] = "2868840"
    start = time.perf_counter()
    markers = {}
    lock = threading.Lock()
    with out_path.open("w", encoding="utf-8", newline="\n") as out, err_path.open("wb") as err:
        proc = subprocess.Popen(
            [str(GAME / "SlayTheSpire2.exe"), "--headless"],
            cwd=str(GAME), env=env, stdout=subprocess.PIPE, stderr=err,
            text=True, encoding="utf-8", errors="replace", bufsize=1)
        assert proc.stdout is not None

        def reader() -> None:
            for line in proc.stdout:
                elapsed = time.perf_counter() - start
                out.write(f"{elapsed:9.3f}\t{line.rstrip()}\n")
                out.flush()
                for marker in (
                    "[patches] installed=",
                    "main menu loaded (essential)",
                    "main menu loaded (complete)",
                    "[init] main menu ready",
                    "[QuitProbe] loaded",
                    "[QuitProbe] calling quit",
                ):
                    if marker in line:
                        with lock:
                            markers.setdefault(marker, elapsed)

        thread = threading.Thread(target=reader, daemon=True)
        thread.start()
        deadline = start + 300
        while time.perf_counter() < deadline:
            if proc.poll() is not None:
                break
            with lock:
                if args.kind == "startup" and "main menu loaded (complete)" in markers:
                    break
                if args.kind == "quit" and "[QuitProbe] calling quit" in markers:
                    break
            time.sleep(0.2)
        if args.kind == "startup":
            time.sleep(1.0)
        if proc.poll() is None and args.kind == "startup":
            proc.kill()
        try:
            proc.wait(timeout=30)
        except subprocess.TimeoutExpired:
            proc.kill()
        thread.join(timeout=8)
        total = time.perf_counter() - start
    print(f"kind={args.kind} label={args.label} pid={proc.pid} exit={proc.returncode} wall={total:.3f}s")
    for key in markers:
        print(f"{key!r}: {markers[key]}")
    if args.kind == "quit" and "[QuitProbe] calling quit" in markers:
        print(f"quit_to_exit={total - markers['[QuitProbe] calling quit']:.3f}s")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
