import os
import re
import shutil
import subprocess
import sys
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
REVIEW = ROOT / "8.TEST" / "0.5.2" / "review-20261214"
GAME = Path(os.environ.get("STS2_GAME_DIR", r"C:\Game\Steam\steamapps\common\Slay the Spire 2"))
BASE_APPDATA = ROOT / "TMP" / "0.5.0" / "review-20261213" / "appdata-on"

host_appdata = REVIEW / "steam-appdata-host"
client_appdata = REVIEW / "steam-appdata-client"
for path in (host_appdata, client_appdata):
    if not path.exists():
        shutil.copytree(BASE_APPDATA, path)

def start(role: str, peer_id: int, appdata: Path, lobby: str | None):
    env = os.environ.copy()
    env["APPDATA"] = str(appdata)
    env["SteamAppId"] = "2868840"
    env["CMI_MP_STEAM"] = "1"
    env["CMI_MP_ROLE"] = role
    env["CMI_MP_ID"] = str(peer_id)
    env["CMI_MP_EXPECTED"] = "2"
    if lobby:
        env["CMI_MP_LOBBY"] = lobby
    out_path = REVIEW / f"steam-mp-{role}.stdout"
    err_path = REVIEW / f"steam-mp-{role}.stderr"
    out = out_path.open("w", encoding="utf-8", newline="\n")
    err = err_path.open("wb")
    args = [
        "--headless",
        f"--log-file={REVIEW / f'steam-mp-{role}.game.log'}",
    ]
    proc = subprocess.Popen(
        [str(GAME / "SlayTheSpire2.exe"), *args],
        cwd=str(GAME), env=env, stdout=out, stderr=err,
    )
    return proc, out, err

def read_until(proc, path: Path, pattern: re.Pattern, timeout: float):
    end = time.time() + timeout
    while time.time() < end:
        if path.exists():
            text = path.read_text(encoding="utf-8", errors="replace")
            match = pattern.search(text)
            if match:
                return match
        if proc.poll() is not None:
            return None
        time.sleep(1)
    return None

host = None
client = None
handles = []
try:
    print("starting steam host", flush=True)
    host = start("host", 1, host_appdata, None)
    handles.append(host)
    lobby_match = None
    end = time.time() + 120
    while time.time() < end:
        text = (REVIEW / "steam-mp-host.stdout").read_text(encoding="utf-8", errors="replace")
        lobby_match = re.search(r"\[MPTestProbe\] steam-lobby=(\d+)", text)
        if lobby_match:
            break
        if host[0].poll() is not None:
            break
        time.sleep(1)
    if not lobby_match:
        print("HOST_LOBBY_NOT_FOUND", flush=True)
        print((REVIEW / "steam-mp-host.stdout").read_text(encoding="utf-8", errors="replace")[-4000:])
        sys.exit(2)
    lobby = lobby_match.group(1)
    print(f"HOST_LOBBY={lobby}", flush=True)
    print("starting steam client", flush=True)
    client = start("client", 1001, client_appdata, lobby)
    handles.append(client)
    time.sleep(180)
finally:
    for item in handles:
        proc, out, err = item
        if proc.poll() is None:
            proc.kill()
        try:
            proc.wait(timeout=15)
        except subprocess.TimeoutExpired:
            pass
        out.close()
        err.close()
        print(f"stopped exit={proc.returncode}", flush=True)

for role in ("host", "client"):
    path = REVIEW / f"steam-mp-{role}.stdout"
    print(f"=== {role} ===", flush=True)
    if not path.exists():
        print("missing", flush=True)
        continue
    for line in path.read_text(encoding="utf-8", errors="replace").splitlines():
        if any(key in line for key in (
            "Steamworks", "Steam", "[MPTestProbe]", "policy", "run-start",
            "BeginRun", "started", "joined", "error", "Error", "failed", "Failed",
        )):
            print(line, flush=True)
