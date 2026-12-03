"""Disassemble native IL2CPP method bodies from a Windows PE snapshot.

Reads GameAssembly_dump.dll (the October native snapshot used across this
project) and prints capstone x64 disassembly for the RVAs listed in
_dump_oct/artifacts/dump.cs. Annotations:

- E8/E9 rel32 branches: resolved to the target RVA (or "sub_<rva>").
- RIP-relative memory operands: resolved to the absolute image VA and the
  containing PE section, so repeated references to the same .rdata/metadata
  addresses can be compared across bodies.
- Short jumps: printed as-is with the resolved target.

Literal-slot resolution is intentionally NOT attempted here; shader property
names for the BgLiveWave port were read from the running game via
Gallop.ShaderManager.GetPropertyName (see CLAUDE.md provenance).

Usage (python -I):
  python tools/fidelity/native_body_disasm.py --pe D:/il2cppdumper/_dump_oct/GameAssembly_dump.dll --rva 0x52E1A40 0x52E1BC0
  python tools/fidelity/native_body_disasm.py --pe ... --rva-list file.txt
  # one RVA per line; "0x" optional; blank lines and #-comments ignored
"""
from __future__ import annotations

import argparse
import sys
from pathlib import Path

import capstone
import pefile


def parse_rvas(text):
    out = []
    for line in text.splitlines():
        line = line.split("#", 1)[0].strip()
        if line:
            out.append(int(line, 16))
    return out


def main(argv=None):
    if not sys.flags.isolated:
        raise SystemExit("python -I required")
    parser = argparse.ArgumentParser(description=__doc__,
                                     formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--pe", required=True, help="Path to the PE snapshot")
    parser.add_argument("--rva", nargs="*", default=[], help="RVAs to disassemble (hex)")
    parser.add_argument("--rva-list", help="File with one hex RVA per line")
    parser.add_argument("--length", type=int, default=420, help="Bytes to decode per RVA")
    parser.add_argument("--detail", action="store_true", help="Also print raw operand bytes")
    args = parser.parse_args(argv)

    targets = list(args.rva) and [int(v, 16) for v in args.rva]
    if args.rva_list:
        targets = parse_rvas(Path(args.rva_list).read_text(encoding="utf-8"))
    if not targets:
        raise SystemExit("No RVAs given.")

    pe = pefile.PE(args.pe, fast_load=True)
    image_base = pe.OPTIONAL_HEADER.ImageBase

    md = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_64)
    md.detail = True

    for rva in targets:
        try:
            data = pe.get_data(rva, args.length)
        except pefile.PEFormatError as error:
            print(f"=== RVA 0x{rva:X}: unmapped ({error}) ===")
            continue
        print(f"=== RVA 0x{rva:X} (VA 0x{image_base + rva:X}) ===")
        for insn in md.disasm(bytes(data), image_base + rva):
            note = ""
            if insn.mnemonic in ("call", "jmp") and insn.operands and insn.operands[0].type == capstone.x86.X86_OP_IMM:
                target = insn.operands[0].imm - image_base
                note = f"  -> 0x{target:X}"
            else:
                rips = [op for op in insn.operands if op.type == capstone.x86.X86_OP_MEM
                        and op.mem.base == capstone.x86.X86_REG_RIP]
                if rips:
                    absolute = insn.address + insn.size + rips[0].mem.disp
                    section = pe.get_section_by_rva(absolute - image_base)
                    name = section.Name.rstrip(b"\0").decode(errors="replace") if section else "?"
                    note = f"  ; [{name}] VA 0x{absolute:X} RVA 0x{absolute - image_base:X}"
            raw = f" {insn.bytes.hex()}" if args.detail else ""
            print(f"  {insn.address - image_base:8X}: {insn.mnemonic:8}{insn.op_str}{raw}{note}")
        print()


if __name__ == "__main__":
    raise SystemExit(main())
