"""Synthetic schema/import gates only; no bundles, Unity, game natives or compilers.

The CLI fixture replaces only load_census (the bundle/UnityPy boundary). Native
and current C# parsing, dependency closure, generation, verification and output
gates all run for real, in isolated Python and temporary directories.
"""
import importlib.util
import json
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest

TOOL = Path(__file__).resolve().parents[1] / "tools/fidelity/generate_live_schema.py"
spec = importlib.util.spec_from_file_location("live_schema_under_test", TOOL)
schema = importlib.util.module_from_spec(spec)
sys.modules[spec.name] = schema  # dataclasses resolves postponed annotations here.
spec.loader.exec_module(schema)

LOAD_TOOL = """
import importlib.util
import sys
spec = importlib.util.spec_from_file_location("live_schema_cli_fixture", sys.argv[1])
module = importlib.util.module_from_spec(spec)
sys.modules[spec.name] = module
spec.loader.exec_module(module)
"""
CLI_FIXTURE = LOAD_TOOL + """
import json
from pathlib import Path
trees = json.loads(Path(sys.argv[2]).read_text(encoding="utf-8"))
def fixture_census(census, catalog, native_identity, expected_bundles):
    assert expected_bundles == 1
    return trees, {"fixture": "synthetic raw schema; no bundles read"}
module.load_census = fixture_census
raise SystemExit(module.main(sys.argv[3:]))
"""


def native_type(index, name, fields, kind="class", base="", *, namespace=schema.NS):
    inheritance = " : " + base if base else ""
    return (f"// Namespace: {namespace}\npublic {kind} {name}{inheritance} // TypeDefIndex: {index}\n"
            "{\n// Fields\n" + fields + "\n}\n")


def native_enum(index=1):
    return native_type(index, "FixtureMode", "public int value__; // 0x10\n"
        "public const FixtureMode Idle = 0;\npublic const FixtureMode Active = 7;", kind="enum")


def node(name, kind, *children):
    return {"m_Name": name, "m_Type": kind, "children": list(children)}


def worksheet(*children):
    tree = node("Base", "LiveTimelineWorkSheet", *children)
    return {schema.digest(tree): tree}


def fixture(*, roots=("existing", "dependent", "independent"),
            enum_members="Idle = 0, Active = 7", enum_storage="int",
            current_fields="public FixtureMode mode;", existing_type="ExistingCarrier",
            raw_mode="int"):
    """All names, ordinals, offsets and trees are deliberately synthetic."""
    dump = "// Image 0: umamusume.dll - 0\n" + native_type(0, "LiveTimelineWorkSheet",
        "public FixtureMode mode; // 0x10\npublic ExistingCarrier existing; // 0x18\n"
        "public DependentCarrier dependent; // 0x20\npublic DerivedCarrier inherited; // 0x28\n"
        "public IndependentCarrier independent; // 0x30") + native_enum()
    dump += native_type(2, "ExistingCarrier", "public FixtureMode mode; // 0x10")
    dump += native_type(3, "DependentCarrier", "public ExistingCarrier carrier; // 0x10")
    dump += native_type(4, "IndependentCarrier", "public int value; // 0x10")
    dump += native_type(5, "DerivedCarrier", "", base="ExistingCarrier")
    current = (f"namespace {schema.NS}\n{{\n"
        f"public class LiveTimelineWorkSheet {{ public {existing_type} existing; }}\n"
        f"public class ExistingCarrier {{ {current_fields} }}\n"
        f"public enum FixtureMode : {enum_storage} {{ {enum_members} }}\n}}\n")
    nodes = {
        "mode": node("mode", raw_mode),
        "existing": node("existing", "ExistingCarrier", node("mode", raw_mode)),
        "dependent": node("dependent", "DependentCarrier",
            node("carrier", "ExistingCarrier", node("mode", raw_mode))),
        "inherited": node("inherited", "DerivedCarrier", node("mode", raw_mode)),
        "independent": node("independent", "IndependentCarrier", node("value", "int")),
    }
    return dump, current, worksheet(*(nodes[name] for name in roots))


def flattened_fixture(*, inherited=False, **changes):
    dump, current, trees = fixture(**changes)
    field = "public FixtureMode mode; // 0x10"
    dump = dump.replace(native_type(2, "ExistingCarrier", field),
                        native_type(2, "ExistingCarrier", "" if inherited else field, base="NativeOnlyBase"))
    dump += native_type(6, "NativeOnlyBase", field if inherited else "")
    return dump, current, trees


def import_fixture(data):
    dump, text, trees = data
    current = schema.CurrentSource()
    current.add(text)
    importer = schema.Importer(schema.NativeSource(dump), current)
    names, rows = importer.run(trees)
    return importer, names, {row["name"]: row for row in rows}


