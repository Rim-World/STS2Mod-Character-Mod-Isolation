import hashlib
import json
import os
import shutil
import subprocess
import time
from datetime import datetime
from pathlib import Path


ROOT = Path(__file__).resolve().parents[3]
HERE = Path(__file__).resolve().parent
GAME = Path(os.environ.get("STS2_GAME_DIR", r"C:\Game\Steam\steamapps\common\Slay the Spire 2"))
SOURCE_APPDATA = ROOT / "TMP" / "0.5.3" / "review-20261215" / "appdata-review"
BUILD = ROOT / "TMP" / "0.5.7" / "build"
CANDIDATE = BUILD / "candidate-115" / "CharacterModIsolation.dll"
PROBE = BUILD / "scenario-probe" / "ScenarioProbe.dll"
SRC = ROOT / "9.SRC"
PROBE_SOURCE = ROOT / "8.TEST" / "0.5.7" / "ScenarioProbe"
CANDIDATE_ALIAS = "CharacterModIsolationStateTest"
PROBE_ID = "ScenarioProbe"
EXPECTED_INSTALLED_0_5_3 = "82E3DFD0658567E385BF37C72036653973C9670CA01488BA5D7FF0F89D68D94F"
WORKSHOP_SOURCES = {
    "STS2-RitsuLib": Path(r"C:\Game\Steam\steamapps\workshop\content\2868840\3747602295"),
    "Watcher": Path(r"C:\Game\Steam\steamapps\workshop\content\2868840\3747526116"),
}


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for chunk in iter(lambda: handle.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest().upper()


def profile_path(appdata: Path) -> Path:
    # --force-steam=off makes the game use its platform "default" profile.
    path = appdata / "SlayTheSpire2" / "default" / "1"
    if not (path / "settings.save").is_file():
        raise RuntimeError(f"default platform profile settings missing: {path}")
    return path


def prepare_settings(profile: Path, content_mods: list[str]) -> None:
    settings_path = profile / "settings.save"
    settings = json.loads(settings_path.read_text(encoding="utf-8-sig"))
    old_mods = settings.setdefault("mod_settings", {}).setdefault("mod_list", [])
    old_mods = [mod for mod in old_mods if mod.get("id") not in
                ("P0Probe", "MPTestProbe", "FaultInjectionProbe", "QuitProbe", "MultiplayerStateProbe",
                 PROBE_ID, CANDIDATE_ALIAS)]
    keep_enabled = {"STS2-RitsuLib", *content_mods}
    for mod in old_mods:
        mod["is_enabled"] = mod.get("id") in keep_enabled
    old_mods.append({"id": CANDIDATE_ALIAS, "is_enabled": True, "source": "mods_directory"})
    old_mods.append({"id": PROBE_ID, "is_enabled": True, "source": "mods_directory"})
    settings["mod_settings"]["mod_list"] = old_mods
    settings_path.write_text(json.dumps(settings, ensure_ascii=False, indent=2), encoding="utf-8")


def stage_mods() -> tuple[Path, Path]:
    candidate_dir = GAME / "mods" / CANDIDATE_ALIAS
    probe_dir = GAME / "mods" / PROBE_ID
    for target in (candidate_dir, probe_dir):
        if target.exists():
            raise RuntimeError(f"target already exists; inspect before another run: {target}")
    candidate_dir.mkdir()
    manifest = json.loads((SRC / "mod_manifest.json").read_text(encoding="utf-8-sig"))
    manifest["id"] = CANDIDATE_ALIAS
    manifest["name"] = "Character Mod Isolation Scenario Test Candidate"
    (candidate_dir / "mod_manifest.json").write_text(
        json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8")
    shutil.copyfile(CANDIDATE, candidate_dir / f"{CANDIDATE_ALIAS}.dll")
    shutil.copyfile(SRC / "CharacterModIsolation.pck", candidate_dir / f"{CANDIDATE_ALIAS}.pck")
    shutil.copyfile(SRC / "mod_image.png", candidate_dir / "mod_image.png")
    probe_dir.mkdir()
    shutil.copyfile(PROBE, probe_dir / "ScenarioProbe.dll")
    shutil.copyfile(PROBE_SOURCE / "mod_manifest.json", probe_dir / "mod_manifest.json")
    return candidate_dir, probe_dir


def stage_content_mods(content_mods: list[str]) -> list[Path]:
    staged: list[Path] = []
    seen: set[str] = set()
    for mod_id in ["STS2-RitsuLib", *content_mods]:
        if mod_id in seen:
            continue
        seen.add(mod_id)
        source = WORKSHOP_SOURCES.get(mod_id)
        if source is None or not source.is_dir():
            raise RuntimeError(f"workshop source missing for {mod_id}: {source}")
        target = GAME / "mods" / mod_id
        if target.exists():
            raise RuntimeError(f"target already exists; inspect before another run: {target}")
        shutil.copytree(source, target)
        staged.append(target)
    return staged


def main() -> int:
    import argparse

    parser = argparse.ArgumentParser()
    parser.add_argument("--name", required=True)
    parser.add_argument("--scenario", required=True)
    parser.add_argument("--peers", required=True, help="comma-separated script peer names, host first")
    parser.add_argument("--content-mods", default="Watcher")
    parser.add_argument("--timeout", type=int, default=300)
    parser.add_argument("--port", type=int, default=33820)
    parser.add_argument("--candidate-path")
    parser.add_argument("--probe-path")
    parser.add_argument("--delay-hello-ms", type=int, default=0)
    args = parser.parse_args()
    global CANDIDATE, PROBE
    if args.candidate_path:
        CANDIDATE = Path(args.candidate_path).resolve()
    if args.probe_path:
        PROBE = Path(args.probe_path).resolve()

    peers = [item.strip() for item in args.peers.split(",") if item.strip()]
    content_mods = [item.strip() for item in args.content_mods.split(",") if item.strip()]
    scenario_path = Path(args.scenario).resolve()
    release = json.loads((GAME / "release_info.json").read_text(encoding="utf-8-sig"))
    if release.get("version") != "v0.115.0":
        raise SystemExit(f"requested 0.115.0, but game reports {release.get('version')}")
    for path in (CANDIDATE, PROBE, SOURCE_APPDATA, SRC / "CharacterModIsolation.pck", scenario_path):
        if not path.exists():
            raise SystemExit(f"required input missing: {path}")
    installed = GAME / "mods" / "CharacterModIsolation" / "CharacterModIsolation.dll"
    installed_before = sha256(installed)
    if installed_before != EXPECTED_INSTALLED_0_5_3:
        raise SystemExit("installed 0.5.3 hash is not the expected baseline; stop before deploying")

    started_at = datetime.now().astimezone().isoformat(timespec="seconds")
    temp_root = ROOT / "TMP" / "0.5.7" / "scenario-runs" / args.name
    if temp_root.exists():
        raise SystemExit(f"temporary run directory already exists: {temp_root}")
    temp_root.mkdir(parents=True)
    sync_dir = temp_root / "sync"
    sync_dir.mkdir()
    logs_dir = temp_root / "logs"
    logs_dir.mkdir()
    shutil.copyfile(scenario_path, temp_root / "scenario.txt")
    candidates = probe_dir = None
    content_dirs: list[Path] = []
    processes: dict[str, subprocess.Popen] = {}
    handles = []
    timed_out = False
    exit_codes: dict[str, int | None] = {}
    try:
        for peer in peers:
            appdata = temp_root / peer / "appdata"
            shutil.copytree(SOURCE_APPDATA, appdata, dirs_exist_ok=True)
            prepare_settings(profile_path(appdata), content_mods)
        candidates, probe_dir = stage_mods()
        content_dirs = stage_content_mods(content_mods)

        for peer in peers:
            env = os.environ.copy()
            env["APPDATA"] = str(temp_root / peer / "appdata")
            env["SteamAppId"] = "2868840"
            env["CMI_SCENARIO_PROBE"] = "1"
            env["CMI_SCENARIO_MODS"] = ",".join(content_mods)
            env["CMI_SCENARIO_ROLE"] = peer
            env["CMI_SCENARIO_DELAY_HELLO_MS"] = str(args.delay_hello_ms)
            out_path = logs_dir / f"{peer}.stdout"
            err_path = logs_dir / f"{peer}.stderr"
            scenario_log = logs_dir / f"{peer}.scenario.log"
            cmd = [
                str(GAME / "SlayTheSpire2.exe"), "--headless", "--force-steam=off",
                f"--scenario={temp_root / 'scenario.txt'}",
                f"--mp-peer={peer}", f"--mp-port={args.port}",
                f"--mp-sync={sync_dir}", "--seed=1", "--fast-mode=fast",
                f"--log-file={scenario_log}",
            ]
            out_file = out_path.open("wb")
            err_file = err_path.open("wb")
            handles.extend((out_file, err_file))
            proc = subprocess.Popen(cmd, cwd=str(GAME), env=env, stdout=out_file, stderr=err_file)
            processes[peer] = proc
            print(f"started {peer} pid={proc.pid}", flush=True)

        deadline = time.monotonic() + args.timeout
        while time.monotonic() < deadline and any(proc.poll() is None for proc in processes.values()):
            time.sleep(0.5)
        timed_out = any(proc.poll() is None for proc in processes.values())
        if timed_out:
            for proc in processes.values():
                if proc.poll() is None:
                    proc.kill()
        for proc in processes.values():
            try:
                proc.wait(timeout=20)
            except subprocess.TimeoutExpired:
                pass
        exit_codes = {peer: proc.returncode for peer, proc in processes.items()}
    finally:
        for handle in handles:
            try:
                handle.close()
            except Exception:
                pass
        backup = temp_root / "backups"
        for source, category in ((probe_dir, "probe"), (candidates, "candidate")):
            if source is not None and source.exists():
                backup.mkdir(parents=True, exist_ok=True)
                destination = backup / f"{category}-{source.name}"
                if destination.exists():
                    raise RuntimeError(f"backup destination exists: {destination}")
                shutil.move(str(source), str(destination))
        for source in content_dirs:
            if source.exists():
                backup.mkdir(parents=True, exist_ok=True)
                destination = backup / f"content-{source.name}"
                if destination.exists():
                    raise RuntimeError(f"backup destination exists: {destination}")
                shutil.move(str(source), str(destination))

    installed_after = sha256(installed)
    peer_results = {}
    for peer in peers:
        stdout = (logs_dir / f"{peer}.stdout").read_text(encoding="utf-8", errors="replace")
        stderr = (logs_dir / f"{peer}.stderr").read_text(encoding="utf-8", errors="replace")
        scenario_log = (logs_dir / f"{peer}.scenario.log").read_text(encoding="utf-8", errors="replace") if (logs_dir / f"{peer}.scenario.log").exists() else ""
        combined = "\n".join((stdout, stderr, scenario_log))
        cmi_lines = [line for line in combined.splitlines() if "[CharacterModIsolation]" in line or "[ScenarioProbe]" in line]
        peer_results[peer] = {
            "exit_code": exit_codes.get(peer),
            "scenario_completed": "Scenario completed successfully:" in combined,
            "scenario_started": "Starting multiplayer scenario" in combined,
            "probe_gate": "[ScenarioProbe] release-gate bypass installed" in combined,
            "probe_settings": [line for line in cmi_lines if "[ScenarioProbe] settings" in line],
            "cmi_lines": cmi_lines,
            "unhandled_exceptions": [line for line in combined.splitlines() if "Unhandled exception" in line or "Scenario failed:" in line],
        }
    ok = (not timed_out and all(value == 0 for value in exit_codes.values()) and
          all(peer_results[peer]["scenario_completed"] for peer in peers) and
          installed_after == installed_before)
    summary = {
        "started_at": started_at,
        "finished_at": datetime.now().astimezone().isoformat(timespec="seconds"),
        "name": args.name,
        "game_version": release.get("version"),
        "scenario_sha256": sha256(temp_root / "scenario.txt"),
        "content_mods": content_mods,
        "timed_out": timed_out,
        "exit_codes": exit_codes,
        "candidate_dll_sha256": sha256(CANDIDATE),
        "probe_dll_sha256": sha256(PROBE),
        "installed_0_5_3_before": installed_before,
        "installed_0_5_3_after": installed_after,
        "installed_0_5_3_unchanged": installed_before == installed_after,
        "peers": peer_results,
        "result": "PASS" if ok else "FAIL",
    }
    summary_path = HERE / f"{args.name}.summary.json"
    summary_path.write_text(json.dumps(summary, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(summary, ensure_ascii=False, indent=2))
    return 0 if ok else 1


if __name__ == "__main__":
    raise SystemExit(main())
