"""Read the existing local official-game bridge. No mutation is performed on import."""

import argparse
import json
import socket
import struct
from pathlib import Path


class GameBridgeError(RuntimeError):
    pass


class GameBridge:
    def __init__(self, host="127.0.0.1", port=17777, timeout=30):
        self.host, self.port, self.timeout = host, port, timeout

    def request(self, command, **arguments):
        payload = {"cmd": command, **arguments}
        with socket.create_connection((self.host, self.port), timeout=self.timeout) as connection:
            connection.settimeout(self.timeout)
            connection.sendall(json.dumps(payload).encode("utf-8") + b"\n")
            response = bytearray()
            while b"\n" not in response:
                chunk = connection.recv(65536)
                if not chunk:
                    break
                response.extend(chunk)
                if len(response) > 16 * 1024 * 1024:
                    raise GameBridgeError("Oversized response; narrow the query")
        result = json.loads(response.decode("utf-8"))
        if not result.get("ok", False) or result.get("error"):
            raise GameBridgeError(json.dumps(result, ensure_ascii=False))
        return result

    def screenshot(self, path):
        raw_path = Path(path).with_suffix(".raw")
        png_path = raw_path.with_suffix(".png")
        if raw_path.exists() or png_path.exists():
            raise FileExistsError("Capture requires new output paths")
        if not raw_path.parent.is_dir():
            raise FileNotFoundError("Create the output directory first")
        response = self.request("screenshot", path=raw_path.as_posix())
        raw = raw_path.read_bytes()
        if len(raw) < 8:
            raise GameBridgeError("Incomplete raw capture header")
        width, height = struct.unpack("<ii", raw[:8])
        if width <= 0 or height <= 0 or len(raw) != 8 + width * height * 4:
            raise GameBridgeError("Incomplete or invalid raw capture")
        from PIL import Image
        Image.frombytes("RGBA", (width, height), raw[8:], "raw", "BGRA").convert("RGB").save(png_path)
        return {"image": str(png_path), "width": width, "height": height,
                "pairing": "unverified: bridge screenshot has no atomic Director timestamp", "bridge": response}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("command")
    parser.add_argument("--arguments", default="{}")
    args = parser.parse_args()
    bridge = GameBridge()
    values = json.loads(args.arguments)
    result = bridge.screenshot(**values) if args.command == "screenshot" else bridge.request(args.command, **values)
    print(json.dumps(result, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
