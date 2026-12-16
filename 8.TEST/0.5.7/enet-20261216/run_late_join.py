import hashlib
import json
import os
import re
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
BUILD = ROOT / "TMP" / "0.5.7" / "build"
CANDIDATE = BUILD / "candidate-115" / "CharacterModIsolation.dll"
PROBE = BUILD / "state-probe" / "MultiplayerStateProbe.dll"
SRC = ROOT / "9.SRC"
PROBE_SOURCE = ROOT / "8.TEST" / "0.5.7" / "MultiplayerStateProbe"
CANDIDATE_ALIAS = "CharacterModIsolationStateTest"
PROBE_ID = "MultiplayerStateProbe"
EXPECTED_INSTALLED_0_5_3 = "82E3DFD0658567E385BF37C72036653973C9670CA01488BA5D7FF0F89D68D94F"
ROLES = ("host", "client2", "late")


def ignored_old_ack(lines: list[str]) -> bool:
    return any(
        "ignored stale ack peer=1001" in line or
        "ignored ack with wrong schema, session or sequence peer=1001" in line
        for line in lines
    )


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
    keep_enabled = {"STS2-RitsuLib"}
    for mod in mods:
        mod["is_enabled"] = mod.get("id") in keep_enabled
    mods.append({"id": CANDIDATE_ALIAS, "is_enabled": True, "source": "mods_directory"})
    mods.append({"id": PROBE_ID, "is_enabled": True, "source": "mods_directory"})
    settings["mod_settings"]["mod_list"] = mods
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
    manifest["name"] = "Character Mod Isolation State Test Candidate"
    (candidate_dir / "mod_manifest.json").write_text(
        json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8")
    # ModManager loads "<manifest id>.dll" and "<manifest id>.pck" by filename.
    shutil.copyfile(CANDIDATE, candidate_dir / f"{CANDIDATE_ALIAS}.dll")
    shutil.copyfile(SRC / "CharacterModIsolation.pck", candidate_dir / f"{CANDIDATE_ALIAS}.pck")
    shutil.copyfile(SRC / "mod_image.png", candidate_dir / "mod_image.png")
    probe_dir.mkdir()
    shutil.copyfile(PROBE, probe_dir / "MultiplayerStateProbe.dll")
    shutil.copyfile(PROBE_SOURCE / "mod_manifest.json", probe_dir / "mod_manifest.json")
    return candidate_dir, probe_dir


def reader(role: str, pipe, path: Path, lines: dict[str, list[str]], lock: threading.Lock) -> None:
    with path.open("w", encoding="utf-8", newline="\n") as out:
        for line in pipe:
            out.write(line)
            out.flush()
            with lock:
                lines[role].append(line.rstrip())
    pipe.close()


def main() -> int:
    import argparse
    global CANDIDATE, PROBE

    parser = argparse.ArgumentParser()
    parser.add_argument("--name", required=True)
    parser.add_argument("--timeout", type=int, default=300)
    parser.add_argument("--hold-ms", type=int, default=9000)
    parser.add_argument("--variant", choices=("115", "111"), default="115")
    parser.add_argument("--candidate-variant", choices=("115", "111"))
    parser.add_argument("--probe-variant", choices=("115", "111"))
    args = parser.parse_args()
    candidate_variant = args.candidate_variant or args.variant
    probe_variant = args.probe_variant or args.variant
    release = json.loads((GAME / "release_info.json").read_text(encoding="utf-8-sig"))
    game_version = release.get("version")
    expected_game_version = {"115": "v0.115.0", "111": "v0.111.1"}[args.variant]
    if game_version != expected_game_version:
        raise SystemExit(f"requested variant {args.variant}, but game reports {game_version}")
    PROBE = BUILD / f"state-probe-{probe_variant}" / "MultiplayerStateProbe.dll"
    if candidate_variant == "111":
        CANDIDATE = BUILD / "candidate-111" / "CharacterModIsolation.dll"
    started_at = datetime.now().astimezone().isoformat(timespec="seconds")
    summary_path = HERE / f"late-join-{args.name}.summary.json"
    if summary_path.exists():
        raise SystemExit(f"output already exists: {summary_path}")
    for path in (CANDIDATE, PROBE, SOURCE_APPDATA, SRC / "CharacterModIsolation.pck"):
        if not path.exists():
            raise SystemExit(f"required input missing: {path}")
    installed = GAME / "mods" / "CharacterModIsolation" / "CharacterModIsolation.dll"
    installed_before = sha256(installed)
    if installed_before != EXPECTED_INSTALLED_0_5_3:
        raise SystemExit("installed 0.5.3 hash is not the expected baseline; stop before deploying")
    temp_root = ROOT / "TMP" / "0.5.7" / "enet-runs" / args.name
    if temp_root.exists():
        raise SystemExit(f"temporary run directory already exists: {temp_root}")
    temp_root.mkdir(parents=True)
    appdata = temp_root / "appdata"
    shutil.copytree(SOURCE_APPDATA, appdata, dirs_exist_ok=True)
    prepare_settings(profile_path(appdata))
    gate_path = temp_root / "join-gate.flag"
    quit_path = temp_root / "quit.flag"
    candidate_dir = probe_dir = None
    processes: dict[str, subprocess.Popen] = {}
    threads: list[threading.Thread] = []
    out_files = {}
    lines: dict[str, list[str]] = {role: [] for role in ROLES}
    lock = threading.Lock()
    events: dict[str, str] = {}
    timed_out = False
    exit_codes: dict[str, int | None] = {}
    try:
        candidate_dir, probe_dir = stage_mods()

        def start(role: str, peer_id: int, extra: dict[str, str]) -> None:
            env = os.environ.copy()
            env["APPDATA"] = str(appdata)
            env["SteamAppId"] = "2868840"
            env["CMI_MP_ROLE"] = role
            env["CMI_MP_ID"] = str(peer_id)
            env["CMI_MP_QUIT_FILE"] = str(quit_path)
            env.update(extra)
            out_path = HERE / f"late-join-{args.name}.{role}.stdout"
            err_path = HERE / f"late-join-{args.name}.{role}.stderr"
            if out_path.exists() or err_path.exists():
                raise RuntimeError(f"output already exists for {role}")
            out_file = out_path.open("wb")
            err_file = err_path.open("wb")
            out_files[role] = (out_file, err_file)
            cmd = [str(GAME / "SlayTheSpire2.exe"), "--headless"]
            proc = subprocess.Popen(cmd, cwd=str(GAME), env=env, stdout=subprocess.PIPE,
                                    stderr=err_file, text=True, encoding="utf-8",
                                    errors="replace", bufsize=1)
            processes[role] = proc
            assert proc.stdout is not None
            thread = threading.Thread(target=reader, args=(role, proc.stdout, out_path, lines, lock),
                                      daemon=True)
            thread.start()
            threads.append(thread)
            events[f"{role}_started"] = datetime.now().astimezone().isoformat(timespec="seconds")
            print(f"started {role} pid={proc.pid}", flush=True)

        # The late process is fully loaded and parked at the join-gate before host/client2 start.
        start("late", 1002, {"CMI_MP_JOIN_GATE_FILE": str(gate_path), "CMI_MP_OPEN_DELAY_SECONDS": "80"})
        deadline = time.monotonic() + args.timeout
        while time.monotonic() < deadline:
            with lock:
                late_lines_now = list(lines["late"])
            if any("waiting for join gate role=late" in line for line in late_lines_now):
                break
            if processes["late"].poll() is not None:
                break
            time.sleep(0.2)
        else:
            timed_out = True
        if timed_out or not any("waiting for join gate role=late" in line for line in lines["late"]):
            print("late process did not reach the join gate", flush=True)
            return_code = 1
        else:
            events["late_ready_at_gate"] = datetime.now().astimezone().isoformat(timespec="seconds")
            start("host", 1, {"CMI_MP_EXPECTED": "2", "CMI_MP_OPEN_DELAY_SECONDS": "80"})
            start("client2", 1001, {"CMI_MP_HOLD_ACK_MS": str(args.hold_ms),
                                    "CMI_MP_OPEN_DELAY_SECONDS": "80"})
            gate_written = False
            quit_written = False
            success_observed = False
            failure_reason = ""
            deadline = time.monotonic() + args.timeout
            while time.monotonic() < deadline:
                with lock:
                    snapshot = {role: list(lines[role]) for role in ROLES}
                host_lines = snapshot["host"]
                if not gate_written and any("waiting kind=start" in line for line in host_lines):
                    gate_path.write_text("go\n", encoding="utf-8")
                    gate_written = True
                    events["join_gate_written"] = datetime.now().astimezone().isoformat(timespec="seconds")
                    print("join gate written after host entered start wait", flush=True)

                invalidation_index = next((i for i, line in enumerate(host_lines)
                                           if "pending policy invalidated reason=lobby-player-joined" in line),
                                         -1)
                waiting_indexes = [i for i, line in enumerate(host_lines) if "waiting kind=start" in line]
                final_wait = None
                if invalidation_index >= 0:
                    final_index = next((i for i in waiting_indexes if i > invalidation_index), -1)
                    if final_index >= 0:
                        final_wait = host_lines[final_index]
                final_hash = None
                final_peers = set()
                if final_wait:
                    match_hash = re.search(r"hash=([0-9a-f]{64})", final_wait)
                    final_hash = match_hash.group(1) if match_hash else None
                    match_peers = re.search(r"peers=\[([^\]]*)\]", final_wait)
                    final_peers = {int(item) for item in match_peers.group(1).split(",") if item} if match_peers else set()
                client_hashes = []
                for role in ("client2", "late"):
                    hashes = [re.search(r"hash=([0-9a-f]{64})", line).group(1)
                              for line in snapshot[role]
                              if "policy applied origin=client" in line and re.search(r"hash=([0-9a-f]{64})", line)]
                    client_hashes.append(hashes[-1] if hashes else None)
                conditions = {
                    "old_wait_was_running": any("waiting kind=start" in line for line in host_lines[:invalidation_index]
                                                if invalidation_index >= 0),
                    "join_invalidated_start": invalidation_index >= 0,
                    "replacement_wait_has_both_peers": final_wait is not None and final_peers == {1001, 1002},
                    "old_ack_delayed_then_ignored": ignored_old_ack(host_lines),
                    "current_ack_1001": any("ack peer=1001" in line for line in host_lines),
                    "current_ack_1002": any("ack peer=1002" in line for line in host_lines),
                    "handshake_complete": any("handshake complete kind=start" in line for line in host_lines),
                    "both_clients_applied_final_hash": final_hash is not None and all(
                        hash_value == final_hash for hash_value in client_hashes),
                    "ack_delay_observed": any("ack-delay begin role=client2" in line for line in snapshot["client2"]) and
                                          any("ack-delay end role=client2" in line for line in snapshot["client2"]),
                    "clients_confirmed_current_host_session": all(
                        any("host session confirmed host-session=" in line for line in snapshot[role])
                        for role in ("client2", "late")),
                    "old_attempt_abort_acknowledged": any(
                        "abort acknowledged peer=1001" in line for line in host_lines),
                }
                if all(conditions.values()):
                    success_observed = True
                    with lock:
                        events["success_observed"] = datetime.now().astimezone().isoformat(timespec="seconds")
                    time.sleep(3)
                    quit_path.write_text("quit\n", encoding="utf-8")
                    quit_written = True
                    events["quit_file_written"] = datetime.now().astimezone().isoformat(timespec="seconds")
                    print(f"late-join success observed final hash={final_hash}; quit requested", flush=True)
                    break
                for role, proc in processes.items():
                    code = proc.poll()
                    if code is not None and not success_observed and quit_written is False:
                        failure_reason = f"{role} exited early code={code}"
                        break
                if failure_reason:
                    break
                if any("handshake failed code=" in line for line in host_lines) or \
                        any("scene failed:" in line for role in ROLES for line in snapshot[role]):
                    failure_reason = "probe or handshake reported failure"
                    break
                time.sleep(0.2)
            else:
                timed_out = True
                failure_reason = failure_reason or "timeout before success conditions"

            if not success_observed and not timed_out:
                timed_out = True

            if success_observed:
                quit_deadline = time.monotonic() + 45
                while time.monotonic() < quit_deadline and any(proc.poll() is None for proc in processes.values()):
                    time.sleep(0.25)
            for proc in processes.values():
                if proc.poll() is None:
                    proc.kill()
            for proc in processes.values():
                try:
                    proc.wait(timeout=20)
                except subprocess.TimeoutExpired:
                    pass
            exit_codes = {role: proc.returncode for role, proc in processes.items()}
            with lock:
                final_snapshot = {role: list(lines[role]) for role in ROLES}
            # Recalculate the success evidence from the completed logs, independent of loop timing.
            host_lines = final_snapshot["host"]
            invalidation_index = next((i for i, line in enumerate(host_lines)
                                       if "pending policy invalidated reason=lobby-player-joined" in line), -1)
            final_wait = None
            if invalidation_index >= 0:
                final_wait = next((line for line in host_lines[invalidation_index + 1:]
                                   if "waiting kind=start" in line), None)
            final_hash = None
            final_peers = set()
            if final_wait:
                match_hash = re.search(r"hash=([0-9a-f]{64})", final_wait)
                final_hash = match_hash.group(1) if match_hash else None
                match_peers = re.search(r"peers=\[([^\]]*)\]", final_wait)
                final_peers = {int(item) for item in match_peers.group(1).split(",") if item} if match_peers else set()
            client_hashes = {}
            for role in ("client2", "late"):
                hashes = [re.search(r"hash=([0-9a-f]{64})", line).group(1)
                          for line in final_snapshot[role]
                          if "policy applied origin=client" in line and re.search(r"hash=([0-9a-f]{64})", line)]
                client_hashes[role] = hashes[-1] if hashes else None
            conditions = {
                "old_wait_was_running": invalidation_index >= 0 and
                                        any("waiting kind=start" in line for line in host_lines[:invalidation_index]),
                "join_invalidated_start": invalidation_index >= 0,
                "replacement_wait_has_both_peers": final_wait is not None and final_peers == {1001, 1002},
                "old_ack_delayed_then_ignored": ignored_old_ack(host_lines),
                "current_ack_1001": any("ack peer=1001" in line for line in host_lines),
                "current_ack_1002": any("ack peer=1002" in line for line in host_lines),
                "handshake_complete": any("handshake complete kind=start" in line for line in host_lines),
                "both_clients_applied_final_hash": final_hash is not None and
                                                   all(value == final_hash for value in client_hashes.values()),
                "ack_delay_observed": any("ack-delay begin role=client2" in line for line in final_snapshot["client2"]) and
                                      any("ack-delay end role=client2" in line for line in final_snapshot["client2"]),
                "clients_confirmed_current_host_session": all(
                    any("host session confirmed host-session=" in line for line in final_snapshot[role])
                    for role in ("client2", "late")),
                "old_attempt_abort_acknowledged": any(
                    "abort acknowledged peer=1001" in line for line in host_lines),
            }
            ok = (not timed_out and success_observed and all(conditions.values()) and
                  all(code == 0 for code in exit_codes.values()))
            installed_after = sha256(installed)
            summary = {
                "started_at": started_at,
                "finished_at": datetime.now().astimezone().isoformat(timespec="seconds"),
                "name": args.name,
                "game_version": game_version,
                "candidate_variant": candidate_variant,
                "timed_out": timed_out,
                "exit_codes": exit_codes,
                "events": events,
                "final_wait_hash": final_hash,
                "final_wait_peers": sorted(final_peers),
                "last_applied_hash": client_hashes,
                "conditions": conditions,
                "failure_reason": failure_reason,
                "probe_dll_sha256": sha256(PROBE),
                "candidate_dll_sha256": sha256(CANDIDATE),
                "installed_0_5_3_before": installed_before,
                "installed_0_5_3_after": installed_after,
                "installed_0_5_3_unchanged": installed_before == installed_after,
                "result": "PASS" if ok else "FAIL",
            }
            summary_path.write_text(json.dumps(summary, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            print(json.dumps(summary, ensure_ascii=False, indent=2))
            return_code = 0 if ok else 1
    finally:
        for proc in processes.values():
            if proc.poll() is None:
                proc.kill()
        for role, proc in processes.items():
            try:
                proc.wait(timeout=10)
            except Exception:
                pass
        for files in out_files.values():
            for file in files:
                try:
                    file.close()
                except Exception:
                    pass
        for thread in threads:
            thread.join(timeout=5)
        backup = temp_root / "backups"
        for source, category in ((probe_dir, "probe"), (candidate_dir, "candidate")):
            if source is not None and source.exists():
                backup.mkdir(parents=True, exist_ok=True)
                destination = backup / f"{category}-{source.name}"
                if destination.exists():
                    raise RuntimeError(f"backup destination exists: {destination}")
                shutil.move(str(source), str(destination))
    return return_code


if __name__ == "__main__":
    raise SystemExit(main())
