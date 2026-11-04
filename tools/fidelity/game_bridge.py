"""Read the existing local official-game bridge. No mutation is performed on import."""

import argparse
import json
import socket
import struct
from pathlib import Path


class GameBridgeError(RuntimeError):
    pass


CHANNEL_ORDERS = ("RGBA", "BGRA")
MAX_CAPTURE_PIXELS = 64 * 1024 * 1024


def validate_channel_order(channel_order):
    if channel_order not in CHANNEL_ORDERS:
        raise ValueError("Explicit channel_order must be RGBA or BGRA; the legacy raw header has no pixel format")
    return channel_order


def read_raw_capture(path, channel_order):
    """Decode explicit byte order, never infer it from scene colors or the file suffix."""
    validate_channel_order(channel_order)
    path = Path(path)
    with path.open("rb") as source:
        header = source.read(8)
        if len(header) != 8:
            raise GameBridgeError("Incomplete raw capture header")
        width, height = struct.unpack("<ii", header)
        if width <= 0 or height <= 0 or width * height > MAX_CAPTURE_PIXELS:
            raise GameBridgeError("Invalid/oversized raw capture dimensions")
        expected_size = 8 + width * height * 4
        if path.stat().st_size != expected_size:
            raise GameBridgeError("Incomplete or invalid raw capture payload")
        pixels = source.read(expected_size - 8)
    from PIL import Image
    return Image.frombytes("RGBA", (width, height), pixels, "raw", channel_order)


def capture_format_metadata(channel_order):
    validate_channel_order(channel_order)
    return {"channelOrder": channel_order,
            "channelOrderSource": "explicit caller; legacy raw header contains no format",
            "formatReportedByBridge": False}


def convert_raw_capture(path, output, channel_order):
    """Convert an existing raw capture without overwriting it or an earlier PNG."""
    validate_channel_order(channel_order)
    output = Path(output)
    if output.suffix.lower() != ".png":
        raise ValueError("Capture output must end in .png")
    if output.exists() or output.is_symlink():
        raise FileExistsError("Capture requires a new PNG output path")
    image = read_raw_capture(path, channel_order)
    with output.open("xb") as stream:
        try:
            image.convert("RGB").save(stream, format="PNG")
        except BaseException:
            stream.close()
            output.unlink()  # Only this invocation's newly created output.
            raise
    return {"image": str(output), "width": image.width, "height": image.height,
            **capture_format_metadata(channel_order)}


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

    def screenshot(self, path, channel_order=None):
        validate_channel_order(channel_order)
        raw_path = Path(path).with_suffix(".raw")
        png_path = raw_path.with_suffix(".png")
        if raw_path.exists() or png_path.exists() or raw_path.is_symlink() or png_path.is_symlink():
            raise FileExistsError("Capture requires new output paths")
        if not raw_path.parent.is_dir():
            raise FileNotFoundError("Create the output directory first")
        response = self.request("screenshot", path=raw_path.as_posix())
        converted = convert_raw_capture(raw_path, png_path, channel_order)
        return {**converted,
                "pairing": "unverified: bridge screenshot has no atomic Director timestamp", "bridge": response}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("command")
    parser.add_argument("--arguments", default="{}")
    parser.add_argument("--channel-order", choices=CHANNEL_ORDERS,
                        help="Required for screenshot/convert-raw; RGBA verified for the current game via known overlay colors")
    args = parser.parse_args()
    values = json.loads(args.arguments)
    if args.command in ("screenshot", "convert-raw"):
        supplied = values.pop("channel_order", args.channel_order)
        if args.channel_order is not None and supplied != args.channel_order:
            parser.error("Conflicting channel orders")
        if supplied not in CHANNEL_ORDERS:
            parser.error("screenshot/convert-raw requires explicit --channel-order RGBA or BGRA")
        result = (GameBridge().screenshot(channel_order=supplied, **values) if args.command == "screenshot"
                  else convert_raw_capture(channel_order=supplied, **values))
    else:
        result = GameBridge().request(args.command, **values)
    print(json.dumps(result, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
