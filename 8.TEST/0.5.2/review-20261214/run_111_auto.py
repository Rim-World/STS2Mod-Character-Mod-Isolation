import json, os, shutil, subprocess, threading, time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
REVIEW = ROOT / "8.TEST" / "0.5.2" / "review-20261214"
GAME = Path(os.environ.get("STS2_GAME_DIR", r"C:\Game\Steam\steamapps\common\Slay the Spire 2"))
SUFFIX = os.environ.get("CMI_TEST_SUFFIX", "mgr")
TEST_ROOT = ROOT / "TMP" / "0.5.2" / f"appdata-111-auto-{SUFFIX}"
STEAM_ROOT = Path(os.environ["APPDATA"]) / "SlayTheSpire2" / "steam"
PROFILE_SRC = next(p for p in sorted(STEAM_ROOT.iterdir()) if p.name.isdigit() and (p / "settings.save").exists())
PROFILE_NAME = PROFILE_SRC.name
PROFILE = TEST_ROOT / "SlayTheSpire2" / "steam" / PROFILE_NAME
OUT = REVIEW / f"111-auto-{SUFFIX}-20261214.stdout"
ERR = REVIEW / f"111-auto-{SUFFIX}-20261214.stderr"
TARGET = os.environ.get("CMI_TEST_TARGET", "MGR_MOD_CHARACTER_MGR_CHARACTER")
TIMEOUT = 330
WAIT_AFTER_MARKER = 35

def prepare():
    if not PROFILE.exists():
        PROFILE.parent.mkdir(parents=True, exist_ok=True)
        shutil.copytree(PROFILE_SRC, PROFILE)
    settings = json.loads((PROFILE_SRC / "settings.save").read_text(encoding="utf-8-sig"))
    mods = settings.setdefault("mod_settings", {}).setdefault("mod_list", [])
    disabled = {x.strip() for x in os.environ.get("CMI_TEST_DISABLE", "").split(",") if x.strip()}
    mods = [m for m in mods if m.get("id") != "P0Probe" and m.get("id") not in disabled]
    mods.append({"id": "P0Probe", "is_enabled": True, "source": "mods_directory"})
    settings["mod_settings"]["mod_list"] = mods
    (PROFILE / "settings.save").write_text(json.dumps(settings, ensure_ascii=False, indent=2), encoding="utf-8")
    # Auto mode: no manual list.
    cmi = PROFILE / "mod_data" / "CharacterModIsolation" / "settings.json"
    data = json.loads(cmi.read_text(encoding="utf-8-sig")) if cmi.exists() else {}
    data.update({"SchemaVersion": 1, "Source": 0, "MasterEnabled": True,
                 "MultiplayerEnabled": False, "FilterCards": True, "FilterRelics": True,
                 "FilterPotions": True, "FilterEvents": True, "FilterEncounters": True,
                 "FilterAncients": True, "FilterActs": True, "ManualModIds": [],
                 "ManualOnlyDetected": False, "VerboseLog": False})
    cmi.parent.mkdir(parents=True, exist_ok=True)
    cmi.write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding="utf-8")
    for name in ("modded", "profile1"):
        src = PROFILE / name
        dst = PROFILE / (name + ".hasrun")
        if src.exists() and not dst.exists():
            src.rename(dst)

def main():
    prepare()
    env = os.environ.copy()
    env["APPDATA"] = str(TEST_ROOT)
    env["SteamAppId"] = "2868840"
    env["CMI_PROBE_TARGET"] = TARGET
    env["CMI_PROBE_P4"] = "1"
    start = time.perf_counter()
    with OUT.open("w", encoding="utf-8", newline="\n") as out, ERR.open("wb") as err:
        proc = subprocess.Popen([str(GAME / "SlayTheSpire2.exe"), "--headless", "--autoslay",
                                 "--seed=20261214", "--mode=standard"],
                                cwd=str(GAME), env=env, stdout=subprocess.PIPE, stderr=err,
                                text=True, encoding="utf-8", errors="replace", bufsize=1)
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
        threading.Thread(target=reader, daemon=True).start()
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
        total = time.perf_counter() - start
    text = OUT.read_text(encoding="utf-8", errors="replace")
    errors = ERR.read_text(encoding="utf-8", errors="replace")
    failures = [line for line in (text + "\n" + errors).splitlines()
                if any(m in line for m in ("p4 orobas failed", "p4 orobas-event failed",
                                           "p4 audit failed", "p4 color-event failed",
                                           "policy-state failed"))]
    print(f"exit={proc.returncode} total={total:.3f}s marker={marker_at}")
    if failures:
        print("PROBE FAILURE:")
        for line in failures:
            print(line)
        raise SystemExit(1)
    for line in text.splitlines():
        if any(k in line for k in ("[CharacterModIsolation] [patches]", "[CharacterModIsolation] [context]",
                                   "[CharacterModIsolation] [settings]", "[P0Probe] p4 run character",
                                   "[P0Probe] p4 splash-audit", "[P0Probe] p4 orobas options",
                                   "[P0Probe] p4 orobas-direct", "[P0Probe] p4 color-event",
                                   "RitsuLib Version")):
            print(line)

if __name__ == "__main__":
    main()
