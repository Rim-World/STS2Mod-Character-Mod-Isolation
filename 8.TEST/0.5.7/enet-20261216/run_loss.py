import hashlib
import json
import os
import select
import shutil
import socket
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
ROLES = ("host", "client1")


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
    manifest["name"] = "Character Mod Isolation Loss Test Candidate"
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
    def __init__(self, pipe, path: Path, label: str):
        self.pipe = pipe
        self.path = path
        self.label = label
        self.lines: list[tuple[float, str]] = []
        self.lock = threading.Lock()
        self.thread = threading.Thread(target=self.run, daemon=True)
        self.thread.start()

    def run(self) -> None:
        with self.path.open("w", encoding="utf-8", newline="\n") as out:
            for line in self.pipe:
                now = time.monotonic()
                out.write(line)
                out.flush()
                with self.lock:
                    self.lines.append((now, line.rstrip()))

    def snapshot(self) -> list[tuple[float, str]]:
        with self.lock:
            return list(self.lines)

    def wait_for(self, marker: str, timeout: float) -> float | None:
        deadline = time.monotonic() + timeout
        while time.monotonic() < deadline:
            for stamp, line in self.snapshot():
                if marker in line:
                    return stamp
            time.sleep(0.05)
        return None


class UdpLossProxy:
    def __init__(self, listen_port: int, target_port: int):
        self.client_sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
        self.client_sock.bind(("127.0.0.1", listen_port))
        self.client_sock.setblocking(False)
        self.host_sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
        self.host_sock.bind(("127.0.0.1", 0))
        self.host_sock.setblocking(False)
        self.target = ("127.0.0.1", target_port)
        self.dropping = False
        self.client_addr = None
        self.stop = False
        self.lock = threading.Lock()
        self.counts = {"c2h_passed": 0, "h2c_passed": 0, "c2h_dropped": 0, "h2c_dropped": 0}
        self.thread = threading.Thread(target=self.loop, daemon=True)

    def start(self) -> None:
        self.thread.start()

    def arm_drop(self) -> None:
        with self.lock:
            self.dropping = True

    def lift_drop(self) -> None:
        with self.lock:
            self.dropping = False

    def close(self) -> None:
        self.stop = True
        self.thread.join(timeout=5)
        for sock in (self.client_sock, self.host_sock):
            try:
                sock.close()
            except Exception:
                pass

    def loop(self) -> None:
        while not self.stop:
            try:
                readable, _, _ = select.select([self.client_sock, self.host_sock], [], [], 0.1)
            except Exception:
                break
            for sock in readable:
                try:
                    data, addr = sock.recvfrom(65535)
                except BlockingIOError:
                    continue
                with self.lock:
                    dropping = self.dropping
                if sock is self.client_sock:
                    self.client_addr = addr
                    with self.lock:
                        # Client-to-host ready traffic must pass so the host actually
                        # enters its policy wait. Only host-to-client packets are lost.
                        self.counts["c2h_passed"] += 1
                    self.host_sock.sendto(data, self.target)
                else:
                    with self.lock:
                        self.counts["h2c_dropped" if dropping else "h2c_passed"] += 1
                    if not dropping and self.client_addr is not None:
                        self.client_sock.sendto(data, self.client_addr)


