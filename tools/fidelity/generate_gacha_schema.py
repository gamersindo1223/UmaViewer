"""Generate data-only Unity schemas from the installed gacha bundle type trees."""
import hashlib
import json
import keyword
import re
import uuid
from collections import OrderedDict
from pathlib import Path

import UnityPy

ROOT = Path('D:/coding-essentials/project/UmaViewer')
EVIDENCE = Path('D:/il2cppdumper/_dump_oct/perframe/gacha_nov04_s5qgwl4i')
DEST = ROOT / 'Assets/Scripts/umamusume/Gallop/CutIn/Cutt'
BASE_TYPES = {'int': 'int', 'unsigned int': 'uint', 'SInt64': 'long', 'UInt64': 'ulong',
              'UInt8': 'bool', 'float': 'float', 'double': 'double', 'string': 'string',
              'Vector3f': 'Vector3', 'Vector2f': 'Vector2', 'Vector4f': 'Vector4',
              'Quaternionf': 'Quaternion', 'ColorRGBA': 'Color', 'AnimationCurve': 'AnimationCurve'}
POINTER_TYPES = {'GameObject', 'Transform', 'AnimationClip', 'Texture2D', 'Material', 'Texture',
                 'CutInTimelineData', 'CutInTimelineWorkSheet'}
def name(value):
    return re.sub(r'[^A-Za-z0-9_]', '', value.replace('`1', ''))

classes = OrderedDict()
roots = {}
unknown_pointers = set()

def array_node(node):
    children = node.m_Children
    return children[0] if len(children) == 1 and children[0].m_Type == 'Array' else None

def resolve(node):
    t = node.m_Type
    if t in BASE_TYPES:
        return BASE_TYPES[t]
    if t.startswith('PPtr<'):
        target = t[5:-1].lstrip('$')
        if target in POINTER_TYPES:
            return target
        if target == 'DrivenKeyAnimation':
            return 'UnityEngine.Object'
        if target == 'FacialAdditiveMotionAsset':
            return 'Gallop.FacialAdditiveMotionAsset'
        unknown_pointers.add(target)
        return 'UnityEngine.Object'
    arr = array_node(node)
    if arr is not None:
        return 'List<' + resolve(arr.m_Children[1]) + '>'
    if t == 'ManagedReferencesRegistry':
        return None
    if not node.m_Children:
        raise ValueError(f'Unsupported leaf {t} {node.m_Name}')
    cls = name(t)
    fields = [(c.m_Name, resolve(c)) for c in node.m_Children if c.m_Type != 'ManagedReferencesRegistry']
    if cls in classes and classes[cls] != fields:
        # Native nested classes reuse short names (e.g. two CollisionInfo layouts).
        signature = json.dumps(fields, separators=(',', ':')).encode('utf-8')
        cls += '_' + hashlib.sha256(signature).hexdigest()[:8]
    if cls in classes and classes[cls] != fields:
        raise ValueError(f'Inconsistent field type {cls}')
    classes.setdefault(cls, fields)
    return cls

provenance = []
for path in sorted((EVIDENCE/'assets').glob('*/source.bundle')):
    env = UnityPy.load(str(path))
    scripts = {o.path_id: o.read_typetree() for o in env.objects if o.type.name == 'MonoScript'}
    for obj in env.objects:
        if obj.type.name != 'MonoBehaviour':
            continue
        tree = obj.read_typetree()
        script = scripts.get(tree['m_Script']['m_PathID'])
        if script is None:
            raise ValueError('Script metadata not local')
        classname = script['m_ClassName']
        fields = [(c.m_Name, resolve(c)) for c in obj.serialized_type.node.m_Children
                  if not c.m_Name.startswith('m_') and c.m_Type != 'ManagedReferencesRegistry']
        prior = roots.get(classname)
        if prior is not None and prior != fields:
            raise ValueError(f'Root layout differs {classname}')
        roots[classname] = fields
    provenance.append({'bundle': path.parent.name, 'sha256': hashlib.sha256(path.read_bytes()).hexdigest()})

# Share native key shape for typed timeline lookup without runtime reflection.
keybase = [('_frame', 'int'), ('_attribute', 'int')]
for cls, fields in classes.items():
    if fields[:2] == keybase:
        classes[cls] = fields[2:]
        roots.setdefault('__key_classes', []).append(cls)
keys = set(roots.pop('__key_classes', []))

def emit_fields(fields):
    result = []
    for field, ty in fields:
        if ty is None:
            continue
        escaped = '@' + field if field in ('event', 'base', 'new', 'params') else field
        initializer = ' = new ' + ty + '()' if ty.startswith('List<') else ''
        result.append(f'        public {ty} {escaped}{initializer};')
    return result

DEST.mkdir(parents=True, exist_ok=True)
header = '''using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.CutIn.Cutt
{
'''
body = [header, '    // Data only: field layouts read from installed gac_chr_* and crd100101/crd100701 bundles.',
        '    // tools/fidelity/generate_gacha_schema.py records input hashes; no authored values are baked here.',
        '    [Serializable]', '    public class CutInTimelineKey', '    {',
        '        public int _frame;', '        public int _attribute;', '    }', '']
for cls, fields in classes.items():
    body += ['    [Serializable]', '    public class ' + cls + (' : CutInTimelineKey' if cls in keys else ''), '    {']
    body += emit_fields(fields)
    body += ['    }', '']
body += ['}', '']
outputs = {'CutInSerializedData.cs': '\n'.join(body)}
for cls, fields in roots.items():
    parent = 'MonoBehaviour' if cls == 'CutInTimelineController' else 'ScriptableObject'
    outputs[cls + '.cs'] = header + '    // Serialized data carrier; playback is owned by GachaReplaySession.\n' + f'    public sealed class {cls} : {parent}\n    {{\n' + '\n'.join(emit_fields(fields)) + '\n    }\n}\n'
for filename, text in outputs.items():
    target = DEST / filename
    with target.open('x', encoding='utf-8', newline='\n') as stream:
        stream.write(text)
    target.with_suffix(target.suffix + '.meta').open('x', encoding='utf-8').write(
        'fileFormatVersion: 2\nguid: ' + uuid.uuid4().hex + '\nMonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
for folder in (DEST.parent, DEST):
    meta = folder.with_suffix('.meta')
    if not meta.exists():
        meta.open('x', encoding='utf-8').write('fileFormatVersion: 2\nguid: ' + uuid.uuid4().hex + '\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
(EVIDENCE/'schema-provenance.json').open('x', encoding='utf-8').write(json.dumps({'inputs': provenance, 'inlineTypes': len(classes),
    'rootTypes': list(roots), 'opaqueObjectReferences': sorted(unknown_pointers), 'files': list(outputs)}, indent=2))
print(json.dumps({'inlineTypes': len(classes), 'files': list(outputs), 'opaqueObjectReferences': sorted(unknown_pointers)}, indent=2))
