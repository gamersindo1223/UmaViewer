import copy
import importlib.util
import json
from pathlib import Path
import tempfile
from types import SimpleNamespace
from unittest import mock
import unittest

ROOT = Path(__file__).resolve().parents[1]
spec = importlib.util.spec_from_file_location('live_catalog_regression', ROOT / 'tools/fidelity/live_catalog_regression.py')
reg = importlib.util.module_from_spec(spec)
spec.loader.exec_module(reg)


def case():
    return {'id': 'case1', 'music_id': 1004, 'stage': '10112', 'sheet': {'name': 'sheet'}}


def frames():
    base = {'schema': reg.SCHEMA, 'music_id': 1004, 'stage': '10112', 'sheet': 'sheet', 'duration': 1,
            'audio_time': 0, 'errors': [], 'insets': [], 'uv': [],
            'cameras': [{'position': [0, 1, 2], 'rotation': [0, 0, 0, 1], 'fov': 50}]}
    return [{**copy.deepcopy(base), 'sequence': i, 'unity_frame': 20+i, 'time': i/10, 'timeline_time': i/10} for i in range(11)]


def clean_console():
    return {'schema': reg.SCHEMA, 'scope': 'guard-arm-through-cleanup', 'complete': True,
            'errors': 0, 'warnings': 0, 'messages': 0}


