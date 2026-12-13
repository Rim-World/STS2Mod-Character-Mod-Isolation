import os
import shutil
import subprocess
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
REVIEW = ROOT / "8.TEST" / "0.5.2" / "review-20261214"
GAME = Path(os.environ.get("STS2_GAME_DIR", r"C:\Game\Steam\steamapps\common\Slay the Spire 2"))

common = ["--headless", "--force-steam=off"]
procs = []


def start(role, peer_id, appdata):
    shutil.copytree(ROOT / "TMP" / "0.5.0" / "review-20261213" / "appdata-on", appdata, dirs_exist_ok=True)
    out = (REVIEW / f"mp3-{role}.stdout").open("w", encoding="utf-8", newline="\n")
    err = (REVIEW / f"mp3-{role}.stderr").open("wb")
    env = os.environ.copy()
    env["APPDATA"] = str(appdata)
    env["SteamAppId"] = "2868840"
    env["CMI_MP_ROLE"] = role
    env["CMI_MP_ID"] = str(peer_id)
    args = common + [f"--log-file={REVIEW / f'mp3-{role}.game.log'}"]
    proc = subprocess.Popen([str(GAME / "SlayTheSpire2.exe"), *args], cwd=str(GAME),
                            env=env, stdout=out, stderr=err)
    procs.append((role, proc, out, err))
    print(f"started {role} pid={proc.pid}", flush=True)


try:
    start("host", 1, REVIEW / "appdata-host")
    time.sleep(30)
    start("leaver", 1000, REVIEW / "appdata-leaver")
    time.sleep(10)
    start("client2", 1001, REVIEW / "appdata-client2")
    time.sleep(260)
finally:
    for role, proc, out, err in procs:
        if proc.poll() is None:
            proc.kill()
        try:
            proc.wait(timeout=15)
        except subprocess.TimeoutExpired:
            pass
        out.close()
        err.close()
        print(f"stopped {role} exit={proc.returncode}", flush=True)

for role in ("host", "leaver", "client2"):
    path = REVIEW / f"mp3-{role}.stdout"
    print(f"=== {role} ===")
    for line in path.read_text(encoding="utf-8", errors="replace").splitlines():
        if any(key in line for key in (
            "[MPTestProbe]", "[multiplayer]", "policy", "run-start",
            "BeginRun", "started", "error", "Error",
        )):
            print(line)
