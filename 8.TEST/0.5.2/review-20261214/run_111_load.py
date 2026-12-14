import json, os, shutil, subprocess, threading, time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
REVIEW = ROOT / "8.TEST" / "0.5.2" / "review-20261214"
GAME = Path(os.environ.get("STS2_GAME_DIR", r"C:\Game\Steam\steamapps\common\Slay the Spire 2"))
TEST_ROOT = ROOT / "TMP" / "0.5.2" / "appdata-111-load"
STEAM_ROOT = Path(os.environ["APPDATA"]) / "SlayTheSpire2" / "steam"
PROFILE_SRC = next(p for p in sorted(STEAM_ROOT.iterdir()) if p.name.isdigit() and (p / "settings.save").exists())
PROFILE_NAME = PROFILE_SRC.name
PROFILE = TEST_ROOT / "SlayTheSpire2" / "steam" / PROFILE_NAME
OUT = REVIEW / "111-load-20261214.stdout"
ERR = REVIEW / "111-load-20261214.stderr"
TIMEOUT = 150

def prepare():
    if not PROFILE.exists():
        PROFILE.parent.mkdir(parents=True, exist_ok=True)
        shutil.copytree(PROFILE_SRC, PROFILE)
    settings = json.loads((PROFILE_SRC / "settings.save").read_text(encoding="utf-8-sig"))
    mods = settings.setdefault("mod_settings", {}).setdefault("mod_list", [])
    # load-only run: do not enable test probe
    mods = [m for m in mods if m.get("id") != "P0Probe"]
    settings["mod_settings"]["mod_list"] = mods
    (PROFILE / "settings.save").write_text(json.dumps(settings, ensure_ascii=False, indent=2), encoding="utf-8")

def main():
    prepare()
    env = os.environ.copy()
    env["APPDATA"] = str(TEST_ROOT)
    env["SteamAppId"] = "2868840"
    start = time.perf_counter()
    with OUT.open("w", encoding="utf-8", newline="\n") as out, ERR.open("wb") as err:
        proc = subprocess.Popen([str(GAME / "SlayTheSpire2.exe"), "--headless"], cwd=str(GAME),
                                env=env, stdout=subprocess.PIPE, stderr=err,
                                text=True, encoding="utf-8", errors="replace", bufsize=1)
        marker_at = None
        marker = "[CharacterModIsolation] [patches] installed="
        def reader():
            nonlocal marker_at
            for line in proc.stdout:
                elapsed = time.perf_counter() - start
                out.write(f"{elapsed:9.3f}\t{line.rstrip()}\n")
                out.flush()
                if marker in line and marker_at is None:
                    marker_at = elapsed
        threading.Thread(target=reader, daemon=True).start()
        deadline = start + TIMEOUT
        while time.perf_counter() < deadline and proc.poll() is None:
            if marker_at is not None and time.perf_counter() - start > marker_at + 12:
                break
            time.sleep(0.2)
        if proc.poll() is None:
            proc.kill()
        try:
            proc.wait(timeout=15)
        except subprocess.TimeoutExpired:
            pass
        total = time.perf_counter() - start
    text = OUT.read_text(encoding="utf-8", errors="replace")
    print(f"exit={proc.returncode} total={total:.3f}s marker={marker_at}")
    for line in text.splitlines():
        if any(k in line for k in ("[CharacterModIsolation] [patches]", "[CharacterModIsolation] [settings]",
                                   "[CharacterModIsolation] [mods]", "RitsuLib Version", "failed=")):
            print(line)

if __name__ == "__main__":
    main()