class NativeResolution(unittest.TestCase):
    def setUp(self):
        self.owner = schema.Type(schema.NS + ".FixtureOwner.Nested", "class")

    def native(self, *declarations, images=""):
        return schema.NativeSource("// Image 0: umamusume.dll - 0\n" + images +
            native_type(0, "LiveTimelineWorkSheet", "") + "".join(declarations))

    def test_outer_namespace_resolves_plain_and_empty_namespace_nested_types(self):
        native = self.native(
            native_type(1, "CySpringCollisionData.CollisionType", "", kind="enum", namespace=""),
            native_type(2, "CySpringCollisionData", "", namespace="Gallop"),
            native_type(3, "CharaFootGroundData", "", namespace="Gallop"),
            native_type(4, "DrivenKeyComponent.InterpolateType", "", kind="enum", namespace=""),
            native_type(5, "DrivenKeyComponent", "", namespace="Gallop"))
        for token in ("CySpringCollisionData.CollisionType", "CharaFootGroundData", "DrivenKeyComponent.InterpolateType"):
            with self.subTest(token=token):
                resolved = native.resolve(token, self.owner)
                self.assertEqual(resolved, "Gallop." + token)
                self.assertEqual(native.get(resolved).name, resolved)

    def test_nested_owner_namespace_and_import_precedence(self):
        choices = [("FixtureOwner.Nested.WrapMode", schema.NS), ("FixtureOwner.WrapMode", schema.NS),
                   ("WrapMode", schema.NS), ("WrapMode", "Gallop.Live"), ("WrapMode", "Gallop"),
                   ("WrapMode", "Imported"), ("WrapMode", "UnityEngine")]
        self.owner.usings = ["Imported"]
        for start, (declared, namespace) in enumerate(choices):
            with self.subTest(expected=namespace + "." + declared):
                native = self.native(*(native_type(i, name, "", kind="enum", namespace=ns)
                    for i, (name, ns) in enumerate(choices[start:], 1)))
                self.assertEqual(native.resolve("WrapMode", self.owner), namespace + "." + declared)

    def test_exact_and_global_native_lookup_precedes_scoped_names(self):
        native = self.native(native_type(1, "RootChoice", "", namespace=""),
            native_type(2, "FixtureOwner.Nested.RootChoice", ""),
            native_type(3, "Choice", "", namespace="Other"),
            native_type(4, "FixtureOwner.Nested.Other.Choice", ""))
        for token, expected in (("RootChoice", "RootChoice"), ("global::RootChoice", "RootChoice"),
                                ("Other.Choice", "Other.Choice"), ("global::Other.Choice", "Other.Choice")):
            with self.subTest(token=token):
                self.assertEqual(native.resolve(token, self.owner), expected)

    def test_ambiguous_imports_fail_closed_before_engine_fallback(self):
        self.owner.usings = ["First"]
        self.owner.static_usings = ["Second.Owner"]
        for current_only in (False, True):
            with self.subTest(current_only=current_only):
                declarations = [native_type(1, "WrapMode", "", kind="enum", namespace="First"),
                                native_type(2, "WrapMode", "", kind="enum", namespace="UnityEngine")]
                current = schema.CurrentSource()
                if current_only:
                    current.add("namespace Second { public class Owner { public enum WrapMode { Synthetic = 7 } } }")
                else:
                    declarations.append(native_type(3, "Owner.WrapMode", "", kind="enum", namespace="Second"))
                native = self.native(*declarations)
                with self.assertRaises(schema.SchemaError) as error:
                    native.resolve("WrapMode", self.owner, current=current)
                self.assertEqual(error.exception.code, "unresolved_type_identity")
                self.assertIn("First.WrapMode", error.exception.detail)
                self.assertIn("Second.Owner.WrapMode", error.exception.detail)

    def test_duplicate_native_identity_is_not_replaced_with_imported_type(self):
        native = self.native(native_type(1, "Choice", "", namespace="Gallop"),
            native_type(2, "Choice", "", namespace="Gallop"),
            native_type(3, "Choice", "", namespace="Imported"))
        self.owner.usings = ["Imported"]
        resolved = native.resolve("Choice", self.owner)
        self.assertEqual(resolved, "Gallop.Choice")
        with self.assertRaises(schema.SchemaError) as error:
            native.get(resolved)
        self.assertEqual(error.exception.code, "unresolved_native_type")

    def test_engine_imports_require_exact_native_declarations_not_short_name_matches(self):
        tokens = ("LightShadows", "WrapMode", "FogMode")
        native = self.native(*(native_type(i, token, "", kind="enum", namespace="Unrelated")
                               for i, token in enumerate(tokens, 1)))
        current = schema.CurrentSource()
        current.add("namespace UnityEngine { " + " ".join(
            "public enum " + token + " { Synthetic = 7 }" for token in tokens) + " }")
        for token in tokens:
            with self.subTest(token=token):
                with self.assertRaises(schema.SchemaError) as error:
                    native.resolve(token, self.owner, current=current)
                self.assertEqual(error.exception.code, "unresolved_type_identity")

    def test_engine_imports_keep_native_enum_storage_and_assembly_gates(self):
        tokens = ("LightShadows", "WrapMode", "FogMode")
        # Synthetic byte storage proves these are identities, not int/value-token aliases.
        declarations = [native_type(i, token, "public byte value__; // 0x0\n"
            f"public const {token} Synthetic = 7;", kind="enum", namespace="UnityEngine")
            for i, token in enumerate(tokens, 10)]
        for images in ("// Image 1: UnityEngine.CoreModule.dll - 10\n", ""):
            native = self.native(*declarations, images=images)
            importer = schema.Importer(native, schema.CurrentSource())
            for token in tokens:
                with self.subTest(token=token, engine_assembly=bool(images)):
                    resolved = native.resolve(token, self.owner)
                    self.assertEqual(resolved, "UnityEngine." + token)
                    self.assertNotIn(resolved, schema.UNITY_VALUES)
                    importer.map_node(node("mode", "UInt8"), resolved, "fixture.mode")
                    with self.assertRaises(schema.SchemaError) as error:
                        importer.map_node(node("mode", "int"), resolved, "fixture.mode")
                    self.assertEqual(error.exception.code, "enum_storage_collision")
                    collected = set()
                    if images:
                        importer.closure(resolved, collected)
                    else:
                        with self.assertRaises(schema.SchemaError) as error:
                            importer.closure(resolved, collected)
                        self.assertEqual(error.exception.code, "engine_assembly_collision")
                    self.assertEqual(collected, set(), "Engine types must never be generated as carriers")


