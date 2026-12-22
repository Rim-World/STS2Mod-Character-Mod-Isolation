import argparse
import ctypes
import hashlib
import os
import sys
from pathlib import Path

STEAM_APP_ID = "2868840"


def sha256(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()


class SteamRemoteStorage:
    def __init__(self, steam_api_dll: Path):
        os.environ["SteamAppId"] = STEAM_APP_ID
        os.environ["SteamGameId"] = STEAM_APP_ID
        self.dll = ctypes.WinDLL(str(steam_api_dll))
        self.dll.SteamAPI_InitFlat.argtypes = [ctypes.c_void_p]
        self.dll.SteamAPI_InitFlat.restype = ctypes.c_int
        result = self.dll.SteamAPI_InitFlat(None)
        if result != 0:
            raise RuntimeError(f"SteamAPI_InitFlat failed: {result}")
        self.dll.SteamAPI_SteamRemoteStorage_v016.argtypes = []
        self.dll.SteamAPI_SteamRemoteStorage_v016.restype = ctypes.c_void_p
        self.remote = self.dll.SteamAPI_SteamRemoteStorage_v016()
        if not self.remote:
            self.close()
            raise RuntimeError("SteamRemoteStorage interface is null")
        self._bind("SteamAPI_ISteamRemoteStorage_GetFileCount", [ctypes.c_void_p], ctypes.c_int)
        self._bind("SteamAPI_ISteamRemoteStorage_GetFileNameAndSize",
                   [ctypes.c_void_p, ctypes.c_int, ctypes.POINTER(ctypes.c_int)], ctypes.c_char_p)
        self._bind("SteamAPI_ISteamRemoteStorage_FileRead",
                   [ctypes.c_void_p, ctypes.c_char_p, ctypes.c_void_p, ctypes.c_int], ctypes.c_int)
        self._bind("SteamAPI_ISteamRemoteStorage_FileWrite",
                   [ctypes.c_void_p, ctypes.c_char_p, ctypes.c_void_p, ctypes.c_int], ctypes.c_int)
        self._bind("SteamAPI_ISteamRemoteStorage_FileDelete",
                   [ctypes.c_void_p, ctypes.c_char_p], ctypes.c_int)
        self._bind("SteamAPI_ISteamRemoteStorage_FileExists",
                   [ctypes.c_void_p, ctypes.c_char_p], ctypes.c_int)

    def _bind(self, name, argtypes, restype):
        fn = getattr(self.dll, name)
        fn.argtypes = argtypes
        fn.restype = restype
        setattr(self, name.removeprefix("SteamAPI_ISteamRemoteStorage_"), fn)

    def list_files(self):
        count = self.GetFileCount(self.remote)
        files = {}
        for index in range(count):
            size = ctypes.c_int()
            name = self.GetFileNameAndSize(self.remote, index, ctypes.byref(size))
            if not name:
                raise RuntimeError(f"GetFileNameAndSize returned null at {index}")
            files[name.decode("utf-8")] = size.value
        return files

    def read_file(self, name: str) -> bytes:
        size = self.list_files().get(name)
        if size is None:
            raise FileNotFoundError(name)
        buffer = ctypes.create_string_buffer(size)
        read = self.FileRead(self.remote, name.encode("utf-8"), buffer, size)
        if read != size:
            raise RuntimeError(f"FileRead {name}: expected {size}, got {read}")
        return buffer.raw

    def write_file(self, name: str, data: bytes) -> None:
        buffer = ctypes.create_string_buffer(data, len(data))
        if not self.FileWrite(self.remote, name.encode("utf-8"), buffer, len(data)):
            raise RuntimeError(f"FileWrite failed: {name}")

    def delete_file(self, name: str) -> None:
        if not self.FileDelete(self.remote, name.encode("utf-8")):
            raise RuntimeError(f"FileDelete failed: {name}")

    def close(self):
        try:
            self.dll.SteamAPI_Shutdown()
        except Exception:
            pass


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--steam-api-dll", required=True, type=Path)
    parser.add_argument("--backup-remote", required=True, type=Path)
    parser.add_argument("--delete-extra", action="store_true")
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()

    backup = {p.relative_to(args.backup_remote).as_posix(): p
              for p in args.backup_remote.rglob("*") if p.is_file()}
    api = SteamRemoteStorage(args.steam_api_dll)
    try:
        remote = api.list_files()
        extra = sorted(set(remote) - set(backup))
        missing = sorted(set(backup) - set(remote))
        changed = []
        for name, path in sorted(backup.items()):
            if name not in remote:
                changed.append(name)
                continue
            if sha256(api.read_file(name)) != sha256(path.read_bytes()):
                changed.append(name)
        print(f"remote_files={len(remote)} backup_files={len(backup)} "
              f"missing={len(missing)} changed={len(changed)} extra={len(extra)}")
        for name in missing:
            print(f"MISSING\t{name}")
        for name in changed:
            print(f"CHANGED\t{name}")
        for name in extra:
            print(f"EXTRA\t{name}")
        if args.check:
            return 1 if missing or changed or extra else 0
        for name in missing + changed:
            api.write_file(name, backup[name].read_bytes())
            print(f"RESTORED\t{name}")
        if args.delete_extra:
            for name in extra:
                api.delete_file(name)
                print(f"DELETED\t{name}")
        elif extra:
            print("EXTRA_FILES_NOT_DELETED")
        final = api.list_files()
        remaining = []
        for name, path in backup.items():
            if name not in final or sha256(api.read_file(name)) != sha256(path.read_bytes()):
                remaining.append(name)
        print(f"remaining_mismatch={len(remaining)} final_remote_files={len(final)}")
        return 1 if remaining else 0
    finally:
        api.close()


if __name__ == "__main__":
    sys.exit(main())
