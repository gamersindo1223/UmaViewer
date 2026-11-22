"""Fail-closed October stage/prop DXBC -> editable ShaderLab/HLSL source.
This is a source emitter, NOT a compiler and NOT a native bundle wrapper.
Read-only reuse of the inspected character emitter (sha256
2b8833c1af3d44aa6099010c723fbe973e4302ae11cbd2f601e69e312f380205).
Stage extensions preserve native shadow compare sampling, dynamic buffer access,
control-flow loops and exact signed/integer operations. No character/post output changes.
"""
import argparse
import collections
import ctypes
import decimal
import hashlib
import itertools
import json
import pathlib
import re
import struct
import sys
import uuid

assert sys.flags.isolated and sys.dont_write_bytecode, 'Run Python -I -B'
XY = 'xyzw'
SOURCE_PREFIX = 'Hidden/UmaViewer/LiveNativeStage/'
RESOURCE_PREFIX = 'LiveStageShaders/'
BUNDLE_SHA = '7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3'
BUILTINS = {'unity_ObjectToWorld', 'unity_WorldToObject', 'unity_MatrixVP', 'unity_MatrixV', 'unity_MatrixInvV', 'glstate_matrix_projection', '_WorldSpaceCameraPos', '_ScreenParams', '_ProjectionParams', '_Time', 'unity_LightData'}
DECLARED_ONLY_KEYWORDS = {'STEREO_INSTANCING_ON', 'UNITY_SINGLE_PASS_STEREO', 'STEREO_MULTIVIEW_ON', 'STEREO_CUBEMAP_RENDER_ON'}

class MemoryStatus(ctypes.Structure):
    _fields_ = [('length', ctypes.c_ulong), ('load', ctypes.c_ulong)] + [(n, ctypes.c_ulonglong) for n in ('totalPhys', 'availPhys', 'totalPage', 'availPage', 'totalVirt', 'availVirt', 'extVirt')]

def memory_guard():
    value = MemoryStatus(); value.length = ctypes.sizeof(value)
    assert ctypes.windll.kernel32.GlobalMemoryStatusEx(ctypes.byref(value))
    assert min(value.availPhys, value.availPage) >= 2 * 1024 ** 3 + 128 * 1024 ** 2, ('2 GiB headroom', value.availPhys, value.availPage)

def sha_bytes(value):
    return hashlib.sha256(value).hexdigest()

def sha_text(value):
    return sha_bytes(value.encode('utf-8'))

def split_operands(value):
    result = []; start = depth = 0
    for i, c in enumerate(value):
        if c in '([': depth += 1
        if c in ')]': depth -= 1
        if c == ',' and depth == 0:
            result.append(value[start:i].strip()); start = i + 1
    result.append(value[start:].strip())
    return result

def canonical(value):
    return json.dumps(value, sort_keys=True, separators=(',', ':'))

def number(value):
    assert isinstance(value, (int, float))
    # ShaderLab Properties does not accept the exponent notation emitted by .9g:
    # e.g. Range(9.99999975e-05,1) fails with TVAL_ID where ',' is expected.
    # Expand that exact nine-significant-digit decimal (NOT a rounded fixed-places
    # approximation); this preserves every finite serialized binary32 bit pattern.
    # DXBC/HLSL constants use raw uint literals and are deliberately unaffected.
    result = format(decimal.Decimal(format(value, '.9g')), 'f')
    if '.' not in result: result += '.0'
    assert struct.pack('<f', float(result)) == struct.pack('<f', value), ('ShaderLab literal lost native bits', value, result)
    return result

class Reader:
    def __init__(self, value): self.value = value; self.offset = 0
    def integer(self):
        result = struct.unpack_from('<i', self.value, self.offset)[0]; self.offset += 4; return result
    def string(self):
        size = self.integer(); assert 0 <= size <= len(self.value) - self.offset
        result = self.value[self.offset:self.offset + size].decode('utf-8').rstrip('\0')
        self.offset = (self.offset + size + 3) & ~3; return result

def parameter_blob(path):
    assert path.stat().st_size <= 1024 * 1024, ('Oversized parameter blob', path)
    reader = Reader(path.read_bytes()); version = reader.integer(); sections = reader.integer(); reader.offset = 24
    assert version == 202012090 and 1 <= sections <= 32, (path, version, sections)
    buffers = []
    for _ in range(sections - 1):
        name = reader.string(); size = reader.integer(); count = reader.integer(); fields = []
        for _ in range(count):
            field_name = reader.string(); kind, rows, columns, matrix, array, offset = [reader.integer() for _ in range(6)]
            assert kind in (0, 1) and matrix in (0, 1) and array >= 0
            assert (rows == 1 and not matrix) or (rows == 4 and columns == 4 and matrix)
            fields.append({'name': field_name, 'kind': kind, 'dim': columns, 'matrix': bool(matrix), 'array': array, 'offset': offset})
        assert reader.integer() == 0, ('Unsupported struct fields', path, name)
        buffers.append({'name': name, 'size': size, 'fields': fields})
    textures = []; slots = {}
    resource_count = reader.integer(); assert 0 <= resource_count <= 128
    for _ in range(resource_count):
        name = reader.string(); kind = reader.integer()
        if kind == 0:
            index, sampler, dimension = [reader.integer() for _ in range(3)]
            assert dimension == 4, ('Unsupported texture blob', path, name, kind, dimension)
            textures.append((name, index, sampler))
        elif kind == 1:
            # Native variant-only constant buffers have resource binding entries.
            # Unlike texture entries they contain slot and zero array count only.
            index, count = reader.integer(), reader.integer()
            assert count == 0 and name not in slots and 0 <= index < 16
            slots[name] = index
        else: raise RuntimeError(('Unsupported parameter resource kind', path, name, kind))
    assert reader.offset == len(reader.value), ('Trailing parameter data', path, reader.offset, len(reader.value))
    return buffers, textures, slots

