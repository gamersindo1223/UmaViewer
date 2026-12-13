"""Metadata-only fixtures for the standalone model inventory. Never load Unity or external assets."""
import importlib.util
import json
from pathlib import Path
import unittest
from unittest.mock import patch


TOOL = Path(__file__).resolve().parents[1] / 'tools/offline_model_inventory.py'
spec = importlib.util.spec_from_file_location('offline_model_inventory', TOOL)
models = importlib.util.module_from_spec(spec)
spec.loader.exec_module(models)


def rig():
    return {
        'asset': {'version': '2.0'}, 'scene': 0, 'scenes': [{'nodes': [0]}],
        'nodes': [{'children': [1, 2]}, {'mesh': 0, 'skin': 0}, {'name': 'Hip'}],
        'meshes': [{'primitives': [{'attributes': {'POSITION': 0, 'JOINTS_0': 1, 'WEIGHTS_0': 2}}]}],
        'skins': [{'joints': [2]}], 'accessors': [{'count': 3} for _ in range(3)],
        'buffers': [{'uri': 'do-not-open.bin'}],
    }


class InventoryTests(unittest.TestCase):
    def inspect(self, payload, suffix='.gltf'):
        from io import BytesIO, StringIO
        from types import SimpleNamespace
        path = Path('fixtures') / ('mesh' + suffix)
        data = payload if isinstance(payload, bytes) else json.dumps(payload).encode()
        stream = BytesIO(data) if suffix == '.fbx' else StringIO(data.decode('utf-8-sig'))
        with patch.object(Path, 'stat', return_value=SimpleNamespace(st_size=len(data))), \
             patch.object(Path, 'open', autospec=True, return_value=stream) as opened:
            result = models.describe(path, path.parent)
            opened.assert_called_once()
            args, kwargs = opened.call_args
            self.assertEqual(args[0], path)
            mode = args[1] if len(args) > 1 else kwargs.get('mode', 'r')
            self.assertEqual(mode, 'rb' if suffix == '.fbx' else 'r')
            return result

    def test_reachable_weighted_mesh_requires_review_not_approval(self):
        row = self.inspect(rig())
        self.assertEqual((row['inspection'], row['reachable_weighted_skins'], row['issues']), ('review', 1, []))

    def test_weights_on_unreferenced_mesh_do_not_count_as_a_performer(self):
        data = rig()
        data['nodes'][0]['children'] = [2]
        data['scenes'].append({'nodes': [1]})
        row = self.inspect(data)
        self.assertEqual(row['weighted_primitives'], 1)
        self.assertEqual(row['reachable_weighted_skins'], 0)
        self.assertIn('no_reachable_mesh_node', row['issues'])

    def test_rigid_accessory_does_not_disqualify_weighted_model(self):
        data = rig()
        data['nodes'].append({'mesh': 1})
        data['nodes'][0]['children'].append(3)
        data['meshes'].append({'primitives': [{'attributes': {'POSITION': 0}}]})
        self.assertEqual(self.inspect(data)['issues'], [])

    def test_accessor_and_joint_reference_errors(self):
        for value in [-1, 5, False, {'count': 3}]:
            with self.subTest(value=value):
                data = rig()
                data['meshes'][0]['primitives'][0]['attributes']['POSITION'] = value
                self.assertIn('invalid_attribute_accessor', self.inspect(data)['issues'])
                data = rig()
                data['skins'][0]['joints'] = [value]
                self.assertIn('invalid_skin_joints', self.inspect(data)['issues'])

    def test_empty_or_inconsistent_accessors(self):
        for count in [0, 2, None, 3.0]:
            data = rig()
            data['accessors'][2]['count'] = count
            self.assertIn('empty_or_mismatched_skin_attributes', self.inspect(data)['issues'])

    def test_multiple_parents_and_broken_child(self):
        data = rig()
        data['nodes'][1]['children'] = [2]
        self.assertIn('multiple_parent_references', self.inspect(data)['issues'])
        data['nodes'][1]['children'] = [-1]
        with self.assertRaises(ValueError):
            self.inspect(data)

    def test_bad_mesh_or_skin_does_not_count_as_weighted(self):
        for key in ['mesh', 'skin']:
            data = rig()
            data['nodes'][1][key] = 1
            row = self.inspect(data)
            self.assertIn('invalid_' + key + '_reference', row['issues'])
            self.assertIn('no_reachable_weighted_skin', row['issues'])

    def test_ascii_fbx_empty_geometry_and_no_skin(self):
        empty = b'; FBX 7.4.0 project file\r\n\tVertices: *0 {\r\n}\r\n'
        row = self.inspect(empty, '.fbx')
        self.assertEqual(row['inspection'], 'issues_found')
        self.assertEqual(row['issues'], ['all_vertex_arrays_empty', 'no_skin_declaration'])
        row = self.inspect(empty + b'  Vertices: *9 {\n}\n Deformer: 5, "Deformer::Skin", "Skin" {\n', '.fbx')
        self.assertEqual(row['issues'], ['some_vertex_arrays_empty'])
        self.assertEqual(row['vertex_scalar_counts'], [0, 9])

    def test_binary_or_uncounted_fbx_is_not_an_empty_export(self):
        for raw in [b'Kaydara FBX Binary  \x00\x1a\x00', b'; FBX 6.1.0 project file\nVertices: 1,2,3']:
            row = self.inspect(raw, '.fbx')
            self.assertEqual(row['inspection'], 'not_inspected')
            self.assertEqual(row['issues'], [])


if __name__ == '__main__':
    unittest.main()
