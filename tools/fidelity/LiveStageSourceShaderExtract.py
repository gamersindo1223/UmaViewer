"""Read-only, memory-bounded extraction of the pinned native Stage/Prop shader set.
Run with Python -I -B from the project (never from native/extracted directories).
The UnityFS payload is spooled one <=4 MiB block at a time; SerializedFile stays
file-backed and one Shader typetree/program segment is held at a time. No Unity,
shader compilation, game native plugin, source asset, database or Config writes.
D3DDisassemble only formats existing DXBC instructions; it does not compile/run.
"""
import argparse
import ctypes
import gc
import hashlib
import io
import json
import pathlib
import struct
import sys

assert sys.flags.isolated and sys.dont_write_bytecode, 'Run Python -I -B'
BUNDLE_SHA = '7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3'
MAX_BLOCK = 4 * 1024 * 1024
MAX_OBJECT = 8 * 1024 * 1024


class MemoryStatus(ctypes.Structure):
    _fields_ = [('length', ctypes.c_ulong), ('load', ctypes.c_ulong)] + [(n, ctypes.c_ulonglong) for n in ('totalPhys', 'availPhys', 'totalPage', 'availPage', 'totalVirt', 'availVirt', 'extVirt')]


def memory_guard(extra=0):
    state = MemoryStatus(); state.length = ctypes.sizeof(state)
    if not ctypes.windll.kernel32.GlobalMemoryStatusEx(ctypes.byref(state)):
        raise RuntimeError('Cannot measure physical AND commit headroom')
    if min(state.availPhys, state.availPage) < 2 * 1024 ** 3 + extra:
        raise RuntimeError('HALT: physical/commit floor breached: ' + repr((state.availPhys, state.availPage, extra)))
    return {'physicalGiB': state.availPhys / 2 ** 30, 'commitGiB': state.availPage / 2 ** 30}


def sha(path):
    digest = hashlib.sha256()
    with path.open('rb') as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b''):
            digest.update(block)
    return digest.hexdigest()


def cstring(stream, limit=4096):
    value = bytearray()
    for _ in range(limit):
        c = stream.read(1)
        if c == b'\0': return value.decode('utf-8')
        if not c: break
        value.extend(c)
    raise ValueError('Unterminated bounded native string')


def unpack(stream, fmt):
    size = struct.calcsize(fmt); data = stream.read(size)
    assert len(data) == size
    return struct.unpack(fmt, data)


def spool_bundle(bundle, output):
    import lz4.block
    def decompress(data, size, flags):
        assert 0 <= size <= MAX_BLOCK and len(data) <= MAX_BLOCK
        if flags & 63 == 0:
            assert len(data) == size
            return data
        assert flags & 63 in (2, 3), ('Unsupported UnityFS compression', flags)
        result = lz4.block.decompress(data, uncompressed_size=size)
        assert len(result) == size
        return result
    with bundle.open('rb') as stream:
        assert cstring(stream) == 'UnityFS'
        version, = unpack(stream, '>I'); assert version == 8
        player = cstring(stream); engine = cstring(stream)
        size, csize, usize, flags = unpack(stream, '>QIII')
        assert size == bundle.stat().st_size and flags & 0x80 == 0
        stream.seek((stream.tell() + 15) & ~15)
        directory = io.BytesIO(decompress(stream.read(csize), usize, flags))
        directory.read(16)
        count, = unpack(directory, '>I'); assert 0 < count <= 8192
        blocks = [unpack(directory, '>IIH') for _ in range(count)]
        nfiles, = unpack(directory, '>I'); assert nfiles == 1, 'Do not guess multi-file payload layout'
        offset, length, file_flags = unpack(directory, '>QQI'); name = cstring(directory)
        assert directory.tell() == usize and offset == 0
        assert length == sum(b[0] for b in blocks) and length <= 128 * 1024 * 1024
        if flags & 0x200: stream.seek((stream.tell() + 15) & ~15)
        with output.open('xb') as out:
            for uncompressed, compressed, block_flags in blocks:
                memory_guard(MAX_BLOCK * 2)
                data = stream.read(compressed); assert len(data) == compressed
                out.write(decompress(data, uncompressed, block_flags))
        assert stream.tell() == size and output.stat().st_size == length
    return {'engine': engine, 'player': player, 'name': name, 'length': length, 'blocks': len(blocks), 'largestBlock': max(b[0] for b in blocks), 'serializedSha256': sha(output)}