def entries(program):
    result = []
    assert len(program['m_PlayerSubPrograms']) == len(program['m_ParameterBlobIndices'])
    for group, indices in zip(program['m_PlayerSubPrograms'], program['m_ParameterBlobIndices']):
        assert len(group) == len(indices)
        result.extend(zip(group, indices))
    return result

class Bindings:
    def __init__(self, ps, program, parameter_index, folder):
        names = {v: k for k, v in ps['m_NameIndices']}
        common = program['m_CommonParameters']
        assert not common['m_VectorParams'] and not common['m_MatrixParams']
        assert not common['m_BufferParams'] and not common['m_UAVParams'] and not common['m_Samplers']
        self.slots = {names[v['m_NameIndex']]: v['m_Index'] for v in common['m_ConstantBufferBindings']}
        buffers, textures, slots = parameter_blob(folder / ('parameters-' + str(parameter_index) + '.bin'))
        for name, slot in slots.items():
            if name in self.slots: assert self.slots[name] == slot
            self.slots[name] = slot
        self.fields = {}; self.cb = {}; self.textures = {}; self.samplers = {}; self.locations = {}; self.ranges = []
        for cb in common['m_ConstantBuffers']:
            assert not cb['m_StructParams']
            buffer = names[cb['m_NameIndex']]
            for v in cb['m_VectorParams']:
                self.add(names[v['m_NameIndex']], buffer, v['m_Index'], v['m_Dim'], v['m_Type'], v['m_ArraySize'], False)
            for v in cb['m_MatrixParams']:
                assert v['m_RowCount'] == 4 and v['m_Type'] == 0
                self.add(names[v['m_NameIndex']], buffer, v['m_Index'], 4, 0, v['m_ArraySize'], True)
        for t in common['m_TextureParams']:
            assert t['m_Dim'] == 2 and not t['m_MultiSampled']
            self.texture(names[t['m_NameIndex']], t['m_Index'], t['m_SamplerIndex'])
        for cb in buffers:
            assert cb['name'] in self.slots
            for f in cb['fields']:
                self.add(f['name'], cb['name'], f['offset'], f['dim'], f['kind'], f['array'], f['matrix'])
        for t in textures:
            self.texture(*t)
    def add(self, name, buffer, offset, dim, kind, array, matrix):
        assert kind in (0, 1) and 1 <= dim <= 4 and offset % 4 == 0, (name, offset, dim, kind)
        desc = {'name': name, 'buffer': buffer, 'dim': dim, 'kind': kind, 'array': array, 'matrix': matrix}
        if name in self.fields: assert self.fields[name] == desc, (name, self.fields[name], desc)
        self.fields[name] = desc
        self.locations.setdefault(name, set()).add(offset)
        region = {'slot': self.slots[buffer], 'start': offset // 16, 'rows': max(array, 1) * (4 if matrix else 1), 'offset': offset, **desc}
        if region not in self.ranges: self.ranges.append(region)
        width = 16 if matrix else dim
        stride = 16 if matrix else 4
        for i in range(max(array, 1)):
            for j in range(width):
                expr = name + ('[' + str(i) + ']' if array else '')
                if matrix:
                    # DXBC cb rows contain HLSL column-major matrix columns. HLSL's
                    # m[row][column] indexing is the inverse of the storage traversal.
                    expr += '[' + str(j % 4) + '][' + str(j // 4) + ']'
                elif dim != 1:
                    expr += '.' + XY[j]
                raw = 'asuint(' + expr + ')'
                key = (self.slots[buffer], offset // 4 + i * stride + j)
                binding = (raw, name)
                if key in self.cb: assert self.cb[key] == binding, ('Overlapping constant lane', key, self.cb[key], binding)
                self.cb[key] = binding
    def texture(self, name, index, sampler):
        if index in self.textures: assert self.textures[index] == name, ('Texture slot collision', index, name, self.textures[index])
        self.textures[index] = name
        if sampler >= 0:
            if sampler in self.samplers: assert self.samplers[sampler] == name, ('Sampler slot collision', sampler, name, self.samplers[sampler])
            self.samplers[sampler] = name
    def dynamic(self, slot, base, register, swizzle, required):
        # DXBC dynamic row addressing is reconstructed through the exact serialized
        # field array, never through an invented giant buffer/default scalar.
        regions = [r for r in self.ranges if r['slot'] == slot and r['start'] <= base < r['start'] + r['rows']]
        assert len(regions) == 1, ('Ambiguous dynamic buffer region', slot, base, regions)
        region = regions[0]
        assert region['offset'] % 16 == 0 and region['array'] > 0
        row = '(asint(' + register + ') + ' + str(base - region['start']) + ')'
        values = []
        for i, lane in enumerate(swizzle):
            n = XY.index(lane)
            if not region['matrix'] and n >= region['dim']:
                assert XY[i] not in required, ('Dynamic access to unbound lane', region, lane, required)
                values.append('0u'); continue
            if region['matrix']:
                expression = region['name'] + '[' + row + ' / 4][' + str(n) + '][' + row + ' % 4]'
            else:
                expression = region['name'] + '[' + row + ']' + ('.' + lane if region['dim'] > 1 else '')
            values.append('asuint(' + expression + ')')
        return 'uint4(' + ', '.join(values) + ')', region
    def fingerprint(self):
        return canonical({'cb': sorted((slot, lane, raw) for (slot, lane), (raw, _) in self.cb.items()), 'textures': self.textures, 'samplers': self.samplers})

SIGNATURE = re.compile(r'// (\w+)\s+(\d+)\s+([xyzw]+)\s+(\d+)\s+(\w+)\s+(\w+)(?:\s+([xyzw]+))?\s*$')

def signatures(text):
    data = {'input': [], 'output': []}; section = None
    for line in text.splitlines():
        if 'Input signature:' in line: section = 'input'
        elif 'Output signature:' in line: section = 'output'
        match = SIGNATURE.fullmatch(line)
        if match and section:
            name, index, mask, register, system, kind, used = match.groups()
            if system == 'FFACE':
                # Cygames manga fragment reflection declares SV_IsFrontFace, but the
                # DXBC has no dcl_input/use for that optimized-away signature entry.
                assert kind == 'uint' and not used, ('Used front-face input requires transport', line)
                continue
            assert kind == 'float' and system in ('NONE', 'POS', 'TARGET'), (line, kind, system)
            data[section].append({'semantic': name.upper(), 'index': int(index), 'mask': mask, 'register': int(register), 'used': used or ''})
    assert data['output'], ('Missing output signature', text[:400])
    return data

def field_name(sig):
    return 'positionCS' if sig['semantic'] == 'SV_POSITION' else sig['semantic'].lower() + str(sig['index'])

class Translator:
    def __init__(self, text, bindings, stage):
        self.text = text; self.bindings = bindings; self.stage = stage; self.used_fields = set(); self.used_textures = set(); self.used_samplers = set(); self.used_lanes = set(); self.op_counts = collections.Counter()
        self.dynamic_reads = []; self.comparison_samplers = set(); self.sampler_modes = {}
        self.sig = signatures(text)
    def raw(self, source, required='xyzw'):
        source = source.strip(); negate = source.startswith('-'); source = source[1:] if negate else source
        absolute = source.startswith('|') and source.endswith('|'); source = source[1:-1] if absolute else source
        if source.startswith('l('):
            values = [v.strip() for v in source[2:-1].split(',')]
            assert len(values) in (1, 4), source
            values = values * 4 if len(values) == 1 else values
            assert all(re.fullmatch('0x[0-9a-fA-F]{8}', v) for v in values), source
            result = 'uint4(' + ', '.join(v + 'u' for v in values) + ')'
        else:
            match = re.fullmatch(r'cb(\d+)\[(\d+)\](?:\.([xyzw]+))?', source)
            if match:
                slot, row = int(match[1]), int(match[2]); swizzle = match[3] or XY
                assert len(swizzle) in (1, 4), source
                swizzle = swizzle * 4 if len(swizzle) == 1 else swizzle
                lanes = []
                for i, lane in enumerate(swizzle):
                    key = (slot, row * 4 + XY.index(lane))
                    binding = self.bindings.cb.get(key)
                    if XY[i] in required:
                        assert binding is not None, ('Unbound constant actually read', self.stage, source, required, key)
                        self.used_fields.add(binding[1]); self.used_lanes.add(key)
                    lanes.append(binding[0] if binding else '0u')
                result = 'uint4(' + ', '.join(lanes) + ')'
            else:
                dynamic = re.fullmatch(r'cb(\d+)\[(r\d+\.[xyzw]) \+ (\d+)\](?:\.([xyzw]+))?', source)
                if dynamic:
                    slot, register, base = int(dynamic[1]), dynamic[2], int(dynamic[3]); swizzle = dynamic[4] or XY
                    assert len(swizzle) in (1, 4)
                    swizzle = swizzle * 4 if len(swizzle) == 1 else swizzle
                    result, region = self.bindings.dynamic(slot, base, register, swizzle, required)
                    self.used_fields.add(region['name'])
                    record = {'source': source, 'required': required, 'slot': slot, 'base': base, 'field': region['name'], 'regionStart': region['start'], 'regionRows': region['rows']}
                    if record not in self.dynamic_reads: self.dynamic_reads.append(record)
                else:
                    match = re.fullmatch(r'([rvo]\d+)(?:\.([xyzw]+))?', source)
                    assert match, ('Unsupported operand', source)
                    swizzle = match[2] or XY; assert len(swizzle) in (1, 4), source
                    swizzle = swizzle * 4 if len(swizzle) == 1 else swizzle
                    result = match[1] + '.' + swizzle
        if absolute: result = '(' + result + ' & 0x7fffffffu)'
        if negate: result = '(' + result + ' ^ 0x80000000u)'
        return result
    def floating(self, source, required='xyzw'):
        return 'asfloat(' + self.raw(source, required) + ')'
    def emit(self):
        vertex = self.stage == 'vertex'
        instructions = []; registers = set()
        for line in self.text.splitlines():
            line = line.strip()
            if not line or line.startswith('//'): continue
            if line.startswith(('vs_', 'ps_')):
                assert line in ('vs_4_0', 'ps_4_0'), line
                continue
            if line.startswith('dcl_'):
                assert not any(v in line for v in ('indexable', 'immediateConstant', 'nointerpolation', 'centroid', 'sample_index')), line
                sampler = re.fullmatch(r'dcl_sampler s(\d+), mode_(default|comparison)', line)
                if sampler:
                    name = self.bindings.samplers[int(sampler[1])]
                    self.sampler_modes[name] = sampler[2]
                    if sampler[2] == 'comparison': self.comparison_samplers.add(name)
                registers.update(re.findall(r'\b[rvo]\d+\b', line)); continue
            instructions.append(line); registers.update(re.findall(r'\b[rvo]\d+\b', line))
        for sig in self.sig['input']: registers.add('v' + str(sig['register']))
        for sig in self.sig['output']: registers.add('o' + str(sig['register']))
        output = []
        if vertex:
            output += ['struct LiveStageAttributes', '{']
            for sig in self.sig['input']:
                assert sig['semantic'] in ('POSITION', 'NORMAL', 'TANGENT', 'COLOR', 'TEXCOORD')
                dim = len(sig['mask']); typ = 'float' + (str(dim) if dim > 1 else '')
                output.append('    ' + typ + ' ' + field_name(sig) + ' : ' + sig['semantic'] + str(sig['index']) + ';')
            output += ['};', 'LiveStageVaryings LiveStageVertex(LiveStageAttributes input)', '{']
        else:
            output += ['float4 LiveStageFragment(LiveStageVaryings input) : SV_Target0', '{']
        for register in sorted(registers, key=lambda v: (v[0], int(v[1:]))):
            output.append('    uint4 ' + register + ' = 0u;')
        output += ['    precise float4 arithmetic = 0.0;', '    float4 sineValue = 0.0, cosineValue = 0.0;']
        for sig in self.sig['input']:
            dim = len(sig['mask']); expr = 'input.' + field_name(sig)
            if not vertex: expr += '.' + XY[:dim]
            output.append('    v' + str(sig['register']) + '.' + sig['mask'] + ' = asuint(' + expr + ');')
        indent = 1
        def add(line): output.append('    ' * indent + line)
        for index, line in enumerate(instructions):
            parts = line.split(None, 1); opcode = parts[0]; args = split_operands(parts[1]) if len(parts) > 1 else []
            self.op_counts[opcode] += 1
            saturate = opcode.endswith('_sat'); opcode = opcode[:-4] if saturate else opcode
            add('// DXBC ' + str(index) + ': ' + line)
            if opcode in ('if_z', 'if_nz'):
                assert not saturate and len(args) == 1
                test = '(' + self.raw(args[0], 'x') + ').x'
                add('if (' + test + (' == 0u' if opcode == 'if_z' else ' != 0u') + ') {'); indent += 1; continue
            if opcode == 'else': indent -= 1; add('} else {'); indent += 1; continue
            if opcode == 'endif': indent -= 1; add('}'); continue
            if opcode == 'loop':
                assert not args and not saturate
                add('[loop] while (true) {'); indent += 1; continue
            if opcode == 'endloop':
                assert not args and not saturate
                indent -= 1; add('}'); continue
            if opcode in ('breakc_nz', 'breakc_z'):
                assert len(args) == 1 and not saturate
                add('if ((' + self.raw(args[0], 'x') + ').x ' + ('!=' if opcode == 'breakc_nz' else '==') + ' 0u) break;'); continue
            if opcode == 'continue':
                assert not args and not saturate
                add('continue;'); continue
            if opcode == 'discard_nz':
                assert not vertex and len(args) == 1
                add('if ((' + self.raw(args[0], 'x') + ').x != 0u) discard;'); continue
            if opcode == 'ret':
                assert not args and index == len(instructions) - 1
                if vertex:
                    add('LiveStageVaryings result = (LiveStageVaryings)0;')
                    for sig in self.sig['output']:
                        dim = len(sig['mask']); add('result.' + field_name(sig) + '.' + XY[:dim] + ' = asfloat(o' + str(sig['register']) + ').' + sig['mask'] + ';')
                    add('return result;')
                else:
                    assert len(self.sig['output']) == 1 and self.sig['output'][0]['semantic'] == 'SV_TARGET'
                    add('return asfloat(o' + str(self.sig['output'][0]['register']) + ');')
                continue
            if opcode == 'sincos':
                assert len(args) == 3 and not saturate
                required = ''.join(c for c in XY if any(c in (a.partition('.')[2] or XY) for a in args[:2] if a != 'null'))
                add('sincos(' + self.floating(args[2], required) + ', sineValue, cosineValue);')
                for dst, value in zip(args[:2], ('sineValue', 'cosineValue')):
                    if dst != 'null': add(dst + ' = asuint(' + value + ').' + (dst.partition('.')[2] or XY) + ';')
                continue
            assert args, line
            dst, src = args[0], args[1:]; mask = dst.partition('.')[2] or XY
            assert re.fullmatch(r'[ro]\d+(?:\.[xyzw]+)?', dst), dst
            raw = lambda s: self.raw(s, mask)
            f = lambda s: self.floating(s, mask)
            value = None; is_float = True
            if opcode == 'mov': value = raw(src[0]); is_float = False
            elif opcode in ('add', 'mul', 'div'):
                assert len(src) == 2
                value = f(src[0]) + ' ' + {'add': '+', 'mul': '*', 'div': '/'}[opcode] + ' ' + f(src[1])
            elif opcode == 'mad': value = 'mad(' + ', '.join(f(v) for v in src) + ')'
            elif opcode in ('min', 'max'): value = opcode + '(' + ', '.join(f(v) for v in src) + ')'
            elif opcode in ('sqrt', 'rsq', 'frc', 'exp', 'log', 'round_ne', 'round_ni', 'round_z'):
                value = {'sqrt': 'sqrt', 'rsq': 'rsqrt', 'frc': 'frac', 'exp': 'exp2', 'log': 'log2', 'round_ne': 'round', 'round_ni': 'floor', 'round_z': 'trunc'}[opcode] + '(' + f(src[0]) + ')'
            elif opcode in ('dp2', 'dp3', 'dp4'):
                read_mask = XY[:int(opcode[-1])]
                value = '(dot((' + self.floating(src[0], read_mask) + ').' + read_mask + ', (' + self.floating(src[1], read_mask) + ').' + read_mask + ')).xxxx'
            elif opcode in ('lt', 'ge', 'eq', 'ne', 'ieq', 'ige', 'ilt'):
                signed = opcode.startswith('i'); op = {'lt': '<', 'ge': '>=', 'eq': '==', 'ne': '!=', 'ieq': '==', 'ige': '>=', 'ilt': '<'}[opcode]
                left = 'asint(' + raw(src[0]) + ')' if signed else f(src[0]); right = 'asint(' + raw(src[1]) + ')' if signed else f(src[1])
                value = '(uint4(' + left + ' ' + op + ' ' + right + ') * 0xffffffffu)'; is_float = False
            elif opcode in ('and', 'or', 'iadd'):
                value = '(' + raw(src[0]) + ' ' + {'and': '&', 'or': '|', 'iadd': '+'}[opcode] + ' ' + raw(src[1]) + ')'; is_float = False
            elif opcode == 'ishl':
                assert len(src) == 2
                value = '(' + raw(src[0]) + ' << (' + raw(src[1]) + ' & 31u))'; is_float = False
            elif opcode == 'imax': value = 'asuint(max(asint(' + raw(src[0]) + '), asint(' + raw(src[1]) + ')))'; is_float = False
            elif opcode == 'movc': value = 'LiveStageSelect(' + ', '.join(raw(v) for v in src) + ')'; is_float = False
            elif opcode == 'itof': value = 'float4(asint(' + raw(src[0]) + '))'
            elif opcode == 'ftoi': value = 'asuint(int4(' + f(src[0]) + '))'; is_float = False
            elif opcode in ('sample', 'sample_b', 'sample_l', 'sample_c_lz'):
                texture = re.fullmatch(r't(\d+)(?:\.([xyzw]+))?', src[1]); sampler = re.fullmatch(r's(\d+)', src[2])
                assert texture and sampler and len(src) == (3 if opcode == 'sample' else 4), line
                tex = self.bindings.textures[int(texture[1])]; sam = self.bindings.samplers[int(sampler[1])]
                sw = texture[2] or XY; assert len(sw) == 4
                self.used_textures.add(tex); self.used_samplers.add(sam)
                if opcode == 'sample_c_lz':
                    assert sam in self.comparison_samplers and sw == 'xxxx'
                    value = '(' + tex + '.SampleCmpLevelZero(sampler' + sam + ', (' + self.floating(src[0], 'xy') + ').xy, (' + self.floating(src[3], 'x') + ').x)).xxxx'
                else:
                    assert self.sampler_modes[sam] == 'default'
                    value = tex + '.' + {'sample': 'Sample', 'sample_b': 'SampleBias', 'sample_l': 'SampleLevel'}[opcode] + '(sampler' + sam + ', (' + self.floating(src[0], 'xy') + ').xy'
                    if len(src) == 4: value += ', (' + self.floating(src[3], 'x') + ').x'
                    value += ').' + sw
            else:
                raise RuntimeError('Unsupported DXBC opcode: ' + line)
            assert value is not None
            if is_float:
                add('arithmetic = ' + ('saturate(' + value + ')' if saturate else value) + ';')
                add(dst + ' = asuint(arithmetic).' + mask + ';')
            else:
                if saturate:
                    add('arithmetic = saturate(asfloat(' + value + '));'); add(dst + ' = asuint(arithmetic).' + mask + ';')
                else: add(dst + ' = (' + value + ').' + mask + ';')
        assert indent == 1
        output.append('}')
        return '\n'.join(output)

BLEND = {0: 'Zero', 1: 'One', 2: 'DstColor', 3: 'SrcColor', 4: 'OneMinusDstColor', 5: 'SrcAlpha', 6: 'OneMinusSrcColor', 7: 'DstAlpha', 8: 'OneMinusDstAlpha', 9: 'SrcAlphaSaturate', 10: 'OneMinusSrcAlpha'}
COMPARE = {0: 'Off', 1: 'Never', 2: 'Less', 3: 'Equal', 4: 'LEqual', 5: 'Greater', 6: 'NotEqual', 7: 'GEqual', 8: 'Always'}
STENCIL = {0: 'Keep', 1: 'Zero', 2: 'Replace', 3: 'IncrSat', 4: 'DecrSat', 5: 'Invert', 6: 'IncrWrap', 7: 'DecrWrap'}
BLEND_OP = {0: 'Add', 1: 'Sub', 2: 'RevSub', 3: 'Min', 4: 'Max'}

def state_field(value, lookup=None):
    if value['name'] not in ('', '<noninit>'): return '[' + value['name'] + ']'
    if lookup is not None: return lookup[int(value['val'])]
    return str(int(value['val'])) if float(value['val']).is_integer() else number(value['val'])

def tags(value):
    return 'Tags { ' + ' '.join(json.dumps(k) + '=' + json.dumps(v) for k, v in value['tags']) + ' }'

def pass_state(state):
    output = [tags(state['m_Tags']), 'Cull ' + state_field(state['culling'], {0: 'Off', 1: 'Front', 2: 'Back'}), 'ZClip ' + state_field(state['zClip'], {0: 'Off', 1: 'On'}), 'ZTest ' + state_field(state['zTest'], COMPARE), 'ZWrite ' + state_field(state['zWrite'], {0: 'Off', 1: 'On'}), 'Offset ' + state_field(state['offsetFactor']) + ', ' + state_field(state['offsetUnits']), 'AlphaToMask ' + state_field(state['alphaToMask'], {0: 'Off', 1: 'On'})]
    assert not state['rtSeparateBlend'] and state['conservative']['val'] == 0
    blend = state['rtBlend0']; factors = [state_field(blend[k], BLEND) for k in ('srcBlend', 'destBlend', 'srcBlendAlpha', 'destBlendAlpha')]
    output += ['Blend Off' if factors == ['One', 'Zero', 'One', 'Zero'] else 'Blend ' + ' '.join(factors[:2]) + ', ' + ' '.join(factors[2:]), 'BlendOp ' + state_field(blend['blendOp'], BLEND_OP) + ', ' + state_field(blend['blendOpAlpha'], BLEND_OP)]
    mask = int(blend['colMask']['val']); assert blend['colMask']['name'] == '<noninit>'
    output += ['ColorMask ' + (''.join(c for n, c in ((8, 'R'), (4, 'G'), (2, 'B'), (1, 'A')) if mask & n) or '0')]
    output += ['Stencil', '{', '    Ref ' + state_field(state['stencilRef']), '    ReadMask ' + state_field(state['stencilReadMask']), '    WriteMask ' + state_field(state['stencilWriteMask'])]
    for key, label, values in (('comp', 'Comp', COMPARE), ('pass', 'Pass', STENCIL), ('fail', 'Fail', STENCIL), ('zFail', 'ZFail', STENCIL)):
        output.append('    ' + label + ' ' + state_field(state['stencilOp'][key], values))
    for side in ('Front', 'Back'):
        s = state['stencilOp' + side]
        assert all(s[k]['name'] == '<noninit>' and s[k]['val'] == expected for k, expected in (('comp', 8), ('pass', 0), ('fail', 0), ('zFail', 0))), ('Nondefault face stencil', side, s)
    output.append('}')
    if state['fogMode'] == 0: output.append('Fog { Mode Off }')
    else: assert state['fogMode'] == -1
    assert not state['lighting']
    return output

def property_text(p):
    attributes = list(p['m_Attributes'])
    # The misspelling is an inert native inspector annotation, not a render state.
    # Emitting a nonexistent custom drawer would create an unrelated import warning.
    attributes = [a for a in attributes if a != 'HideInInspecor']
    flag_attributes = {1: 'HideInInspector', 2: 'PerRendererData', 4: 'NoScaleOffset', 8: 'Normal', 16: 'HDR', 32: 'Gamma', 64: 'NonModifiableTextureData', 128: 'MainTexture', 256: 'MainColor'}
    for mask, name in flag_attributes.items():
        if p['m_Flags'] & mask and name not in attributes: attributes.insert(0, name)
    assert p['m_Flags'] & ~sum(flag_attributes) == 0
    values = [p['m_DefValue[' + str(i) + ']'] for i in range(4)]
    kind = p['m_Type']
    if kind in (0, 1): typ = 'Color' if kind == 0 else 'Vector'; default = '(' + ', '.join(number(v) for v in values) + ')'
    elif kind in (2, 3): typ = 'Float' if kind == 2 else 'Range(' + number(values[1]) + ', ' + number(values[2]) + ')'; default = number(values[0])
    elif kind == 4:
        assert p['m_DefTexture']['m_TexDim'] == 2
        typ = '2D'; default = json.dumps(p['m_DefTexture']['m_DefaultName']) + ' {}'
    else: raise RuntimeError(('Unsupported property type', p))
    return ''.join('[' + attr + '] ' for attr in attributes) + p['m_Name'] + ' (' + json.dumps(p['m_Description'], ensure_ascii=False) + ', ' + typ + ') = ' + default

COMMON_HLSL = '''// Shared transport only; stage/prop shading is in the distinct family source files.
// Native DXBC shader model 4.0, October bundle SHA256
// 7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3.
#ifndef UMAVIEWER_LIVE_STAGE_SOURCE_COMMON_INCLUDED
#define UMAVIEWER_LIVE_STAGE_SOURCE_COMMON_INCLUDED
// Do not include Core.hlsl: its SAMPLE_TEXTURE2D_BIAS macro adds _GlobalMipBias
// a second time. Direct .Sample/.SampleBias calls below preserve each DXBC operand.
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/UnityInput.hlsl"

// Native registers may pack two semantic fields in one register. Transport them by
// semantic, not register number; repacking is undone before the fragment instructions.
struct LiveStageVaryings
{
    float4 positionCS : SV_POSITION;
    float4 texcoord0 : TEXCOORD0;
    float4 texcoord1 : TEXCOORD1;
    float4 texcoord2 : TEXCOORD2;
    float4 texcoord3 : TEXCOORD3;
    float4 texcoord4 : TEXCOORD4;
    float4 texcoord5 : TEXCOORD5;
    float4 texcoord6 : TEXCOORD6;
    float4 texcoord7 : TEXCOORD7;
    float4 texcoord8 : TEXCOORD8;
    float4 texcoord9 : TEXCOORD9;
    float4 texcoord10 : TEXCOORD10;
    float4 color0 : COLOR0;
};

uint4 LiveStageSelect(uint4 condition, uint4 whenTrue, uint4 whenFalse)
{
    uint4 mask = uint4(condition != 0u) * 0xffffffffu;
    return (whenTrue & mask) | (whenFalse & ~mask);
}
#endif
'''

def field_declaration(desc):
    name = desc['name']; typ = 'float4x4' if desc['matrix'] else ('int' if desc['kind'] == 1 else 'float') + (str(desc['dim']) if desc['dim'] > 1 else '')
    return typ + ' ' + name + ('[' + str(desc['array']) + ']' if desc['array'] else '') + ';'

def select_program(cases, stage):
    # Select each stage independently. Fragment mask keywords must never select a
    # different vertex program merely because that vertex stage did not use the mask.
    keyword_union = sorted({k for kws, _ in cases for k in kws})
    output = []
    if not keyword_union:
        assert len({program for _, program in cases}) == 1
        return ['#define LIVE_STAGE_' + stage.upper() + '_PROGRAM ' + str(cases[0][1])]
    mapping = dict(cases); assert len(mapping) == len(cases)
    constrained = sorted({k for k in keyword_union if k != '_ADDITIONAL_LIGHT_SHADOWS'})
    if '_ADDITIONAL_LIGHT_SHADOWS' in keyword_union:
        assert '_ADDITIONAL_LIGHTS' in keyword_union
        output += ['// Native strips additional-shadow-without-additional-light combinations.', '// Its shadow flag is inactive outside the additional-light branch.', '#if defined(_ADDITIONAL_LIGHT_SHADOWS) && defined(_ADDITIONAL_LIGHTS)', '#define LIVE_STAGE_ADDITIONAL_SHADOWS 1', '#endif']
    for i, (kws, program) in enumerate(sorted(cases, key=lambda c: (-len(c[0]), c[0]))):
        condition = []
        for k in keyword_union:
            macro = 'LIVE_STAGE_ADDITIONAL_SHADOWS' if k == '_ADDITIONAL_LIGHT_SHADOWS' else k
            condition.append(('defined(' if k in kws else '!defined(') + macro + ')')
        output += [('#if ' if i == 0 else '#elif ') + ' && '.join(condition), '#define LIVE_STAGE_' + stage.upper() + '_PROGRAM ' + str(program)]
    output += ['#else', '#error Native_stage_keyword_combination_has_no_source_program', '#endif']
    # Verify all physical combinations select the correct recorded native entry,
    # including the explicitly inactive stripped shadow flag.
    for bits in itertools.product((False, True), repeat=len(keyword_union)):
        active = {k for k, enabled in zip(keyword_union, bits) if enabled}
        if '_ADDITIONAL_LIGHTS' not in active: active.discard('_ADDITIONAL_LIGHT_SHADOWS')
        assert tuple(sorted(active)) in mapping, ('Uncovered keyword combination', stage, active, mapping)
    return output

def meta_text(extension):
    importer = 'ShaderImporter:\n  externalObjects: {}\n  defaultTextures: []\n  nonModifiableTextures: []\n' if extension == '.shader' else 'ShaderIncludeImporter:\n  externalObjects: {}\n'
    return 'fileFormatVersion: 2\nguid: ' + uuid.uuid4().hex + '\n' + importer + '  userData: \n  assetBundleName: \n  assetBundleVariant: \n'

parser = argparse.ArgumentParser()
parser.add_argument('manifest', type=pathlib.Path)
parser.add_argument('output', type=pathlib.Path)
parser.add_argument('work', type=pathlib.Path)
parser.add_argument('--only', default='')
args = parser.parse_args()
memory_guard()
assert args.manifest.stat().st_size <= 8 * 1024 * 1024
manifest = json.loads(args.manifest.read_text(encoding='utf-8')); assert manifest['sha256'] == BUNDLE_SHA and not manifest['missing']
args.output.mkdir(exist_ok=True)
ledger_path = args.work / 'source-ledger.json'
ledger = json.loads(ledger_path.read_text()) if ledger_path.exists() else {}
new_ledger = dict(ledger)

def write_owned(path, text):
    key = str(path.resolve()); encoded = text.encode('utf-8')
    if path.exists():
        assert key in ledger and sha_bytes(path.read_bytes()) == ledger[key], ('Refusing to overwrite unknown or concurrently edited file', path)
    path.write_bytes(encoded); new_ledger[key] = sha_bytes(encoded)
    ledger_path.write_text(json.dumps(new_ledger, indent=2), encoding='utf-8')

def write_asset(name, text):
    path = args.output / name; write_owned(path, text)
    meta = path.with_suffix(path.suffix + '.meta')
    if not meta.exists(): write_owned(meta, meta_text(path.suffix))
    else: assert str(meta.resolve()) in new_ledger, ('Existing foreign meta', meta)

write_asset('LiveStageSourceCommon.hlsl', COMMON_HLSL)
summary = {'bundleSha256': BUNDLE_SHA, 'familyCount': 0, 'passCount': 0, 'stageVariantCount': 0, 'sourcePrograms': 0, 'shaders': [], 'opcodes': collections.Counter()}
for record in sorted(manifest['shaders'], key=lambda s: s['name']):
    if args.only and args.only not in record['name']: continue
    memory_guard()
    folder = pathlib.Path(record['folder']); tree = json.loads((folder / 'tree.json').read_text(encoding='utf-8')); form = tree['m_ParsedForm']; native = record['name']; assert form['m_Name'] == native
    assert len(form['m_SubShaders']) == 1 and not form['m_FallbackName'] and not form['m_Dependencies'] and not tree['m_Dependencies'] and not tree['m_NonModifiableTextures']
    filename = native.replace('/', '__'); programs = {p['index']: p for p in record['programs']}; functions = []; seen = {}; all_fields = {}; all_textures = set(); all_samplers = set(); all_comparison_samplers = set(); pass_records = []; provenance = []; all_locations = collections.defaultdict(set)
    ss = form['m_SubShaders'][0]; shader_passes = []
    for pass_index, ps in enumerate(ss['m_Passes']):
        assert ps['m_Type'] == 0 and ps['m_ProgramMask'] == 6 and not ps['m_UseName']
        for other in ('progGeometry', 'progHull', 'progDomain', 'progRayTracing'):
            if other in ps: assert not entries(ps[other])
        stage_cases = {}; stage_details = {}
        for stage, key, expected_type in (('vertex', 'progVertex', 15), ('fragment', 'progFragment', 17)):
            cases = []; details = []
            for entry, param_index in entries(ps[key]):
                assert entry['m_GpuProgramType'] == expected_type
                kw = tuple(sorted(form['m_KeywordNames'][k] for k in entry['m_KeywordIndices']))
                assert not set(kw) & DECLARED_ONLY_KEYWORDS
                index = entry['m_BlobIndex']; program = programs[index]; assert program['type'] == expected_type
                bindings = Bindings(ps, ps[key], param_index, folder)
                fingerprint = (stage, program['sha256'], bindings.fingerprint())
                if fingerprint in seen: func_id = seen[fingerprint]
                else:
                    func_id = len(functions); tr = Translator(pathlib.Path(program['asm']).read_text(encoding='utf-8'), bindings, stage); code = tr.emit()
                    for name, desc in bindings.fields.items():
                        if name in all_fields: assert all_fields[name] == desc, ('Conflicting per-family uniform declaration', native, name, all_fields[name], desc)
                        all_fields[name] = desc
                        for offset in bindings.locations[name]: all_locations[name].add((desc['buffer'], offset))
                    # Declarations cover all native binding lanes, including the fields
                    # in partial shared parameter buffers used by another variant.
                    all_textures.update(bindings.textures.values()); all_samplers.update(bindings.samplers.values()); all_comparison_samplers.update(tr.comparison_samplers)
                    functions.append({'stage': stage, 'id': func_id, 'sha256': program['sha256'], 'blob': index, 'parameters': param_index, 'code': code, 'fields': sorted(tr.used_fields), 'textures': sorted(tr.used_textures), 'samplers': sorted(tr.used_samplers), 'comparisonSamplers': sorted(tr.comparison_samplers), 'dynamicReads': tr.dynamic_reads, 'lanes': sorted(tr.used_lanes), 'opcodes': dict(tr.op_counts)})
                    summary['opcodes'].update(tr.op_counts); seen[fingerprint] = func_id
                cases.append((kw, func_id)); detail = {'keywords': list(kw), 'blob': index, 'parameterBlob': param_index, 'sha256': program['sha256'], 'sourceProgram': func_id, 'requirements': entry['m_ShaderRequirements']}; details.append(detail)
                provenance.append({'pass': pass_index, 'stage': stage, **detail})
            assert cases, (native, pass_index, stage)
            stage_cases[stage] = cases; stage_details[stage] = details
        pass_record = {'index': pass_index, 'name': ps['m_State']['m_Name'], 'state': ps['m_State'], 'vertex': stage_details['vertex'], 'fragment': stage_details['fragment']}
        pass_records.append(pass_record); shader_passes.append((ps, stage_cases))
    header = '// Native source: ' + native + '\n// Asset path: ' + record['assetPath'] + '\n// Native pathID: ' + str(record['pathId']) + '\n// October shader_dec.bundle SHA256: ' + BUNDLE_SHA + '\n// Exact source arithmetic, semantic transport, native properties/pass states and keyword programs.\n// No native asset bundle, compiled subprogram or borrowed pass is used at runtime.\n'
    declarations = [header, '#include "LiveStageSourceCommon.hlsl"', '// UnityPerMaterial is stable across every pass and variant of this source shader.', 'CBUFFER_START(UnityPerMaterial)']
    for name, desc in sorted(all_fields.items()):
        if desc['buffer'] == 'UnityPerMaterial':
            declarations.append('// Native byte offsets: ' + ', '.join(str(o) for _, o in sorted(all_locations[name])))
            declarations.append(field_declaration(desc))
    declarations += ['CBUFFER_END', '// Engine per-draw/view uniforms retain their built-in Unity names and matrix layout.']
    for name, desc in sorted(all_fields.items()):
        if desc['buffer'] != 'UnityPerMaterial' and name not in BUILTINS:
            assert desc['buffer'] in ('$Globals', 'MainLightShadows', 'AdditionalLightShadows', 'AdditionalLights'), (native, name, desc)
            declarations.append('// Native ' + desc['buffer'] + ' byte offsets: ' + ', '.join(str(o) for _, o in sorted(all_locations[name])))
            declarations.append(field_declaration(desc))
    declarations += ['Texture2D<float4> ' + name + ';' for name in sorted(all_textures)]
    declarations += [('SamplerComparisonState' if name in all_comparison_samplers else 'SamplerState') + ' sampler' + name + ';' for name in sorted(all_samplers)]
    for function in functions:
        declarations += ['', '#if LIVE_STAGE_' + function['stage'].upper() + '_PROGRAM == ' + str(function['id']), '// Native ' + function['stage'] + ' blob ' + str(function['blob']) + ', parameter blob ' + str(function['parameters']) + ', DXBC SHA256 ' + function['sha256'], function['code'], '#endif']
    hlsl = '\n'.join(declarations) + '\n'
    source = [header, 'Shader ' + json.dumps(SOURCE_PREFIX + native), '{', '    Properties', '    {']
    for p in form['m_PropInfo']['m_Props']: source.append('        ' + property_text(p))
    source += ['    }', '    SubShader', '    {', '        ' + tags(ss['m_Tags']), '        LOD ' + str(ss['m_LOD'])]
    for pass_index, (ps, stage_cases) in enumerate(shader_passes):
        state = ps['m_State']; source += ['', '        // Native pass ' + str(pass_index) + ', gpuProgramID ' + str(state['gpuProgramID']) + '.', '        Pass', '        {']
        if state['m_Name']: source.append('            Name ' + json.dumps(state['m_Name']))
        source += ['            ' + line for line in pass_state(state)]
        source += ['            HLSLPROGRAM', '            #pragma target 4.0', '            #pragma editor_sync_compilation', '            #pragma vertex LiveStageVertex', '            #pragma fragment LiveStageFragment']
        vertex_keys = {k for kws, _ in stage_cases['vertex'] for k in kws}; fragment_keys = {k for kws, _ in stage_cases['fragment'] for k in kws}
        for key in sorted(vertex_keys | fragment_keys):
            suffix = '' if key in vertex_keys and key in fragment_keys else '_vertex' if key in vertex_keys else '_fragment'
            source.append('            #pragma multi_compile' + suffix + ' _ ' + key)
        for stage in ('vertex', 'fragment'):
            source += ['            ' + line for line in select_program(stage_cases[stage], stage)]
        source += ['            #include "' + filename + '.hlsl"', '            ENDHLSL', '        }']
    source += ['    }', '    Fallback Off', '}']
    write_asset(filename + '.shader', '\n'.join(source) + '\n'); write_asset(filename + '.hlsl', hlsl)
    item = {'name': native, 'resource': RESOURCE_PREFIX + filename, 'sourceShaderName': SOURCE_PREFIX + native, 'pathId': record['pathId'], 'nativeAssetPath': record['assetPath'], 'passCount': len(shader_passes), 'sourceProgramCount': len(functions), 'declaredOnlyKeywords': sorted(set(form['m_KeywordNames']) & DECLARED_ONLY_KEYWORDS), 'properties': form['m_PropInfo']['m_Props'], 'passes': pass_records, 'programs': [{k: v for k, v in f.items() if k != 'code'} for f in functions], 'uniforms': all_fields, 'provenance': provenance}
    (args.work / (filename + '.port.json')).write_text(json.dumps(item, indent=2), encoding='utf-8')
    summary['shaders'].append(item); summary['familyCount'] += 1; summary['passCount'] += len(shader_passes); summary['stageVariantCount'] += len(provenance); summary['sourcePrograms'] += len(functions)
    print(native, 'passes', len(shader_passes), 'stage variants', len(provenance), 'source programs', len(functions), 'source lines', len(hlsl.splitlines()), flush=True)
(args.work / 'source-manifest.json').write_text(json.dumps(summary, indent=2), encoding='utf-8')
print('SOURCE EMITTED', {k: v for k, v in summary.items() if k not in ('shaders', 'opcodes')}, 'opcode coverage', dict(summary['opcodes']), flush=True)
