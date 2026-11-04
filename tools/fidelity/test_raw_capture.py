"""Raw-capture channel order and validation, independent of scene appearance."""
import hashlib
from pathlib import Path
import struct
import tempfile
import unittest
from unittest.mock import patch

from PIL import Image

from game_bridge import GameBridge, GameBridgeError, convert_raw_capture, read_raw_capture


class RawCaptureTests(unittest.TestCase):
    def setUp(self):
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.root = Path(temporary.name)
        self.raw = self.root / "frame.raw"
        self.png = self.root / "frame.png"

    def raw_bytes(self, order):
        colors = [(255, 0, 0, 255), (0, 0, 255, 255), (41, 74, 122, 255), (3, 199, 71, 17)]
        pixels = bytes(c for pixel in colors for c in (pixel if order == "RGBA" else (pixel[2], pixel[1], pixel[0], pixel[3])))
        return struct.pack("<ii", 2, 2) + pixels

    def test_rgba_preserves_red_blue_known_overlay_color_and_alpha(self):
        self.raw.write_bytes(self.raw_bytes("RGBA"))
        image = read_raw_capture(self.raw, "RGBA")
        self.assertEqual(image.mode, "RGBA")
        self.assertEqual(list(image.getdata()), [(255, 0, 0, 255), (0, 0, 255, 255),
                                               (41, 74, 122, 255), (3, 199, 71, 17)])

    def test_bgra_is_supported_only_when_explicit(self):
        self.raw.write_bytes(self.raw_bytes("BGRA"))
        image = read_raw_capture(self.raw, "BGRA")
        self.assertEqual(image.getpixel((0, 0)), (255, 0, 0, 255))
        self.assertEqual(image.getpixel((0, 1)), (41, 74, 122, 255))
        self.assertEqual(image.getpixel((1, 1)), (3, 199, 71, 17))

    def test_the_old_bgra_assumption_reverses_asymmetric_fixture(self):
        self.raw.write_bytes(self.raw_bytes("RGBA"))
        self.assertEqual(read_raw_capture(self.raw, "BGRA").getpixel((0, 1)), (122, 74, 41, 255))
        self.assertNotEqual(read_raw_capture(self.raw, "BGRA").getpixel((0, 1)), (41, 74, 122, 255))

    def test_missing_or_invalid_order_is_rejected(self):
        for order in (None, "ARGB", "rgba", 28, True, ""):
            with self.subTest(order=order), self.assertRaises(ValueError):
                read_raw_capture(self.raw, order)

    def test_dimensions_length_and_allocation_bound_are_validated(self):
        for payload in (b"", b"1234567", struct.pack("<ii", 0, 2), struct.pack("<ii", -1, 2),
                        struct.pack("<ii", 2**30, 2**30), struct.pack("<ii", 2, 2) + b"123",
                        self.raw_bytes("RGBA") + b"extra"):
            self.raw.write_bytes(payload)
            with self.subTest(length=len(payload)), self.assertRaises(GameBridgeError):
                read_raw_capture(self.raw, "RGBA")

    def test_conversion_preserves_raw_and_refuses_existing_png(self):
        self.raw.write_bytes(self.raw_bytes("RGBA"))
        original = hashlib.sha256(self.raw.read_bytes()).hexdigest()
        result = convert_raw_capture(self.raw, self.png, "RGBA")
        self.assertEqual(result["channelOrder"], "RGBA")
        self.assertFalse(result["formatReportedByBridge"])
        self.assertEqual(hashlib.sha256(self.raw.read_bytes()).hexdigest(), original)
        with Image.open(self.png) as image:
            self.assertEqual(image.getpixel((0, 1)), (41, 74, 122))
        before = self.png.read_bytes()
        with self.assertRaises(FileExistsError):
            convert_raw_capture(self.raw, self.png, "BGRA")
        self.assertEqual(self.png.read_bytes(), before)

    def test_screenshot_requires_format_before_network_or_file_creation(self):
        bridge = GameBridge()
        with patch.object(bridge, "request") as request:
            with self.assertRaises(ValueError):
                bridge.screenshot(self.png)
            request.assert_not_called()
        self.assertEqual(list(self.root.iterdir()), [])

    def test_screenshot_uses_the_same_explicit_decoder(self):
        bridge = GameBridge()
        def request(command, **arguments):
            self.assertEqual(command, "screenshot")
            Path(arguments["path"]).write_bytes(self.raw_bytes("RGBA"))
            return {"ok": True, "width": 2, "height": 2}
        with patch.object(bridge, "request", side_effect=request):
            result = bridge.screenshot(self.png, channel_order="RGBA")
        self.assertEqual(result["width"], 2)
        self.assertEqual(result["height"], 2)
        self.assertEqual(result["channelOrder"], "RGBA")
        with Image.open(self.png) as image:
            self.assertEqual(image.getpixel((0, 1)), (41, 74, 122))


if __name__ == "__main__":
    unittest.main()
