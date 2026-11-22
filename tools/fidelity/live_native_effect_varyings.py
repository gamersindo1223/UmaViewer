"""Give every LiveNativeEffect shader its own native-sized varyings struct.

Problem (found by tools/fidelity/live_sweep.py on live 1025): the shared
`LiveNativeEffectVaryings` in LiveNativeEffectCommon.hlsl declared texcoord0..14 + instanceID +
color0 = 18 outputs, over the vs_4_0 limit of 16 (error X4571), so those effect passes failed to
compile and did not draw. It also lacked `texcoord15`, which two shaders write.

The native programs never need that width: across all 101 effect vertex programs the maximum
native output-register count is 6, and the largest per-shader vertex/fragment field union is 7.
Each shader therefore gets a struct containing exactly the fields its own programs write or read,
with each field's semantic unchanged, so vertex output and fragment input still match.

Python -I. `--check` reports without writing; default rewrites in place and is idempotent.
"""
from __future__ import annotations
import argparse
from pathlib import Path
import re
import sys

COMMON = "LiveNativeEffectCommon.hlsl"
MAX_INTERPOLATORS = 16  # D3D11 vs_4_0 output limit
STRUCT = re.compile(r"\nstruct LiveNativeEffectVaryings\n\{.*?\n\};\n", re.S)
BEGIN, END = "// BEGIN per-shader varyings (live_native_effect_varyings.py)", "// END per-shader varyings"
OWN = re.compile(re.escape(BEGIN) + r".*?" + re.escape(END) + r"\n", re.S)
FRAGMENT = re.compile(r"LiveNativeEffectFragment\(LiveNativeEffectVaryings input\).*?\n\}", re.S)


def declaration(field):
    if field == "positionCS": return "    float4 positionCS : SV_POSITION;"
    if field == "instanceID": return "    nointerpolation uint instanceID : TEXCOORD15;"
    if field == "color0": return "    float4 color0 : COLOR0;"
    match = re.fullmatch(r"texcoord(\d+)", field)
    if not match: raise ValueError("Unknown native varying field: " + field)
    return f"    float4 {field} : TEXCOORD{match.group(1)};"


def order(field):
    if field == "positionCS": return (0, 0)
    if field == "color0": return (3, 0)
    if field == "instanceID": return (2, 0)
    return (1, int(field[8:]))


def fields_of(text):
    written = set(re.findall(r"result\.(\w+)(?:\.\w+)?\s*=", text))
    read = set()
    for body in FRAGMENT.findall(text):
        read |= set(re.findall(r"input\.(\w+)", body))
    if read - written:
        raise ValueError("Fragment reads fields no vertex program writes: " + ", ".join(sorted(read - written)))
    fields = written | read | {"positionCS"}
    if "instanceID" in fields and "texcoord15" in fields:
        raise ValueError("instanceID and texcoord15 would share TEXCOORD15")
    return sorted(fields, key=order)


def block(fields):
    lines = [BEGIN, "// Exactly this shader's native transport; see live_native_effect_varyings.py.",
             "struct LiveNativeEffectVaryings", "{"] + [declaration(f) for f in fields] + ["};", END]
    return "\n".join(lines) + "\n"


def interpolators(fields):
    return sum(1 for f in fields if f != "positionCS")


def process(directory, write):
    directory = Path(directory)
    common = directory / COMMON
    report = {"shaders": 0, "changed": [], "max_interpolators": 0, "over_limit": []}
    common_text = common.read_text(encoding="utf-8")
    stripped = STRUCT.sub("\n", common_text, count=1)
    if "struct LiveNativeEffectVaryings" in stripped:
        raise ValueError("Shared struct still present after removal")
    if stripped != common_text:
        report["changed"].append(COMMON)
        if write: common.write_text(stripped, encoding="utf-8", newline="\n")
    for path in sorted(directory.glob("*.hlsl")):
        if path.name == COMMON: continue
        text = path.read_text(encoding="utf-8")
        base = OWN.sub("", text)
        fields = fields_of(base)
        count = interpolators(fields)
        report["shaders"] += 1
        report["max_interpolators"] = max(report["max_interpolators"], count)
        if count > MAX_INTERPOLATORS: report["over_limit"].append((path.name, count))
        anchor = '#include "LiveNativeEffectCommon.hlsl"\n'
        if base.count(anchor) != 1: raise ValueError("Missing or repeated common include: " + path.name)
        updated = base.replace(anchor, anchor + block(fields), 1)
        if updated != text:
            report["changed"].append(path.name)
            if write: path.write_text(updated, encoding="utf-8", newline="\n")
    return report


def main(argv=None):
    if not sys.flags.isolated: raise SystemExit("python -I required")
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--dir", default=str(Path(__file__).resolve().parents[2] / "Assets/Resources/LiveNativeEffectShaders"))
    parser.add_argument("--check", action="store_true", help="Report only; write nothing")
    args = parser.parse_args(argv)
    report = process(args.dir, write=not args.check)
    print(f"shaders={report['shaders']} max_interpolators={report['max_interpolators']} "
          f"over_limit={report['over_limit']} changed={len(report['changed'])}")
    return 1 if report["over_limit"] else 0


if __name__ == "__main__":
    raise SystemExit(main())
