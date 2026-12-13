"""Inspect standalone export metadata without opening game bundles or following resource URIs.
Usage: python -I -B tools/offline_model_inventory.py EXPORT_ROOT NEW_OUTPUT.json
"""
from collections import Counter
import json
import os
from pathlib import Path
import re
import stat
import sys

KINDS = {'.fbx', '.glb', '.gltf', '.vrm', '.prefab', '.pmx', '.blend'}
SKIP = {'.git', '.venv', 'venv', 'node_modules', 'cache', 'decoded_cache', '__pycache__'}
LIMIT = 8 * 1024 * 1024


def linked(path):
    return path.is_symlink() or bool(getattr(path.lstat(), 'st_file_attributes', 0) & stat.FILE_ATTRIBUTE_REPARSE_POINT)


def inspect_fbx(path, row):
    with path.open('rb') as stream:
        header = stream.read(64)
        row['binary_fbx_header'] = header.startswith(b'Kaydara FBX Binary')
        if row['binary_fbx_header'] or row['bytes'] > LIMIT or not header.lstrip().startswith(b'; FBX'):
            return
        data = header + stream.read(LIMIT - len(header))
    # Bounded ASCII declaration scan only. Never infer weights from a mesh name.
    arrays = [int(n) for n in re.findall(rb'(?m)^[ \t]*Vertices:[ \t]*\*(\d+)', data)]
    if not arrays:
        return  # Older FBX syntax may not use counted arrays.
    skins = len(re.findall(rb'(?mi)^[ \t]*Deformer:[^\r\n]*,[ \t]*"Skin"', data))
    row.update(evidence='ASCII FBX declarations only', vertex_scalar_counts=arrays,
               skin_declarations=skins, inspection='review')
    if not any(arrays):
        row['issues'].append('all_vertex_arrays_empty')
    elif 0 in arrays:
        row['issues'].append('some_vertex_arrays_empty')
    if not skins:
        row['issues'].append('no_skin_declaration')


def valid_index(value, items):
    return type(value) is int and 0 <= value < len(items)


def inspect_gltf(path, row):
    data = json.loads(path.read_text('utf-8-sig'))
    if not isinstance(data, dict):
        raise ValueError('Expected glTF object')
    for key in ('nodes', 'meshes', 'skins', 'materials', 'textures', 'animations', 'accessors', 'scenes'):
        items = data.get(key, [])
        if not isinstance(items, list) or not all(isinstance(i, dict) for i in items):
            raise ValueError('Expected an array of glTF objects')
        row[key] = len(items)
    nodes, meshes, skins, accessors = (data.get(k, []) for k in ('nodes', 'meshes', 'skins', 'accessors'))
    issues = set()
    parents = Counter()
    for node in nodes:
        children = node.get('children', [])
        if not isinstance(children, list) or any(not valid_index(i, nodes) for i in children):
            raise ValueError('Invalid glTF child reference')
        parents.update(children)
    if any(count > 1 for count in parents.values()):
        issues.add('multiple_parent_references')
    scenes = data.get('scenes', [])
    if 'scene' in data and not valid_index(data['scene'], scenes):
        raise ValueError('Invalid default scene')
    # With no default scene, inspect all scene roots, not an arbitrary first scene.
    chosen = [scenes[data['scene']]] if 'scene' in data else scenes
    pending = [i for scene in chosen for i in scene.get('nodes', [])]
    if not scenes:
        pending = [i for i in range(len(nodes)) if i not in parents]
    visited = set()
    while pending:
        i = pending.pop()
        if not valid_index(i, nodes):
            raise ValueError('Invalid glTF scene root')
        if i not in visited:
            visited.add(i)
            pending.extend(nodes[i].get('children', []))
    weighted = Counter()
    for i, mesh in enumerate(meshes):
        for primitive in mesh.get('primitives', []):
            attrs = primitive.get('attributes', {})
            if not isinstance(attrs, dict):
                raise ValueError('Invalid glTF attributes')
            if not {'POSITION', 'JOINTS_0', 'WEIGHTS_0'} <= attrs.keys():
                continue
            refs = [attrs[k] for k in ('POSITION', 'JOINTS_0', 'WEIGHTS_0')]
            if not all(valid_index(ref, accessors) for ref in refs):
                issues.add('invalid_attribute_accessor')
                continue
            counts = [accessors[ref].get('count') for ref in refs]
            if not all(type(n) is int and n > 0 for n in counts) or len(set(counts)) != 1:
                issues.add('empty_or_mismatched_skin_attributes')
                continue
            weighted[i] += 1
    mesh_nodes = [nodes[i] for i in sorted(visited) if 'mesh' in nodes[i]]
    if not mesh_nodes:
        issues.add('no_reachable_mesh_node')
    skinned = 0
    for node in mesh_nodes:
        mesh = node['mesh']
        if not valid_index(mesh, meshes):
            issues.add('invalid_mesh_reference')
            continue
        if 'skin' not in node:
            continue  # A rigid accessory is allowed alongside a weighted performer.
        skin = node['skin']
        if not valid_index(skin, skins):
            issues.add('invalid_skin_reference')
            continue
        joints = skins[skin].get('joints', [])
        if not isinstance(joints, list) or not joints or not all(valid_index(j, nodes) for j in joints):
            issues.add('invalid_skin_joints')
            continue
        if weighted[mesh]:
            skinned += 1
    if not skinned:
        issues.add('no_reachable_weighted_skin')
    row.update(evidence='glTF JSON references only; buffers and texture files not read',
               inspection='review', mesh_names=[str(m.get('name', ''))[:90] for m in meshes[:32]],
               weighted_primitives=sum(weighted.values()), reachable_mesh_nodes=len(mesh_nodes),
               reachable_weighted_skins=skinned, issues=sorted(issues))