def main() -> int:
    import argparse

    parser = argparse.ArgumentParser()
    parser.add_argument("--name", required=True)
    parser.add_argument("--candidate-path", required=True)
    parser.add_argument("--probe-path", required=True)
    parser.add_argument("--listen-port", type=int, default=33991)
    parser.add_argument("--drop-seconds", type=float, default=24.0)
    parser.add_argument("--timeout", type=int, default=120)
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
    temp_root = ROOT / "TMP" / "0.5.7" / "loss-runs" / args.name
    if temp_root.exists():
        raise SystemExit(f"temporary run directory already exists: {temp_root}")
    temp_root.mkdir(parents=True)
    logs_dir = HERE / "loss-logs"
    logs_dir.mkdir(exist_ok=True)
    appdata = temp_root / "appdata"
    shutil.copytree(SOURCE_APPDATA, appdata, dirs_exist_ok=True)
    prepare_settings(profile_path(appdata))
    gate = temp_root / "ready.flag"
    quit_file = temp_root / "quit.flag"
    proxy = UdpLossProxy(args.listen_port, 33771)
    collectors: dict[str, Collector] = {}
    processes: dict[str, subprocess.Popen] = {}
    error_handles = []
    candidate_dir = probe_dir = None
    events: dict[str, float | str | bool] = {}
    timed_out = False
    exit_codes: dict[str, int | None] = {}
    try:
        candidate_dir, probe_dir = stage_mods(candidate, probe)
        proxy.start()

        def start(role: str, env_extra: dict[str, str]) -> None:
            env = os.environ.copy()
            env["APPDATA"] = str(appdata)
            env["SteamAppId"] = "2868840"
            env["CMI_MP_ROLE"] = role
            env["CMI_MP_ID"] = "1" if role == "host" else "1001"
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
            collectors[role] = Collector(proc.stdout, out_path, role)
            print(f"started {role} pid={proc.pid}", flush=True)

        start("host", {"CMI_MP_EXPECTED": "2"})
        if collectors["host"].wait_for("host started steam=False ok=True", 140) is None:
            raise RuntimeError("host did not start NMultiplayerTest over ENet")
        start("client1", {"CMI_MP_CONNECT_PORT": str(args.listen_port), "CMI_MP_READY_GATE_FILE": str(gate)})
        if collectors["client1"].wait_for("waiting for ready gate role=client1", 140) is None:
            raise RuntimeError("client did not reach the ready gate")
        # Host may already be waiting for the client in IsAboutToBeginGame. Drop all UDP
        # before releasing the last ready. The policy created by that ready never arrives.
        proxy.arm_drop()
        released = time.monotonic()
        events["drop_armed_at"] = datetime.now().astimezone().isoformat(timespec="seconds")
        gate.write_text("go\n", encoding="utf-8")
        timeout_seen = collectors["host"].wait_for("policy handshake failed code=timeout", 40)
        if timeout_seen is not None:
            events["seconds_to_policy_timeout"] = round(timeout_seen - released, 3)
        disconnect_seen = collectors["host"].wait_for("host observed client-disconnected peer=1001", 20)
        if disconnect_seen is not None:
            events["seconds_to_host_disconnect"] = round(disconnect_seen - released, 3)
            if timeout_seen is not None:
                events["seconds_timeout_to_disconnect"] = round(disconnect_seen - timeout_seen, 3)

        remaining = args.drop_seconds - (time.monotonic() - released)
        if remaining > 0:
            time.sleep(remaining)
        proxy.lift_drop()
        events["drop_lifted_at"] = datetime.now().astimezone().isoformat(timespec="seconds")
        client_disconnect_seen = collectors["client1"].wait_for("client observed disconnected", 20)
        events["client_observed_disconnect"] = client_disconnect_seen is not None
        time.sleep(1)
        quit_file.write_text("quit\n", encoding="utf-8")
        deadline = time.monotonic() + 30
        while time.monotonic() < deadline and any(proc.poll() is None for proc in processes.values()):
            time.sleep(0.2)
        timed_out = any(proc.poll() is None for proc in processes.values())
        if timed_out:
            for proc in processes.values():
                if proc.poll() is None:
                    proc.kill()
        for proc in processes.values():
            try:
                proc.wait(timeout=10)
            except subprocess.TimeoutExpired:
                pass
        exit_codes = {role: proc.returncode for role, proc in processes.items()}
    finally:
        proxy.close()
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
    host_lines = collectors["host"].snapshot() if "host" in collectors else []
    client_lines = collectors["client1"].snapshot() if "client1" in collectors else []
    host_text = "\n".join(line for _, line in host_lines)
    client_text = "\n".join(line for _, line in client_lines)
    conditions = {
        "host_policy_timeout": "policy handshake failed code=timeout" in host_text,
        "host_disconnected_peer": "host observed client-disconnected peer=1001" in host_text,
        "client_observed_disconnect": "client observed disconnected" in client_text,
        "no_handshake_complete": "handshake complete kind=start" not in host_text,
        "no_client_policy_applied": "policy applied origin=client" not in client_text,
        "no_crash_markers": not any(
            marker in host_text + client_text
            for marker in ("Unhandled exception", "OutOfMemoryException", "Fatal error. System.", "CLR: Assert failure")),
    }
    ok = (not timed_out and all(conditions.values()) and all(value == 0 for value in exit_codes.values()) and
          installed_after == installed_before and proxy.counts["h2c_dropped"] > 0)
    summary = {
        "started_at": started_at,
        "finished_at": datetime.now().astimezone().isoformat(timespec="seconds"),
        "name": args.name,
        "game_version": release.get("version"),
        "candidate_dll_sha256": sha256(candidate),
        "probe_dll_sha256": sha256(probe),
        "push_loss_seconds": args.drop_seconds,
        "udp_counts": dict(proxy.counts),
        "events": events,
        "timed_out": timed_out,
        "exit_codes": exit_codes,
        "conditions": conditions,
        "installed_0_5_3_before": installed_before,
        "installed_0_5_3_after": installed_after,
        "installed_0_5_3_unchanged": installed_before == installed_after,
        "host_cmi_lines": [line for _, line in host_lines if "CharacterModIsolation" in line or "[MPStateProbe]" in line],
        "client_cmi_lines": [line for _, line in client_lines if "CharacterModIsolation" in line or "[MPStateProbe]" in line],
        "result": "PASS" if ok else "FAIL",
    }
    summary_path = HERE / f"loss-{args.name}.summary.json"
    summary_path.write_text(json.dumps(summary, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(requested_fields(summary), ensure_ascii=False, indent=2))
    return 0 if ok else 1


def requested_fields(summary: dict) -> dict:
    keys = ["name", "game_version", "timed_out", "exit_codes", "udp_counts", "events", "conditions",
            "installed_0_5_3_unchanged", "result"]
    return {key: summary[key] for key in keys}


if __name__ == "__main__":
    raise SystemExit(main())