# Exact independently-owned C/Monitor identities, read from their runtime mappings.
# No stage/prop family is excluded merely because a current song does not use it.
OTHER_OWNERS = {
    'Gallop/3D/Live/Stage/StageProjectorBlend': 'NativeProjectedShaderLibrary',
    'Gallop/3D/Live/Stage/StageProjectorBlendVertexAlpha': 'NativeProjectedShaderLibrary',
    'Gallop/3D/Live/Stage/StageProjectorBlendAnimVertexAlpha': 'NativeProjectedShaderLibrary',
    'Hidden/Gallop/3D/Live/Stage/Projector': 'NativeProjectedShaderLibrary',
    'Hidden/Gallop/3D/Live/Stage/ProjectorVertexAlpha': 'NativeProjectedShaderLibrary',
    'Hidden/Gallop/3D/Live/Stage/ProjectorAnimVertexAlpha': 'NativeProjectedShaderLibrary',
    'Gallop/3D/Live/Stage/Laser': 'NativeProjectedShaderLibrary',
    'Gallop/3D/Live/Stage/StageBeamLight': 'NativeProjectedShaderLibrary',
    'Gallop/3D/Live/Stage/StageBeamLightFadeout': 'NativeProjectedShaderLibrary',
    'Gallop/3D/Live/Stage/StageBeamLightCutoff': 'NativeProjectedShaderLibrary',
    'Gallop/3D/Live/Stage/Monitor': 'LiveMonitorShaders',
    'Gallop/3D/Live/Stage/MonitorAdditive': 'LiveMonitorShaders',
    'Gallop/3D/Live/Stage/MonitorAdditiveProjector': 'LiveMonitorShaders',
    'Gallop/3D/Live/Stage/StageMonitorBlendTransparent': 'LiveMonitorShaders',
    'Gallop/3D/Live/Stage/StageMonitorBlendProjectorTransparent': 'LiveMonitorShaders',
    'Gallop/3D/Live/Stage/MonitorOverlayGlayAlpha': 'LiveMonitorShaders',
}


def in_scope(name):
    identity = name.removeprefix('Hidden/')
    return identity.startswith(('Gallop/3D/Live/Stage/', 'Gallop/3D/Prop/'))


def disassembler():
    # Resolve the trusted OS copy explicitly; never search extracted directories.
    system = ctypes.create_unicode_buffer(32768)
    count = ctypes.windll.kernel32.GetSystemDirectoryW(system, len(system))
    assert 0 < count < len(system)
    path = pathlib.Path(system.value) / 'd3dcompiler_47.dll'
    assert path.is_absolute() and path.is_file()
    library = ctypes.WinDLL(str(path), winmode=0x00000800)
    provenance = {'path': str(path), 'sha256': sha(path), 'entryPoint': 'D3DDisassemble', 'flags': '0x80 (raw binary32 literals)'}
    library.D3DDisassemble.argtypes = [ctypes.c_void_p, ctypes.c_size_t, ctypes.c_uint, ctypes.c_char_p, ctypes.POINTER(ctypes.c_void_p)]
    library.D3DDisassemble.restype = ctypes.c_long
    def format_program(data):
        source = ctypes.create_string_buffer(data); result = ctypes.c_void_p()
        status = library.D3DDisassemble(source, len(data), 0x80, None, ctypes.byref(result))
        if status or not result: raise RuntimeError('D3DDisassemble: ' + str(status))
        table = ctypes.cast(result, ctypes.POINTER(ctypes.POINTER(ctypes.c_void_p))).contents
        get_pointer = ctypes.WINFUNCTYPE(ctypes.c_void_p, ctypes.c_void_p)(table[3])
        get_size = ctypes.WINFUNCTYPE(ctypes.c_size_t, ctypes.c_void_p)(table[4])
        release = ctypes.WINFUNCTYPE(ctypes.c_ulong, ctypes.c_void_p)(table[2])
        try:
            size = get_size(result); assert size <= MAX_OBJECT * 8
            return ctypes.string_at(get_pointer(result), size).rstrip(b'\0').decode('utf-8')
        finally: release(result)
    return format_program, provenance