def describe(path, root):
    size = path.stat().st_size
    row = {'path': path.relative_to(root).as_posix(), 'bytes': size, 'format': path.suffix.lower().lstrip('.'),
           'evidence': 'filename/size only', 'inspection': 'not_inspected', 'issues': []}
    if not size:
        row['issues'].append('empty_file')
    elif row['format'] == 'fbx':
        inspect_fbx(path, row)
    elif row['format'] == 'gltf' and size <= LIMIT:
        inspect_gltf(path, row)
    if row['issues']:
        row['inspection'] = 'issues_found'
    return row


def inventory(root):
    if not root.is_dir() or linked(root):
        raise ValueError('Expected a non-link export directory')
    root = root.resolve()
    rows, errors = [], []

    def fail(exc):
        errors.append(type(exc).__name__)

    for directory, folders, files in os.walk(root, topdown=True, followlinks=False, onerror=fail):
        parent = Path(directory)
        folders[:] = sorted(x for x in folders if x.lower() not in SKIP and not linked(parent / x))
        for name in sorted(files):
            path = parent / name
            if path.suffix.lower() not in KINDS:
                continue
            try:
                if linked(path) or not path.is_file() or not path.resolve().is_relative_to(root):
                    continue
                rows.append(describe(path, root))
            except (ValueError, OSError, TypeError, AttributeError, RecursionError) as exc:
                errors.append([path.relative_to(root).as_posix(), type(exc).__name__])
    return {'root_name': root.name, 'excluded_dirs': sorted(SKIP), 'models': rows, 'errors': errors,
            'scope': 'Standalone export metadata only. Review is not proof of identity, complete geometry, or playback.'}


if __name__ == '__main__':
    if len(sys.argv) != 3:
        raise SystemExit(__doc__)
    src, out = map(Path, sys.argv[1:])
    if out.resolve().is_relative_to(src.resolve()):
        raise SystemExit('Output must be outside the input root')
    info = inventory(src)
    with out.open('x', encoding='utf-8') as stream:
        json.dump(info, stream, indent=2, ensure_ascii=False)
    print(len(info['models']), 'models;', len(info['errors']), 'errors;',
          dict(Counter(row['inspection'] for row in info['models'])))