class LiveCatalogRegressionTests(unittest.TestCase):
    def validate(self, rows=None, terminal=None, cleanup=None, diagnostics=None):
        return reg.validate_observations(case(), terminal or {'status': 'completed', 'duration': 1, 'frames': 11,
            'console_errors': 0, 'unsupported': []}, rows if rows is not None else frames(),
            cleanup if cleanup is not None else {'confirmed': True, 'nativeUnchanged': True},
            clean_console() if diagnostics is None else diagnostics)

    def test_full_attempt_diagnostics_are_required_and_warnings_fail(self):
        for diagnostics in ({}, {**clean_console(), 'complete': False},
                            {**clean_console(), 'scope': 'playback-only'},
                            {**clean_console(), 'warnings': 1}, {**clean_console(), 'errors': 1},
                            {**clean_console(), 'warnings': True}, {**clean_console(), 'errors': -1}):
            with self.subTest(diagnostics=diagnostics):
                self.assertEqual(self.validate(diagnostics=diagnostics)['status'], 'failed')
        terminal = {'status': 'completed', 'duration': 1, 'frames': 11, 'console_warnings': 1}
        self.assertEqual(self.validate(terminal=terminal)['status'], 'failed')

    def test_diagnostic_collector_spans_arm_and_cleanup_without_suppressing_logs(self):
        source = (ROOT/'tools/fidelity/live_catalog_console.cs.txt').read_text()
        self.assertIn('Application.logMessageReceived += log', source)
        self.assertIn('Application.logMessageReceived -= log', source)
        self.assertIn('guard-arm-through-cleanup', source)
        self.assertIn('console-attempt.jsonl', source)
        for forbidden in ('LogAssert', 'ignoreFailingMessages', 'logEnabled = false', 'ClearConsole'):
            self.assertNotIn(forbidden, source)

    def test_complete_behavior_is_not_pixel_equality(self):
        result = self.validate()
        self.assertEqual(result['status'], 'passed')
        self.assertFalse(result['official_pixel_equality'])

    def test_memory_requires_both_floors_and_real_integers(self):
        self.assertTrue(reg.enough_memory({'physical': reg.FLOOR, 'commit': reg.FLOOR}))
        for key in ('physical', 'commit'):
            self.assertFalse(reg.enough_memory({'physical': reg.FLOOR, 'commit': reg.FLOOR, key: reg.FLOOR-1}))
        self.assertFalse(reg.enough_memory({'physical': True, 'commit': reg.FLOOR}))

    def test_terminal_cleanup_and_empty_frames_fail_closed(self):
        self.assertEqual(self.validate(cleanup={})['status'], 'failed')
        self.assertEqual(self.validate(rows=[])['status'], 'failed')
        self.assertEqual(self.validate(terminal={'status': 'running', 'duration': 1, 'frames': 11})['status'], 'failed')
        self.assertEqual(self.validate(cleanup={'confirmed': True, 'nativeUnchanged': False})['status'], 'failed')

    def test_identity_cadence_finite_and_coverage_are_independent(self):
        mutations = [('music_id', 1001), ('stage', 'other'), ('sheet', 'wrong'), ('sequence', 90),
                     ('unity_frame', 400), ('time', float('nan')), ('timeline_time', .8), ('audio_time', float('inf'))]
        for key, value in mutations:
            with self.subTest(key=key):
                rows = frames(); rows[5][key] = value
                self.assertEqual(self.validate(rows)['status'], 'failed')
        self.assertEqual(self.validate(frames()[1:])['status'], 'failed')
        self.assertEqual(self.validate(frames()[:-2])['status'], 'failed')

    def test_missing_output_and_nonfinite_pose_fail(self):
        for cameras in ([], [{'position': [float('nan'),0,0], 'rotation': [0,0,0,1], 'fov': 50}],
                        [{'position': [0,0,0], 'rotation': [], 'fov': 50}],
                        [{'position': [0,0,0], 'rotation': [0,0,0,1], 'fov': 0}]):
            rows=frames(); rows[2]['cameras']=cameras
            self.assertEqual(self.validate(rows)['status'], 'failed')

    def test_all_mask_culling_and_source_targets_checked(self):
        good = {'active': True, 'enabled': True, 'target_valid': True, 'expected_cull': 123, 'culling_mask': 123,
                'mask': 1, 'line_thickness': -1, 'fade': .5}
        for key, value in [('enabled', False), ('target_valid', False), ('culling_mask', 0), ('line_thickness', .015), ('fade', float('nan'))]:
            rows=frames(); rows[5]['insets']=[{**good,key:value}]
            self.assertEqual(self.validate(rows)['status'], 'failed', key)
        rows=frames();rows[5]['insets']=[good]
        self.assertEqual(self.validate(rows)['status'], 'passed')

    def test_uv_publication_finite_and_errors_checked(self):
        light={'clock': 1, 'power': 2, 'speed_x': -.2, 'speed_y': 0, 'offset_x': 3.5, 'offset_y': 0, 'matches_expected': True}
        for key in ('clock', 'power', 'speed_x', 'speed_y', 'offset_x', 'offset_y'):
            rows=frames();rows[5]['uv']=[{**light,key:float('inf')}]
            self.assertEqual(self.validate(rows)['status'], 'failed')
        rows=frames();rows[5]['uv']=[{**light,'matches_expected':False}]
        self.assertIn('uv_publication_mismatch',self.validate(rows)['issues'])
        rows=frames();rows[5]['errors']=['binding missing']
        self.assertIn('frame_assertions',self.validate(rows)['issues'])

    def test_unsupported_is_never_counted_as_pass(self):
        terminal={'status':'completed','duration':1,'frames':11,'unsupported':['unbound native channel']}
        self.assertEqual(self.validate(terminal=terminal)['status'],'unsupported')
        terminal['console_errors']=1
        self.assertEqual(self.validate(terminal=terminal)['status'],'failed')

    def test_catalog_preserves_missing_official_and_disabled_variants(self):
        show={'music_id':1004,'master':{'live_member_number':18},'cohorts':['official_has_live','expanded_authored_settings'],
              'resource_record_ids':['root'],'settings_ids':['settings'],'dependency_issues':[]}
        catalog={'shows':[show, {**show,'music_id':1005,'settings_ids':[],'resource_record_ids':[]}],
                 'settings_documents':[{'id':'settings','rows':[{'type_name':'Bg','params':['10112']}]}],
                 'reachable_assets':[{'record_id':'root','availability':'local_unprobed'}]}
        sheet={'record_id':'root','serialized_file':'file','path_id':1,'name':'base','enabled':True,'phase':1,'variation':0,'duration':1}
        cases=reg.assemble_cases(catalog,[sheet,{**sheet,'path_id':2,'name':'variant','variation':3,'enabled':False}],[],[])
        self.assertEqual(len(cases),3)
        self.assertEqual(len({c['id'] for c in cases}),3)
        self.assertEqual([c['status'] for c in cases],['unrun','blocked','blocked'])
        self.assertIn('missing_settings',cases[-1]['blockers'])
        self.assertFalse(any(c['runtime_verified'] for c in cases))

    def test_native_roster_evidence_preserves_fixed_members_and_case_identity(self):
        roster_helper = reg.local_module('catalog_roster_fixture', 'live_roster_evidence.py')
        tables = {name: [] for name in roster_helper.TABLE_COLUMNS}
        tables['live_data'] = [{'music_id': 1004, 'live_member_number': 2, 'song_chara_type': 1}]
        tables['live_recommend_formation'] = [{'id': 1, 'music_id': 1004, 'position_id': 1,
            'chara_type': 1, 'chara_id': 1001, 'dress_id': 2, 'dress_color': 0,
            'second_dress_id': 0, 'second_dress_color': 0}]
        tables['live_fix_member_data'] = [{'id': 2, 'music_id': 1004, 'order': 2, 'chara_id': 9001,
            'dress_id1': 900101, 'dress_id2': -1, 'dress_color1': 0, 'dress_color2': 0}]
        show = {'music_id': 1004, 'master': {'live_member_number': 2}, 'cohorts': ['official_has_live'],
            'resource_record_ids': ['root'], 'settings_ids': ['settings'], 'dependency_issues': []}
        catalog = {'shows': [show], 'settings_documents': [{'id': 'settings', 'rows': [
            {'type_name': 'Bg', 'params': ['10112']},
            {'type_name': 'SheetVariationByPositionChara', 'params': ['1', '1002', '7']}]}],
            'reachable_assets': [{'record_id': 'root', 'availability': 'local_unprobed'}]}
        sheet = {'record_id': 'root', 'serialized_file': 'file', 'path_id': 1, 'name': 'base',
            'enabled': True, 'phase': 1, 'variation': 0, 'duration': 1, 'expected_actors': 6}
        evidence = {'schema': roster_helper.SCHEMA, 'tables': tables}
        cases = reg.assemble_cases(catalog, [sheet, {**sheet, 'path_id': 2, 'variation': 7}], [], [], evidence)
        self.assertEqual(len(cases), 2)
        self.assertEqual([m['chara_id'] for m in cases[0]['roster']], [1001, 9001])
        self.assertEqual(cases[0]['roster'][1]['second_dress_id'], -1)
        self.assertNotIn('worksheet_actor_count_mismatch', cases[0]['blockers'])
        self.assertIn('worksheet_variant_not_selected_by_explicit_context', cases[1]['blockers'])
        self.assertEqual(cases[1]['roster'][0]['chara_id'], 1001, 'No automatic performer substitution.')
        custom = dict(tables['live_recommend_formation'][0], chara_id=1002)
        changed = reg.assemble_cases(catalog, [sheet, {**sheet, 'path_id': 2, 'variation': 7}], [], [], evidence,
            {cases[1]['id']: {'kind': 'free_choice', 'policy': 'explicit diagnostic fixture',
                'initial_sheet_variation': 0, 'members': [custom]}})
        self.assertEqual([c['id'] for c in cases], [c['id'] for c in changed])
        self.assertNotIn('worksheet_variant_not_selected_by_explicit_context', changed[1]['blockers'])
        self.assertFalse(changed[1]['roster_evidence']['reference_cast_verified'])
        self.assertEqual(tables['live_recommend_formation'][0]['chara_id'], 1001)

    def test_variation_roster_uses_only_authored_selector_and_preserves_dress(self):
        rows=[{'position_id':1,'chara_id':1001,'chara_type':1,'dress_id':2}]
        settings={'rows':[{'type_name':'SheetVariationByPositionChara','params':['1','1080','8']}]}
        roster,issue=reg.variation_roster({},settings,{'variation':8},rows)
        self.assertIsNone(issue);self.assertEqual(roster[0]['chara_id'],1080);self.assertEqual(roster[0]['dress_id'],2)
        self.assertEqual(rows[0]['chara_id'],1001)
        roster,issue=reg.variation_roster({},settings,{'variation':9},rows)
        self.assertIsNone(roster);self.assertEqual(issue,'worksheet_variant_not_selected_by_authored_roster')
        self.assertEqual(reg.variation_roster({},settings,{'variation':0},[{**rows[0],'chara_type':2}])[1],'unsupported_mob_roster')

    def test_projection_cache_rejects_source_drift_and_never_accepts_failed_probes(self):
        sheet={'record_id':'a','serialized_file':'f','path_id':1}
        prior={'schema':reg.SCHEMA,'source_id':'same','probes':[
            {'record_id':'a','status':'parsed','errors':[],'source':{'sha256':'abc'}},
            {'record_id':'b','status':'memory_unrun'},
            {'record_id':'c','status':'parsed','errors':['broken'],'source':{'sha256':'abc'}}],
            'cases':[{'sheet':sheet},{'sheet':sheet},{'sheet':None}]}
        probes,sheets=reg.projection_cache(prior,'same')
        self.assertEqual(list(probes),['a']);self.assertEqual(sheets,[sheet])
        with self.assertRaises(ValueError):reg.projection_cache(prior,'changed')

    def test_projection_keeps_disabled_keys_and_native_camera_ids(self):
        tree={'m_Name':'sheet','SheetType':1,'SheetVariationId':7,'enableAtRuntime':False,'charaMotSeqList':[{},{}],
              'multiCameraPosKeys':[{'MultiCameraNo':3,'keys':{'_attribute':1,'thisList':[{'frame':5,'maskType':1,'cullingLayer':127}]}}],
              'uvScrollLightList':[{'name':'rain','keys':{'thisList':[{'frame':0}]}}]}
        result=reg.project_sheet(tree,'r','f',1)
        self.assertEqual(result['raw_key_count'],2)
        self.assertTrue(result['cameras'][0]['disabled'])
        self.assertEqual(result['cameras'][0]['source'],3)
        self.assertEqual(result['expected_actors'],2)
        self.assertEqual(result['uv_groups'][0]['name'],'rain')

    def test_checkpoint_append_preserves_history_and_truncation_rejected(self):
        with tempfile.TemporaryDirectory() as folder:
            out=Path(folder)
            reg.checkpoint(out,'a','running',attempt='first')
            reg.checkpoint(out,'a','memory_unrun')
            self.assertEqual(reg.read_checkpoint(out/'checkpoint.jsonl')['a']['status'],'memory_unrun')
            self.assertEqual(len((out/'checkpoint.jsonl').read_text().splitlines()),2)
            with (out/'checkpoint.jsonl').open('a') as stream:stream.write('{"case_id":')
            with self.assertRaises(ValueError):reg.read_checkpoint(out/'checkpoint.jsonl')

    def test_exclusive_outputs_and_nonfinite_json(self):
        with tempfile.TemporaryDirectory() as folder:
            path=Path(folder)/'evidence.json';reg.write(path,{'ok':True})
            with self.assertRaises(FileExistsError):reg.write(path,{})
            path.write_text('{"value":NaN}')
            with self.assertRaises(ValueError):reg.read(path)

    def test_data_only_startup_guard_is_explicit_and_restores_environment(self):
        template='const string root = "old";\nstring runId = "old";\n' + \
            'string previousAuditMarker = UnityEditor.SessionState.GetString(key, "");\n' + \
            'touched = true;\nTry("original config references", () => {});'
        normal=reg.prepare_guard(template,'C:/new','run',False)
        self.assertNotIn('startupEnvironment',normal)
        guarded=reg.prepare_guard(template,'C:/new','run',True)
        self.assertIn('"UMA_FIDELITY_DATA_ONLY_STARTUP"',guarded)
        self.assertIn('savedStartupEnvironment',guarded)
        self.assertIn('Environment.SetEnvironmentVariable(startupEnvironment, savedStartupEnvironment',guarded)
        with self.assertRaises(ValueError):reg.prepare_guard('incompatible','C:/new','run',True)

    def test_run_rejects_invalid_allocation_before_engine_access(self):
        args=SimpleNamespace(timeout=10,fps=60,width=960,height=540)
        reg.validate_run_arguments(args)
        for key,value in [('fps',0),('timeout',-1),('width',True),('height',1000000)]:
            invalid=copy.copy(args);setattr(invalid,key,value)
            with self.assertRaises(ValueError):reg.validate_run_arguments(invalid)

    def test_missing_expected_source_and_terminal_assertions_fail(self):
        rows=frames();rows[5]['insets']=[{'active':False,'expected_active':True}]
        self.assertIn('inset_activation_mismatch',self.validate(rows)['issues'])
        self.assertEqual(self.validate(terminal={'status':'completed','duration':1,'frames':11,'assertions':['failed']})['status'],'failed')
        self.assertFalse(reg.finite(10**10000))

    def test_observer_is_read_only_in_render_callback(self):
        source=(ROOT/'tools/fidelity/live_catalog_observer.cs.txt').read_text()
        render=source.split('rendered = (context, camera) =>',1)[1].split('tick = () =>',1)[0]
        for forbidden in ('Time.timeScale =','Time.captureDeltaTime =','source.Pause()', 'SetActive(', 'RenderToPng(', 'Finish('):
            self.assertNotIn(forbidden,render)
        self.assertIn('if (!ready) return;',render)
        self.assertIn('guard_cleanup_pending = true',source)

    def test_request_transport_is_bounded_by_path_not_embedded_catalog(self):
        source=(ROOT/'tools/fidelity/live_catalog_regression.py').read_text()
        self.assertIn('template.replace("$REQUEST", "System.IO.File.ReadAllText("',source)
        self.assertNotIn('json.dumps(json.dumps(request',source)

    def test_memory_cancellation_restores_guard_and_leaves_other_cases_unrun(self):
        with tempfile.TemporaryDirectory() as folder:
            root=Path(folder);out=root/'run';guard=root/'guard.cs.txt';plan=root/'plan.json'
            guard.write_text('const string root = "old";\nstring runId = "old";\n'
                '"UmaViewer.ExternalJPGuard" DisableDomainReload SnapshotNative originalReadGuard Config.local-only.json')
            item={**case(),'blockers':[]}
            reg.write(plan,{'schema':reg.SCHEMA,'sources':{},'catalog':str(root),'cases':[item,{**item,'id':'later'}]})
            class FakeClient:
                def resource(self,uri):
                    return {'success':True,'data':{'advice':{'ready_for_tools':True},'editor':{'play_mode':{'is_playing':False}},'tests':{'is_running':False}}}
                def execute(self,code):
                    attempt=next(p for p in out.iterdir() if p.is_dir())
                    if 'console-attempt.jsonl' in code:
                        return {'runId': attempt.name, 'started': True}
                    if 'Diagnostic owner unavailable' in code:
                        reg.write(attempt/'console-attempt.json', clean_console())
                        return clean_console()
                    if 'originalReadGuard' in code or 'g("status")' in code:
                        return {'runId':attempt.name,'armed':True,'safe':True,'playing':True,'mainReady':True}
                    if 'g("leave")' in code:
                        reg.write(attempt/'cleanup-test.json',{'confirmed':True,'nativeUnchanged':True})
                    return {'ok':True}
            def new_output(path):Path(path).mkdir();return Path(path)
            inventory=SimpleNamespace(verify_sources=lambda x:None,new_output=new_output)
            bridge=SimpleNamespace(UnityMcp=lambda **kwargs:FakeClient())
            args=SimpleNamespace(plan=str(plan),guard=str(guard),out=str(out),resume=False,music_id=None,timeout=10,fps=60,width=16,height=16)
            good={'physical':reg.FLOOR,'commit':reg.FLOOR};bad={'physical':reg.FLOOR-1,'commit':reg.FLOOR}
            with mock.patch.object(reg,'local_module',side_effect=[inventory,bridge]),mock.patch.object(reg,'memory',side_effect=[good,bad]),mock.patch.object(reg,'source_snapshot',return_value={'source':'sha'}):
                self.assertEqual(reg.run(args),2)
            states=reg.read_checkpoint(out/'checkpoint.jsonl')
            self.assertEqual(states[item['id']]['status'],'memory_blocked')
            self.assertNotIn('later',states)
            self.assertTrue(list(out.glob('*/cleanup-test.json')))

    def test_nested_engine_failure_never_becomes_acknowledgement(self):
        for value in ({'error':'failed'}, {'success':False}, {'ok':False},
                      {'success':True,'data':{'result':{'error':'failed'}}}):
            with self.assertRaises(RuntimeError):reg.unwrap(value)


if __name__ == '__main__':
    unittest.main()