class ImporterGates(unittest.TestCase):
    def test_outer_namespace_resolution_preserves_external_owner_and_exclusion_gates(self):
        dump = "// Image 0: umamusume.dll - 0\n" + native_type(0, "LiveTimelineWorkSheet",
            "public ExternalOwner.Mode mode; // 0x10\npublic ExternalData data; // 0x18\n"
            "public LiveTimelineKeyTailMotionData excluded; // 0x20\npublic int independent; // 0x28")
        dump += native_type(1, "ExternalOwner.Mode", "public int value__; // 0x0\n"
            "public const ExternalOwner.Mode Synthetic = 7;", kind="enum", namespace="")
        dump += native_type(2, "ExternalOwner", "", namespace="Gallop")
        dump += native_type(3, "ExternalData", "", namespace="Gallop")
        dump += native_type(4, "LiveTimelineKeyTailMotionData", "")
        current = f"namespace {schema.NS} {{ public class LiveTimelineWorkSheet {{ }} }}"
        _, names, rows = import_fixture((dump, current, worksheet(node("mode", "int"),
            node("data", "ExternalData"), node("excluded", "LiveTimelineKeyTailMotionData"),
            node("independent", "int"))))
        self.assertEqual(names, [])
        for field, code in (("mode", "external_type_requires_owner"), ("data", "external_inline_type_requires_owner")):
            self.assertEqual(rows[field]["status"], "blocked")
            self.assertEqual(rows[field]["errors"][0]["code"], code)
        self.assertEqual(rows["excluded"]["status"], "excluded_other_owner")
        self.assertEqual(rows["excluded"]["errors"], [])
        self.assertEqual(rows["independent"]["status"], "ready_schema_only")

    def test_enum_ordinal_storage_and_missing_members_block_all_dependents(self):
        cases = [({"enum_members": "Idle = 0, Active = 6"}, "legacy_enum_value_collision"),
                 ({"enum_storage": "byte"}, "legacy_enum_storage_collision"),
                 ({"enum_members": "Idle = 0"}, "missing_native_enum_member")]
        for changes, code in cases:
            with self.subTest(code=code):
                importer, names, rows = import_fixture(fixture(
                    roots=("mode", "existing", "dependent", "inherited", "independent"), **changes))
                self.assertEqual(names, [schema.NS + ".IndependentCarrier"])
                self.assertEqual({name: row["status"] for name, row in rows.items()}, {
                    "mode": "blocked", "existing": "existing_schema_error", "dependent": "blocked",
                    "inherited": "blocked", "independent": "ready_schema_only"})
                self.assertIn(code, {x["code"] for x in importer.audits[schema.NS + ".FixtureMode"]})
                for name in ("mode", "existing", "dependent", "inherited"):
                    self.assertEqual(rows[name]["errors"][0]["code"], "legacy_schema_dependency")

    def test_renamed_enum_member_is_not_accepted_just_because_ordinal_matches(self):
        importer, names, rows = import_fixture(fixture(
            roots=("mode",), enum_members="Idle = 0, Legacy = 7"))
        self.assertEqual(names, [])
        self.assertEqual(rows["mode"]["status"], "blocked")
        self.assertEqual({x["code"] for x in importer.audits[schema.NS + ".FixtureMode"]},
            {"legacy_enum_value_collision", "missing_native_enum_member"})

    def test_unused_extra_serialized_field_is_information_not_a_blocker(self):
        importer, names, rows = import_fixture(fixture(
            current_fields="public FixtureMode mode; public int legacyUnused;"))
        self.assertEqual(names, [schema.NS + ".DependentCarrier", schema.NS + ".IndependentCarrier"])
        self.assertEqual(rows["existing"]["status"], "existing")
        self.assertTrue(all(not row["errors"] for row in rows.values()))
        self.assertEqual(importer.audits[schema.NS + ".ExistingCarrier"], [{
            "code": "legacy_extra_serialized_field", "field": "legacyUnused", "existing": "int", "native": None}])
        output = schema.emit(importer.specs(names), importer.native)
        schema.verify_generated(output, importer.specs(names), importer.native, importer.current)
        self.assertNotIn("legacyUnused", output)

    def test_failed_raw_enum_mapping_is_not_reused_as_a_valid_shared_shape(self):
        for roots in (("existing", "dependent", "independent"), ("dependent", "existing", "independent")):
            with self.subTest(order=roots):
                _, names, rows = import_fixture(fixture(roots=roots, raw_mode="short"))
                self.assertEqual(names, [schema.NS + ".IndependentCarrier"])
                self.assertEqual(rows["existing"]["status"], "existing_schema_error")
                self.assertEqual(rows["dependent"]["status"], "blocked")
                self.assertEqual(rows[roots[0]]["errors"][0]["code"], "enum_storage_collision")
                self.assertIn("enum_storage_collision", schema.canonical(rows[roots[1]]["errors"]))

    def test_late_bad_schema_blocks_previously_mapped_shared_dependents(self):
        dump, current, good = fixture(roots=("dependent", "independent"))
        _, _, bad = fixture(roots=("existing",), raw_mode="short")
        for ordered in ((good, bad), (bad, good)):
            with self.subTest(bad_first=ordered[0] is bad):
                # Explicit ordering models two catalog schema variants.
                trees = {str(i): next(iter(t.values())) for i, t in enumerate(ordered)}
                _, names, rows = import_fixture((dump, current, trees))
                self.assertEqual(names, [schema.NS + ".IndependentCarrier"])
                self.assertEqual(rows["dependent"]["status"], "blocked")
                self.assertEqual(rows["existing"]["status"], "existing_schema_error")

    def test_existing_interfaces_are_not_new_behavioral_dependencies(self):
        dump, current, trees = fixture()
        dump = dump.replace("class ExistingCarrier //", "class ExistingCarrier : object, IFixture //")
        dump += native_type(6, "IFixture", "", kind="interface")
        current = current.replace("class ExistingCarrier {", "class ExistingCarrier : object, IFixture {")
        current += f"\nnamespace {schema.NS} {{ public interface IFixture {{ }} }}\n"
        _, names, rows = import_fixture((dump, current, trees))
        self.assertEqual(names, [schema.NS + ".DependentCarrier", schema.NS + ".IndependentCarrier"])
        self.assertTrue(all(not row["errors"] for row in rows.values()))

    def test_flattened_existing_carrier_needs_no_native_only_base_owner(self):
        for inherited in (False, True):
            with self.subTest(inherited=inherited):
                importer, names, rows = import_fixture(flattened_fixture(inherited=inherited))
                self.assertEqual(names, [schema.NS + ".DependentCarrier", schema.NS + ".IndependentCarrier"])
                self.assertEqual(rows["existing"]["status"], "existing")
                self.assertTrue(all(not row["errors"] for row in rows.values()))
                native_fields = [(f.name, ty) for _, f, ty in importer.native.serial_fields(schema.NS + ".ExistingCarrier")]
                current_fields = [(f.name, ty) for _, f, ty in importer.current.serial_fields(
                    schema.NS + ".ExistingCarrier", importer.native)]
                self.assertEqual(native_fields, current_fields)
                self.assertNotIn(schema.NS + ".NativeOnlyBase", importer.audits)
                specs = importer.specs(names)
                output = schema.emit(specs, importer.native)
                schema.verify_generated(output, specs, importer.native, importer.current)
                self.assertNotIn("NativeOnlyBase", output)

    def test_flattened_inherited_fields_still_validate_their_enum_contract(self):
        _, names, rows = import_fixture(flattened_fixture(
            inherited=True, enum_members="Idle = 0, Active = 6"))
        self.assertEqual(names, [schema.NS + ".IndependentCarrier"])
        self.assertEqual(rows["existing"]["status"], "existing_schema_error")
        self.assertEqual(rows["dependent"]["status"], "blocked")
        self.assertIn("legacy_enum_value_collision", schema.canonical(rows["dependent"]["errors"]))

    def test_derived_only_shape_checks_missing_flattened_field(self):
        importer, names, rows = import_fixture(flattened_fixture(
            inherited=True, roots=("inherited", "independent"), current_fields=""))
        self.assertEqual(names, [schema.NS + ".IndependentCarrier"])
        self.assertEqual(rows["inherited"]["status"], "blocked")
        self.assertEqual(rows["inherited"]["errors"][0]["code"], "legacy_schema_dependency")
        self.assertEqual(importer.audits[schema.NS + ".ExistingCarrier"], [{
            "code": "existing_missing_raw_field", "field": "mode", "native": schema.NS + ".FixtureMode"}])
        self.assertNotIn(schema.NS + ".ExistingCarrier", importer.shapes)
        self.assertNotIn(schema.NS + ".NativeOnlyBase", importer.audits)

    def test_derived_only_shape_checks_flattened_enum_dependency(self):
        cases = [({"enum_members": "Idle = 0, Active = 6"}, "legacy_enum_value_collision"),
                 ({"enum_storage": "byte"}, "legacy_enum_storage_collision"),
                 ({"enum_members": "Idle = 0"}, "missing_native_enum_member")]
        for changes, code in cases:
            with self.subTest(code=code):
                importer, names, rows = import_fixture(flattened_fixture(
                    inherited=True, roots=("inherited", "independent"), **changes))
                self.assertEqual(names, [schema.NS + ".IndependentCarrier"])
                self.assertEqual(rows["inherited"]["status"], "blocked")
                self.assertEqual(rows["inherited"]["errors"][0]["code"], "legacy_schema_dependency")
                self.assertIn(code, schema.canonical(rows["inherited"]["errors"]))
                self.assertNotIn(schema.NS + ".ExistingCarrier", importer.shapes)
                self.assertNotIn(schema.NS + ".NativeOnlyBase", importer.audits)

    def test_derived_only_shape_accepts_complete_flattened_contract(self):
        importer, names, rows = import_fixture(flattened_fixture(
            inherited=True, roots=("inherited", "independent")))
        self.assertEqual(names, [schema.NS + ".DerivedCarrier", schema.NS + ".IndependentCarrier"])
        self.assertTrue(all(row["status"] == "ready_schema_only" and not row["errors"] for row in rows.values()))
        self.assertEqual(importer.audits[schema.NS + ".ExistingCarrier"], [])
        self.assertNotIn(schema.NS + ".ExistingCarrier", importer.shapes)
        self.assertNotIn(schema.NS + ".NativeOnlyBase", importer.audits)
        specs = importer.specs(names)
        output = schema.emit(specs, importer.native)
        schema.verify_generated(output, specs, importer.native, importer.current)
        self.assertIn("DerivedCarrier : global::" + schema.NS + ".ExistingCarrier", output)
        self.assertNotIn("NativeOnlyBase", output)
        self.assertNotIn(" mode;", output, "The inherited field stays on the existing flattened carrier")

    def test_existing_worksheet_field_requires_its_current_carrier(self):
        dump, current, trees = fixture(roots=("existing", "independent"))
        current = current.replace("public class ExistingCarrier { public FixtureMode mode; }", "")
        _, names, rows = import_fixture((dump, current, trees))
        self.assertEqual(names, [schema.NS + ".IndependentCarrier"])
        self.assertEqual(rows["existing"]["status"], "existing_schema_error")
        self.assertEqual(rows["existing"]["errors"][0]["code"], "existing_dependency_requires_owner")
        self.assertEqual(rows["independent"]["status"], "ready_schema_only")

    def test_existing_fields_do_not_implicitly_request_missing_carrier_owners(self):
        dump, current, trees = fixture()
        current = current.replace("public enum FixtureMode : int { Idle = 0, Active = 7 }", "")
        _, names, rows = import_fixture((dump, current, trees))
        self.assertEqual(names, [schema.NS + ".IndependentCarrier"])
        self.assertEqual(rows["existing"]["status"], "existing_schema_error")
        self.assertEqual(rows["dependent"]["status"], "blocked")
        self.assertEqual(rows["dependent"]["errors"][0]["code"], "existing_dependency_requires_owner")

    def test_observed_inherited_field_missing_from_existing_base_blocks(self):
        importer, names, rows = import_fixture(fixture(
            roots=("inherited", "independent"), current_fields=""))
        self.assertEqual(names, [schema.NS + ".IndependentCarrier"])
        self.assertEqual(rows["inherited"]["status"], "blocked")
        self.assertIn("existing_missing_raw_field",
            {x["code"] for x in importer.audits[schema.NS + ".ExistingCarrier"]})

    def test_unknown_audit_findings_fail_closed(self):
        dump, text, trees = fixture(roots=("mode",))
        current = schema.CurrentSource()
        current.add(text)
        importer = schema.Importer(schema.NativeSource(dump), current)
        importer.audits[schema.NS + ".FixtureMode"] = [{"code": "future_schema_collision"}]
        names, rows = importer.run(trees)
        self.assertEqual(names, [])
        self.assertEqual(rows[0]["status"], "blocked")

    def test_generic_existing_dependencies_do_not_poison_independent_bindings(self):
        dump = "// Image 0: umamusume.dll - 0\n" + native_type(0, "LiveTimelineWorkSheet",
            "public BadRoot bad; // 0x10\npublic GoodRoot good; // 0x18") + native_enum()
        dump += native_type(2, "Holder<T>", "public T value; // 0x10")
        dump += native_type(3, "BadRoot", "public Holder<FixtureMode> holder; // 0x10")
        dump += native_type(4, "GoodRoot", "public Holder<int> holder; // 0x10")
        current = (f"namespace {schema.NS}\n{{\npublic class LiveTimelineWorkSheet {{ }}\n"
            "public class Holder<T> { public T value; }\n"
            "public enum FixtureMode { Idle = 0, Active = 6 }\n}\n")
        trees = worksheet(node("bad", "BadRoot", node("holder", "Holder", node("value", "int"))),
                          node("good", "GoodRoot", node("holder", "Holder", node("value", "int"))))
        importer, names, rows = import_fixture((dump, current, trees))
        self.assertEqual(names, [schema.NS + ".GoodRoot"])
        self.assertEqual(rows["bad"]["status"], "blocked")
        self.assertEqual(rows["good"]["status"], "ready_schema_only")
        specs = importer.specs(names)
        schema.verify_generated(schema.emit(specs, importer.native), specs, importer.native, importer.current)