def extract_programs(tree, folder, record, format_program):
    import lz4.block
    blob = bytes(tree.pop('compressedBlob'))
    assert len(blob) <= MAX_OBJECT
    for pindex, platform in enumerate(tree['platforms']):
        assert platform == 4, ('Unexpected platform', record['name'], platform)
        counts = set()
        for segment, (offset, length, size) in enumerate(zip(tree['offsets'][pindex], tree['compressedLengths'][pindex], tree['decompressedLengths'][pindex])):
            assert 0 <= offset <= len(blob) and 0 < length <= len(blob) - offset and 0 < size <= MAX_OBJECT
            memory_guard(size * 3 + MAX_BLOCK)
            raw = lz4.block.decompress(blob[offset:offset + length], uncompressed_size=size)
            assert len(raw) == size
            count, = struct.unpack_from('<i', raw); assert 0 < count <= 8192
            counts.add(count)
            for index in range(count):
                off, n, seg = struct.unpack_from('<iii', raw, 4 + index * 12)
                if seg != segment: continue
                assert 0 <= off < len(raw) and 8 <= n <= len(raw) - off
                code = raw[off:off + n]; version, typ = struct.unpack_from('<ii', code)
                start = code.find(b'DXBC')
                if start < 0:
                    assert version == 202012090
                    (folder / ('parameters-' + str(index) + '.bin')).write_bytes(code)
                    record['parameterBlobs'].append({'index': index, 'sha256': hashlib.sha256(code).hexdigest()})
                    continue
                assert typ in (15, 17), ('Unhandled non-VS/PS native program', record['name'], typ)
                nbytes, = struct.unpack_from('<I', code, start + 24)
                assert 32 <= nbytes <= len(code) - start
                data = code[start:start + nbytes]
                nkeys, = struct.unpack_from('<i', code, 24); assert 0 <= nkeys <= 128
                keys = []; pos = 28
                for _ in range(nkeys):
                    nkey, = struct.unpack_from('<i', code, pos); pos += 4
                    assert 0 <= nkey <= 256 and pos + nkey <= start
                    keys.append(code[pos:pos + nkey].decode('utf-8')); pos = (pos + nkey + 3) & ~3
                stem = folder / ('program-' + str(index))
                stem.with_suffix('.dxbc').write_bytes(data)
                text = format_program(data); stem.with_suffix('.txt').write_text(text, encoding='utf-8')
                record['programs'].append({'index': index, 'type': typ, 'keywords': keys, 'sha256': hashlib.sha256(data).hexdigest(), 'asm': str(stem.with_suffix('.txt')), 'asmSha256': hashlib.sha256(text.encode('utf-8')).hexdigest()})
            del raw
        assert len(counts) == 1
        assert len(record['programs']) + len(record['parameterBlobs']) == next(iter(counts))
    return tree


def main():
    parser = argparse.ArgumentParser(); parser.add_argument('bundle', type=pathlib.Path); parser.add_argument('output', type=pathlib.Path)
    args = parser.parse_args()
    print('MEMORY', memory_guard(64 * 1024 * 1024), flush=True)
    assert sha(args.bundle) == BUNDLE_SHA, 'Only exact approved native bytes may be ported'
    assert not args.output.exists(), 'Output MUST be a new empty isolated directory'
    args.output.mkdir()
    serialized = args.output / 'serialized.assets'
    layout = spool_bundle(args.bundle, serialized)
    # Read installed UnityPy only; input is data, never code/import search path.
    from UnityPy.files.SerializedFile import SerializedFile
    from UnityPy.streams import EndianBinaryReader
    memory_guard(64 * 1024 * 1024)
    reader = EndianBinaryReader(str(serialized))
    assets = SerializedFile(reader, name=layout['name'])
    assert len(assets.objects) <= 2048
    paths = {}
    for name, reference in assets.container.items(): paths.setdefault(reference.path_id, []).append(name)
    report = {'bundle': str(args.bundle), 'sha256': BUNDLE_SHA, 'layout': layout, 'index': [], 'shaders': [], 'otherOwners': [], 'missing': []}
    format_program, report['disassembler'] = disassembler()
    for index, obj in enumerate(assets.objects.values()):
        if obj.type.name != 'Shader': continue
        if index % 8 == 0: memory_guard(64 * 1024 * 1024)
        assert 0 < obj.byte_size <= MAX_OBJECT
        tree = obj.read_typetree(); native = tree['m_ParsedForm']['m_Name']; source_paths = paths.get(obj.path_id, [])
        report['index'].append({'name': native, 'pathId': obj.path_id, 'assetPaths': source_paths})
        if not in_scope(native):
            del tree; continue
        assert len(source_paths) == 1, (native, source_paths)
        if native in OTHER_OWNERS:
            report['otherOwners'].append({'name': native, 'pathId': obj.path_id, 'assetPath': source_paths[0], 'owner': OTHER_OWNERS[native]})
            del tree; continue
        folder = args.output / native.replace('/', '__'); folder.mkdir()
        record = {'name': native, 'assetPath': source_paths[0], 'pathId': obj.path_id, 'folder': str(folder), 'platforms': tree['platforms'], 'programs': [], 'parameterBlobs': []}
        extract_programs(tree, folder, record, format_program)
        text = json.dumps(tree, indent=2, ensure_ascii=True)
        (folder / 'tree.json').write_text(text, encoding='utf-8'); record['treeSha256'] = hashlib.sha256(text.encode('utf-8')).hexdigest()
        report['shaders'].append(record)
        (args.output / 'manifest.partial.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
        print(native, 'subshaders', len(tree['m_ParsedForm']['m_SubShaders']), 'passes', sum(len(s['m_Passes']) for s in tree['m_ParsedForm']['m_SubShaders']), 'programs', len(record['programs']), flush=True)
        del tree; gc.collect()
    reader.dispose()
    assert sha(args.bundle) == BUNDLE_SHA
    assert not (set(OTHER_OWNERS) - {x['name'] for x in report['otherOwners']}), 'Expected adjacent owner missing from pinned index'
    report['memoryAtEnd'] = memory_guard()
    (args.output / 'manifest.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
    print('EXTRACTED', len(report['shaders']), 'families;', len(report['index']), 'native identities indexed; original unchanged', flush=True)


if __name__ == '__main__': main()
