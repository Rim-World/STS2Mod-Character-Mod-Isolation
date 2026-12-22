import json
import os
import subprocess
import sys
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
RUNTIME = Path(os.environ.get("STS2_AUTOSLAY_RUNTIME", ROOT.parent / "STS2-Runtimes" / "STS2-v0.115.0"))
GAME = RUNTIME / "game"
EXE = GAME / "SlayTheSpire2.exe"
APPDATA_ROOT = RUNTIME / "userdata-full"
EVIDENCE = RUNTIME / "_evidence" / "20261222-headless-autoslayer"
PROBE_DIR = GAME / "mods" / "AutoSlayerProbe"
TIMEOUT_SECONDS = int(os.environ.get("STS2_AUTOSLAY_TIMEOUT", "1800"))
SEED = os.environ.get("STS2_AUTOSLAY_SEED", "20261222")


def main() -> int:
    if not EXE.is_file():
        raise SystemExit(f"game executable not found: {EXE}")
    if not (APPDATA_ROOT / "SlayTheSpire2").is_dir():
        raise SystemExit(f"full profile not found: {APPDATA_ROOT}")
    if not (PROBE_DIR / "AutoSlayerProbe.dll").is_file():
        raise SystemExit(f"temporary probe is not deployed: {PROBE_DIR}")
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    stdout_path = EVIDENCE / "autoslay.stdout.log"
    stderr_path = EVIDENCE / "autoslay.stderr.log"
    autoslay_log = EVIDENCE / "autoslay.log"
    result_path = EVIDENCE / "run-result.json"

    env = os.environ.copy()
    env["APPDATA"] = str(APPDATA_ROOT)
    env["SteamAppId"] = "2868840"
    env["CMI_AUTOSLAY_PROBE"] = "1"
    args = [
        str(EXE),
        "--headless",
        "--autoslay",
        f"--seed={SEED}",
        "--mode=standard",
        f"--log-file={autoslay_log}",
    ]
    started = time.time()
    print(f"started_at={time.strftime('%Y-%m-%d %H:%M:%S', time.localtime(started))}", flush=True)
    print(f"seed={SEED} timeout_seconds={TIMEOUT_SECONDS}", flush=True)
    print(f"stdout={stdout_path}", flush=True)
    with stdout_path.open("wb") as out, stderr_path.open("wb") as err:
        proc = subprocess.Popen(args, cwd=str(GAME), env=env, stdout=out, stderr=err)
        timed_out = False
        try:
            proc.wait(timeout=TIMEOUT_SECONDS)
        except subprocess.TimeoutExpired:
            timed_out = True
            proc.kill()
            proc.wait(timeout=20)
        elapsed = time.time() - started
    result = {
        "started_at": time.strftime("%Y-%m-%d %H:%M:%S", time.localtime(started)),
        "ended_at": time.strftime("%Y-%m-%d %H:%M:%S"),
        "elapsed_seconds": round(elapsed, 3),
        "exit_code": proc.returncode,
        "timed_out": timed_out,
        "seed": SEED,
        "args": args[1:],
        "stdout": str(stdout_path),
        "stderr": str(stderr_path),
        "autoslay_log": str(autoslay_log),
    }
    result_path.write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(result, ensure_ascii=False), flush=True)
    return 0 if not timed_out else 1


if __name__ == "__main__":
    sys.exit(main())