class CliGates(unittest.TestCase):
    def setUp(self):
        temporary = tempfile.TemporaryDirectory(prefix="live_schema_test_")
        self.addCleanup(temporary.cleanup)
        self.root = Path(temporary.name)
        self.runs = 0

    def run_cli(self, data, *, allow_blocked=False, request_install=False):
        self.runs += 1
        work = self.root / str(self.runs)
        project = work / "project"
        scripts = project / "Assets/Scripts/umamusume"
        scripts.mkdir(parents=True)
        (scripts / "umamusume.asmdef").write_text('{"name":"umamusume"}', encoding="utf-8")
        dump, current, trees = data
        (scripts / "Current.cs").write_text(current, encoding="utf-8")
        dump_path, trees_path = work / "dump.cs", work / "trees.json"
        dump_path.write_text(dump, encoding="utf-8")
        trees_path.write_text(json.dumps(trees), encoding="utf-8")
        target = scripts / "Gallop/Live/Cutt/Serialization" / schema.OUTPUT
        target.parent.parent.mkdir(parents=True)
        out = work / "out"
        args = ["--dump", str(dump_path), "--catalog", str(work / "unused-catalog"),
                "--census", str(work / "unused-census"), "--project", str(project),
                "--out", str(out), "--expected-bundles", "1"]
        if allow_blocked:
            args.append("--allow-blocked")
        if request_install:
            args.extend(["--emit", str(target)])
        result = subprocess.run([sys.executable, "-I", "-B", "-c", CLI_FIXTURE,
                                 str(TOOL), str(trees_path), *args],
                                cwd=self.root, capture_output=True, text=True, timeout=20)
        self.assertIn(result.returncode, (0, 2), result.stdout + result.stderr)
        self.assertEqual(result.stderr, "")
        summary = json.loads(result.stdout)
        report = json.loads((out / "schema-import.json").read_text(encoding="utf-8"))
        self.assertEqual((scripts / "Current.cs").read_text(encoding="utf-8"), current)
        return result.returncode, summary, report, out, target

    def test_default_gate_rejects_existing_root_errors_before_emission_or_install(self):
        cases = [{"existing_type": "int"}, {"raw_mode": "short"}, {"current_fields": ""},
                 {"enum_members": "Idle = 0, Active = 6"}, {"enum_storage": "byte"},
                 {"enum_members": "Idle = 0"}]
        for changes in cases:
            with self.subTest(changes=changes):
                code, summary, report, out, target = self.run_cli(
                    fixture(roots=("existing", "independent"), **changes), request_install=True)
                self.assertEqual(code, 2)
                self.assertEqual(summary["status"], "blocked_no_csharp_emitted")
                self.assertEqual(summary["blocked"], 1)
                self.assertEqual(report["counts"]["worksheet_field_status"],
                    {"existing_schema_error": 1, "ready_schema_only": 1})
                self.assertFalse((out / schema.OUTPUT).exists())
                self.assertFalse((out / "worksheet-fields.cs.txt").exists())
                self.assertFalse(target.exists())
                self.assertFalse(target.with_suffix(".cs.meta").exists())

    def test_missing_existing_root_carrier_blocks_by_default_but_not_independent_opt_in(self):
        dump, current, trees = fixture(roots=("existing", "independent"))
        current = current.replace("public class ExistingCarrier { public FixtureMode mode; }", "")
        for allow_blocked in (False, True):
            with self.subTest(allow_blocked=allow_blocked):
                code, summary, report, out, target = self.run_cli(
                    (dump, current, trees), allow_blocked=allow_blocked)
                self.assertEqual(code, 0 if allow_blocked else 2)
                self.assertEqual(report["counts"]["worksheet_field_status"],
                    {"existing_schema_error": 1, "ready_schema_only": 1})
                self.assertEqual(report["generated_types"], [schema.NS + ".IndependentCarrier"])
                existing = next(r for r in report["worksheet_fields"] if r["name"] == "existing")
                self.assertEqual(existing["errors"][0]["code"], "existing_dependency_requires_owner")
                if allow_blocked:
                    self.assertEqual(summary["blocked_worksheet_fields"], 1)
                    output = (out / schema.OUTPUT).read_text(encoding="utf-8")
                    self.assertEqual([t.name for t in schema.parse_current(output)], report["generated_types"])
                    self.assertNotIn(" existing;", (out / "worksheet-fields.cs.txt").read_text(encoding="utf-8"))
                else:
                    self.assertEqual(summary["status"], "blocked_no_csharp_emitted")
                    self.assertEqual(summary["blocked"], 1)
                    self.assertFalse((out / schema.OUTPUT).exists())
                    self.assertFalse((out / "worksheet-fields.cs.txt").exists())
                self.assertFalse(target.exists())

    def test_flattened_existing_contract_emits_without_native_only_ancestor(self):
        for inherited in (False, True):
            with self.subTest(inherited=inherited):
                code, summary, report, out, target = self.run_cli(flattened_fixture(inherited=inherited))
                self.assertEqual(code, 0)
                self.assertEqual(summary["blocked_worksheet_fields"], 0)
                self.assertEqual(report["counts"]["worksheet_field_status"],
                    {"existing": 1, "ready_schema_only": 2})
                self.assertEqual(report["generated_types"],
                    [schema.NS + ".DependentCarrier", schema.NS + ".IndependentCarrier"])
                self.assertNotIn("NativeOnlyBase", (out / schema.OUTPUT).read_text(encoding="utf-8"))
                self.assertFalse(report["runtime"]["engine_verified"])
                self.assertFalse(report["verification"]["compiled"])
                self.assertFalse(target.exists())

    def test_derived_only_flattened_contract_cli_gates_and_independent_roots(self):
        cases = [({"current_fields": ""}, "existing_missing_raw_field"),
                 ({"enum_members": "Idle = 0, Active = 6"}, "legacy_enum_value_collision"),
                 ({}, None)]
        for changes, issue in cases:
            for allow_blocked in (False, True):
                with self.subTest(issue=issue, allow_blocked=allow_blocked):
                    code, summary, report, out, target = self.run_cli(flattened_fixture(
                        inherited=True, roots=("inherited", "independent"), **changes), allow_blocked=allow_blocked)
                    blocked = issue is not None
                    emit_allowed = not blocked or allow_blocked
                    self.assertEqual(code, 0 if emit_allowed else 2)
                    self.assertEqual(report["counts"]["worksheet_field_status"],
                        {"blocked": 1, "ready_schema_only": 1} if blocked else {"ready_schema_only": 2})
                    self.assertEqual(report["generated_types"], [schema.NS + ".IndependentCarrier"] if blocked else
                        [schema.NS + ".DerivedCarrier", schema.NS + ".IndependentCarrier"])
                    inherited = next(r for r in report["worksheet_fields"] if r["name"] == "inherited")
                    if blocked:
                        self.assertIn(issue, schema.canonical(inherited["errors"]))
                    if emit_allowed:
                        self.assertEqual(summary["blocked_worksheet_fields"], int(blocked))
                        output = (out / schema.OUTPUT).read_text(encoding="utf-8")
                        self.assertEqual([t.name for t in schema.parse_current(output)], report["generated_types"])
                        self.assertNotIn("NativeOnlyBase", output)
                        snippet = (out / "worksheet-fields.cs.txt").read_text(encoding="utf-8")
                        self.assertEqual(" inherited;" in snippet, not blocked)
                        self.assertIn(" independent;", snippet)
                    else:
                        self.assertEqual(summary["status"], "blocked_no_csharp_emitted")
                        self.assertEqual(summary["blocked"], 1)
                        self.assertFalse((out / schema.OUTPUT).exists())
                        self.assertFalse((out / "worksheet-fields.cs.txt").exists())
                    self.assertFalse(report["runtime"]["engine_verified"])
                    self.assertFalse(report["verification"]["compiled"])
                    self.assertFalse(target.exists())

    def test_default_gate_still_rejects_blocked_new_roots(self):
        code, summary, report, out, _ = self.run_cli(fixture(
            roots=("mode", "independent"), enum_storage="byte"))
        self.assertEqual(code, 2)
        self.assertEqual(summary["blocked"], 1)
        self.assertEqual(report["counts"]["worksheet_field_status"],
            {"blocked": 1, "ready_schema_only": 1})
        self.assertFalse((out / schema.OUTPUT).exists())

    def test_allow_blocked_emits_only_independent_roots_and_counts_existing_errors(self):
        for changes in ({"enum_members": "Idle = 0, Active = 6"}, {"raw_mode": "short"}):
            with self.subTest(changes=changes):
                code, summary, report, out, target = self.run_cli(fixture(**changes), allow_blocked=True)
                self.assertEqual(code, 0)
                self.assertEqual(summary["blocked_worksheet_fields"], 2)
                self.assertEqual(summary["ready_worksheet_fields"], 1)
                self.assertEqual(report["generated_types"], [schema.NS + ".IndependentCarrier"])
                declarations = schema.parse_current((out / schema.OUTPUT).read_text(encoding="utf-8"))
                self.assertEqual([t.name for t in declarations], report["generated_types"])
                snippet = (out / "worksheet-fields.cs.txt").read_text(encoding="utf-8")
                self.assertIn(" independent;", snippet)
                self.assertNotIn(" dependent;", snippet)
                self.assertNotIn(" existing;", snippet)
                self.assertFalse(report["types"][schema.NS + ".DependentCarrier"]["emitted"])
                self.assertFalse(target.exists(), "--allow-blocked must not imply --emit")

    def test_allowed_independent_root_does_not_depend_on_wrong_worksheet_declaration(self):
        code, summary, report, _, _ = self.run_cli(fixture(existing_type="int"), allow_blocked=True)
        self.assertEqual(code, 0)
        self.assertEqual(summary["blocked_worksheet_fields"], 1)
        self.assertEqual(report["generated_types"],
            [schema.NS + ".DependentCarrier", schema.NS + ".IndependentCarrier"])

    def test_compatible_extra_field_keeps_runtime_and_compilation_unverified(self):
        code, summary, report, out, _ = self.run_cli(fixture(
            current_fields="public FixtureMode mode; public int legacyUnused;"))
        self.assertEqual(code, 0)
        self.assertEqual(summary["blocked_worksheet_fields"], 0)
        self.assertEqual(summary["status"], "schema_import_only")
        self.assertEqual(report["status"], "schema_import_only")
        self.assertEqual(report["runtime"], {
            "implemented": False, "evaluated": False, "engine_verified": False,
            "reason": "Data carriers only. Worksheet integration and complete runtime vertical slice still required."})
        self.assertFalse(report["verification"]["compiled"])
        self.assertTrue(report["verification"]["generated_declarations_match_spec"])
        self.assertEqual(report["legacy_collisions"][schema.NS + ".ExistingCarrier"][0]["code"],
            "legacy_extra_serialized_field")
        self.assertTrue((out / schema.OUTPUT).is_file())

    def test_isolated_import_performs_no_writes_processes_or_external_imports(self):
        probe = """
import os
import sys
assert sys.flags.isolated and sys.dont_write_bytecode
class NoExternalImports:
    def find_spec(self, fullname, path=None, target=None):
        if fullname.split(".")[0] not in sys.stdlib_module_names:
            raise AssertionError("Unexpected external import: " + fullname)
sys.meta_path.insert(0, NoExternalImports())
def guard(event, args):
    if event == "open" and args[2] & (os.O_WRONLY | os.O_RDWR | os.O_CREAT | os.O_TRUNC | os.O_APPEND):
        raise AssertionError("Unexpected write: " + str(args[0]))
    if event.startswith(("socket.", "subprocess.", "ctypes.dlopen")) or event in (
        "os.mkdir", "os.remove", "os.rename", "os.rmdir", "os.system", "os.spawn"):
        raise AssertionError("Unexpected side effect: " + event)
sys.addaudithook(guard)
""" + LOAD_TOOL
        result = subprocess.run([sys.executable, "-I", "-B", "-c", probe, str(TOOL)],
                                cwd=self.root, capture_output=True, text=True, timeout=20)
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        self.assertEqual(result.stdout + result.stderr, "")
        self.assertEqual(list(self.root.iterdir()), [])


if __name__ == "__main__":
    unittest.main()
