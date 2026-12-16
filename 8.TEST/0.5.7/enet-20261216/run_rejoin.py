import hashlib
import json
import os
import shutil
import subprocess
import threading
import time
from datetime import datetime
from pathlib import Path


ROOT = Path(__file__).resolve().parents[3]
HERE = Path(__file__).resolve().parent
GAME = Path(os.environ.get("STS2_GAME_DIR", r"C:\Game\Steam\steamapps\common\Slay the Spire 2"))
SOURCE_APPDATA = ROOT / "TMP" / "0.5.3" / "review-20261215" / "appdata-review"
SRC = ROOT / "9.SRC"
PROBE_SOURCE = ROOT / "8.TEST" / "0.5.7" / "MultiplayerStateProbe"
CANDIDATE_ALIAS = "CharacterModIsolationStateTest"
PROBE_ID = "MultiplayerStateProbe"
EXPECTED_INSTALLED_0_5_3 = "82E3DFD0658567E385BF37C72036653973C9670CA01488BA5D7FF0F89D68D94F"


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for chunk in iter(lambda: handle.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest().upper()


def profile_path(appdata: Path) -> Path:
    profiles = [path.parent for path in appdata.glob("SlayTheSpire2/steam/*/settings.save")
                if path.parent.name.isdigit()]
    if len(profiles) != 1:
        raise RuntimeError(f"expected one numeric profile, got {len(profiles)}")
    return profiles[0]


def prepare_settings(profile: Path) -> None:
    settings_path = profile / "settings.save"
    settings = json.loads(settings_path.read_text(encoding="utf-8-sig"))
    mods = settings.setdefault("mod_settings", {}).setdefault("mod_list", [])
    mods = [mod for mod in mods if mod.get("id") not in
            ("P0Probe", "MPTestProbe", "FaultInjectionProbe", "QuitProbe", PROBE_ID, CANDIDATE_ALIAS)]
    for mod in mods:
        mod["is_enabled"] = mod.get("id") == "STS2-RitsuLib"
    mods.append({"id": CANDIDATE_ALIAS, "is_enabled": True, "source": "mods_directory"})
    mods.append({"id": PROBE_ID, "is_enabled": True, "source": "mods_directory"})
    settings["mod_settings"]["mod_list"] = mods
    settings_path.write_text(json.dumps(settings, ensure_ascii=False, indent=2), encoding="utf-8")


def stage_mods(candidate: Path, probe: Path) -> tuple[Path, Path]:
    candidate_dir = GAME / "mods" / CANDIDATE_ALIAS
    probe_dir = GAME / "mods" / PROBE_ID
    for target in (candidate_dir, probe_dir):
        if target.exists():
            raise RuntimeError(f"target already exists; inspect before another run: {target}")
    candidate_dir.mkdir()
    manifest = json.loads((SRC / "mod_manifest.json").read_text(encoding="utf-8-sig"))
    manifest["id"] = CANDIDATE_ALIAS
    manifest["name"] = "Character Mod Isolation Rejoin Test Candidate"
    (candidate_dir / "mod_manifest.json").write_text(
        json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8")
    shutil.copyfile(candidate, candidate_dir / f"{CANDIDATE_ALIAS}.dll")
    shutil.copyfile(SRC / "CharacterModIsolation.pck", candidate_dir / f"{CANDIDATE_ALIAS}.pck")
    shutil.copyfile(SRC / "mod_image.png", candidate_dir / "mod_image.png")
    probe_dir.mkdir()
    shutil.copyfile(probe, probe_dir / "MultiplayerStateProbe.dll")
    shutil.copyfile(PROBE_SOURCE / "mod_manifest.json", probe_dir / "mod_manifest.json")
    return candidate_dir, probe_dir


class Collector:
    def __init__(self, pipe, path: Path):
        self.lines: list[tuple[float, str]] = []
        self.lock = threading.Lock()
        self.thread = threading.Thread(target=self.run, args=(pipe, path), daemon=True)
        self.thread.start()

    def run(self, pipe, path: Path) -> None:
        with path.open("w", encoding="utf-8", newline="\n") as out:
            for line in pipe:
                now = time.monotonic()
                out.write(line)
                out.flush()
                with self.lock:
                    self.lines.append((now, line.rstrip()))

    def snapshot(self) -> list[tuple[float, str]]:
        with self.lock:
            return list(self.lines)

    def first(self, marker: str, timeout: float, after: float = 0.0) -> tuple[float, str] | None:
        deadline = time.monotonic() + timeout
        while time.monotonic() < deadline:
            for stamp, line in self.snapshot():
                if stamp >= after and marker in line:
                    return stamp, line
            time.sleep(0.05)
        return None


def main() -> int:
    import argparse

    parser = argparse.ArgumentParser()
    parser.add_argument("--name", required=True)
    parser.add_argument("--candidate-path", required=True)
    parser.add_argument("--probe-path", required=True)
    parser.add_argument("--timeout", type=int, default=260)
    args = parser.parse_args()

    candidate = Path(args.candidate_path).resolve()
    probe = Path(args.probe_path).resolve()
    release = json.loads((GAME / "release_info.json").read_text(encoding="utf-8-sig"))
    if release.get("version") != "v0.115.0":
        raise SystemExit(f"requested 0.115.0, but game reports {release.get('version')}")
    for path in (candidate, probe, SOURCE_APPDATA, SRC / "CharacterModIsolation.pck"):
        if not path.exists():
            raise SystemExit(f"required input missing: {path}")
    installed = GAME / "mods" / "CharacterModIsolation" / "CharacterModIsolation.dll"
    installed_before = sha256(installed)
    if installed_before != EXPECTED_INSTALLED_0_5_3:
        raise SystemExit("installed 0.5.3 hash is not the expected baseline; stop before deploying")

    started_at = datetime.now().astimezone().isoformat(timespec="seconds")
    temp_root = ROOT / "TMP" / "0.5.7" / "rejoin-runs" / args.name
    if temp_root.exists():
        raise SystemExit(f"temporary run directory already exists: {temp_root}")
    temp_root.mkdir(parents=True)
    logs_dir = HERE / "rejoin-logs"
    logs_dir.mkdir(exist_ok=True)
    appdata = temp_root / "appdata"
    shutil.copytree(SOURCE_APPDATA, appdata, dirs_exist_ok=True)
    prepare_settings(profile_path(appdata))
    gate = temp_root / "rejoin.flag"
    quit_file = temp_root / "quit.flag"
    processes: dict[str, subprocess.Popen] = {}
    collectors: dict[str, Collector] = {}
    error_handles = []
    candidate_dir = probe_dir = None
    events: dict[str, float | str | bool] = {}
    timed_out = False
    exit_codes: dict[str, int | None] = {}
    try:
        candidate_dir, probe_dir = stage_mods(candidate, probe)

        def start(role: str, env_extra: dict[str, str]) -> None:
            env = os.environ.copy()
            env["APPDATA"] = str(appdata)
            env["SteamAppId"] = "2868840"
            env["CMI_MP_ROLE"] = role
            env["CMI_MP_ID"] = "1" if role == "host" else ("1001" if role == "client2" else "1002")
            env["CMI_MP_QUIT_FILE"] = str(quit_file)
            env["CMI_MP_OPEN_DELAY_SECONDS"] = "80"
            env.update(env_extra)
            out_path = logs_dir / f"{args.name}.{role}.stdout"
            err_path = logs_dir / f"{args.name}.{role}.stderr"
            if out_path.exists() or err_path.exists():
                raise RuntimeError(f"output exists for {role}: {out_path}")
            err = err_path.open("wb")
            error_handles.append(err)
            proc = subprocess.Popen(
                [str(GAME / "SlayTheSpire2.exe"), "--headless"],
                cwd=str(GAME), env=env, stdout=subprocess.PIPE, stderr=err,
                text=True, encoding="utf-8", errors="replace", bufsize=1)
            processes[role] = proc
            collectors[role] = Collector(proc.stdout, out_path)
            print(f"started {role} pid={proc.pid}", flush=True)

        start("rejoiner", {"CMI_MP_REJOIN": "1", "CMI_MP_REJOIN_GATE_FILE": str(gate)})
        start("host", {"CMI_MP_EXPECTED": "3"})
        start("client2", {})
        start("late", {})
        start_handshake = collectors["host"].first("handshake complete kind=start", args.timeout)
        if start_handshake is None:
            raise RuntimeError("the three-peer start handshake never completed")
        events["start_handshake_seen_at"] = datetime.now().astimezone().isoformat(timespec="seconds")
        run_ready = collectors["host"].first("[MPStateProbe] host run-ready", 150, after=start_handshake[0])
        if run_ready is None:
            raise RuntimeError("host never entered the multiplayer run after the handshake")
        events["run_ready_line"] = run_ready[1]
        time.sleep(2)
        if collectors["rejoiner"].first("waiting for rejoin gate", 5) is None:
            # It may already have passed startup and be waiting; absence is not fatal if alive.
            events["rejoiner_gate_prompt_seen"] = False
        else:
            events["rejoiner_gate_prompt_seen"] = True
        time.sleep(4)

        # Force the original peer 1002 to vanish without a goodbye.
        late_proc = processes["late"]
        if late_proc.poll() is not None:
            raise RuntimeError(f"original late peer already exited: {late_proc.returncode}")
        killed_at = time.monotonic()
        late_proc.kill()
        late_proc.wait(timeout=15)
        leave = collectors["host"].first("host observed client-disconnected peer=1002", 45, after=killed_at)
        if leave is None:
            raise RuntimeError("host did not observe original peer 1002 disconnect")
        events["seconds_to_notice_forced_departure"] = round(leave[0] - killed_at, 3)
        events["host_departure_line"] = leave[1]
        time.sleep(1)

        gate_written = time.monotonic()
        gate.write_text("go\n", encoding="utf-8")
        rejoiner_result = collectors["rejoiner"].first("[MPStateProbe] rejoin result", 60, after=gate_written)
        rejoin_failure = collectors["rejoiner"].first("[MPStateProbe] rejoin failed", 1, after=gate_written)
        rejoin_success = collectors["rejoiner"].first("[MPStateProbe] rejoin success", 15, after=gate_written)
        host_rejoin_ack = collectors["host"].first("handshake complete kind=rejoin", 15)
        if rejoiner_result is not None:
            events["seconds_to_rejoin_response"] = round(rejoiner_result[0] - gate_written, 3)
            events["rejoiner_result_line"] = rejoiner_result[1]
        if rejoin_success is not None:
            events["rejoin_success_line"] = rejoin_success[1]
        if host_rejoin_ack is not None:
            events["seconds_to_host_rejoin_handshake"] = round(host_rejoin_ack[0] - gate_written, 3)
            events["host_rejoin_line"] = host_rejoin_ack[1]
        if rejoin_failure is not None:
            events["rejoiner_failure_line"] = rejoin_failure[1]
        time.sleep(2)
        quit_file.write_text("quit\n", encoding="utf-8")
        deadline = time.monotonic() + 40
        while time.monotonic() < deadline and any(
                role != "late" and proc.poll() is None for role, proc in processes.items()):
            time.sleep(0.2)
        timed_out = any(role != "late" and proc.poll() is None for role, proc in processes.items())
        if timed_out:
            for proc in processes.values():
                if proc.poll() is None:
                    proc.kill()
        for role, proc in processes.items():
            try:
                proc.wait(timeout=10)
            except subprocess.TimeoutExpired:
                pass
        exit_codes = {role: proc.returncode for role, proc in processes.items()}
    finally:
        for proc in processes.values():
            if proc.poll() is None:
                proc.kill()
        for handle in error_handles:
            try:
                handle.close()
            except Exception:
                pass
        backup = temp_root / "backups"
        for source, category in ((probe_dir, "probe"), (candidate_dir, "candidate")):
            if source is not None and source.exists():
                backup.mkdir(parents=True, exist_ok=True)
                destination = backup / f"{category}-{source.name}"
                if destination.exists():
                    raise RuntimeError(f"backup destination exists: {destination}")
                shutil.move(str(source), str(destination))

    installed_after = sha256(installed)
    host_text = "\n".join(line for _, line in collectors["host"].snapshot())
    rejoiner_text = "\n".join(line for _, line in collectors["rejoiner"].snapshot())
    client_text = "\n".join(line for _, line in collectors["client2"].snapshot())
    conditions = {
        "initial_three_player_handshake": "handshake complete kind=start" in host_text and
            all("policy applied origin=client" in "\n".join(line for _, line in collectors[role].snapshot())
                for role in ("client2", "late")),
        "forced_departure_observed": events.get("host_departure_line", "").find("peer=1002") >= 0,
        "rejoiner_saw_running_result": events.get("rejoiner_result_line", "").find("state=Running") >= 0,
        "rejoiner_got_response": events.get("rejoin_success_line", "").find("players=3") >= 0,
        "host_sent_rejoin_policy": "[multiplayer] rejoin policy sent peer=1002" in host_text,
        "host_completed_rejoin_handshake": "[multiplayer] handshake complete kind=rejoin" in host_text,
        "rejoiner_applied_policy": "policy applied origin=client" in rejoiner_text and
            "multiplayer-policy" in rejoiner_text,
        "no_rejoin_failure": "rejoin failed" not in rejoiner_text,
        "no_crash_markers": not any(
            marker in host_text + rejoiner_text + client_text
            for marker in ("Unhandled exception", "OutOfMemoryException", "Fatal error. System.", "CLR: Assert failure")),
    }
    ok = (not timed_out and all(conditions.values()) and
          all(exit_codes.get(role) == 0 for role in ("host", "client2", "rejoiner")) and
          installed_after == installed_before)
    summary = {
        "started_at": started_at,
        "finished_at": datetime.now().astimezone().isoformat(timespec="seconds"),
        "name": args.name,
        "game_version": release.get("version"),
        "candidate_dll_sha256": sha256(candidate),
        "probe_dll_sha256": sha256(probe),
        "timed_out": timed_out,
        "exit_codes": exit_codes,
        "events": events,
        "conditions": conditions,
        "installed_0_5_3_unchanged": installed_before == installed_after,
        "host_cmi_lines": [line for _, line in collectors["host"].snapshot()
                           if "[CharacterModIsolation]" in line or "[MPStateProbe]" in line],
        "rejoiner_cmi_lines": [line for _, line in collectors["rejoiner"].snapshot()
                               if "[CharacterModIsolation]" in line or "[MPStateProbe]" in line],
        "result": "PASS" if ok else "FAIL",
    }
    summary_path = HERE / f"rejoin-{args.name}.summary.json"
    summary_path.write_text(json.dumps(summary, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps({key: summary[key] for key in
                      ["name", "game_version", "timed_out", "exit_codes", "events", "conditions",
                       "installed_0_5_3_unchanged", "result"]}, ensure_ascii=False, indent=2))
    return 0 if ok else 1


if __name__ == "__main__":
    raise SystemExit(main())
