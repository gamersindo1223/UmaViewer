"""Generate exact Stage/Prop linkage and test census from pinned extracted metadata.
Output remains source only. No Unity, compiler, import or native execution.
"""
import argparse
import collections
import hashlib
import importlib.util
import itertools
import json
import pathlib
import re
import sys
import uuid

assert sys.flags.isolated and sys.dont_write_bytecode
ROOT = pathlib.Path(__file__).resolve().parent
spec = importlib.util.spec_from_file_location('stage_guard', ROOT / 'LiveStageSourceShaderExtract.py')
guard = importlib.util.module_from_spec(spec); spec.loader.exec_module(guard)


def cs(value): return json.dumps(value, ensure_ascii=True)
def strings(values): return 'new[] { ' + ', '.join(cs(v) for v in values) + ' }' if values else 'Array.Empty<string>()'


def meta(path, folder=False):
    target = path.with_name(path.name + '.meta')
    if target.exists(): return
    text = 'fileFormatVersion: 2\nguid: ' + uuid.uuid4().hex + '\n'
    if folder: text += 'folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n'
    elif path.suffix == '.cs': text += 'MonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n'
    elif path.suffix == '.shader': text += 'ShaderImporter:\n  externalObjects: {}\n  defaultTextures: []\n  nonModifiableTextures: []\n'
    else: text += 'DefaultImporter:\n  externalObjects: {}\n'
    text += '  userData: \n  assetBundleName: \n  assetBundleVariant: \n'
    target.write_text(text, encoding='utf-8')


def write_new(path, text):
    assert not path.exists(), ('Never overwrite foreign/concurrent output', path)
    path.write_text(text, encoding='utf-8'); meta(path)


def library(data, project):
    path = project / 'Assets/Scripts/umamusume/Gallop/Live/LiveStageSourceShaderLibrary.cs'
    header = '''using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>
    /// Exact linkage for editable native Stage/Prop source ports. Native bundle shaders
    /// are immutable material templates and test oracles, never production fallback.
    /// Neon is an authored material role: resolve its actual main/back shader identity.
    /// </summary>
    public static class LiveStageSourceShaderLibrary
    {
        public const string SourcePrefix = "Hidden/UmaViewer/LiveNativeStage/";
        public const string ResourcePrefix = "LiveStageShaders/";
        public const string NativeBundleSha256 = "''' + data['bundleSha256'] + '''";

        // Generated from the pinned shader bundle's complete exact Stage/Prop identity
        // census, including hidden siblings; excludes only existing C/Monitor mappings.
        // This is a source linkage registry, not a per-song or guessed content whitelist.
        private static readonly string[] Identities =
        {
'''
    for family in data['shaders']: header += '            ' + cs(family['name']) + ',\n'
    header += '''        };
        private static readonly HashSet<string> Supported = new HashSet<string>(Identities, StringComparer.Ordinal);
        private static readonly ReadOnlyCollection<string> ReadOnlyIdentities = Array.AsReadOnly(Identities);

        public static IReadOnlyList<string> NativeShaderNames => ReadOnlyIdentities;

        public static string NativeIdentity(string name)
            => name != null && name.StartsWith(SourcePrefix, StringComparison.Ordinal)
                ? name.Substring(SourcePrefix.Length) : name;

        public static bool Contains(string name)
            => name != null && Supported.Contains(NativeIdentity(name));

        public static string SourceShaderName(string name)
            => SourcePrefix + RequireIdentity(name);

        public static string SourceResourcePath(string name)
            => ResourcePrefix + RequireIdentity(name).Replace("/", "__");

        public static Shader Require(Shader source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source), "Stage material has no shader identity.");
            return Require(source.name);
        }

        public static Shader Require(string exactName)
        {
            string identity = RequireIdentity(exactName);
            string resource = ResourcePrefix + identity.Replace("/", "__");
            // Resources already caches assets. No session-owned shader clone, native
            // reference, Shader.Find alias, or cache retaining unloaded native bundles.
            var shader = Resources.Load<Shader>(resource);
            string expected = SourcePrefix + identity;
            if (shader == null || !string.Equals(shader.name, expected, StringComparison.Ordinal))
                throw new InvalidOperationException("Missing exact production stage shader '" + identity
                    + "' at Resources/" + resource + ". Expected '" + expected
                    + "'; compiled native originals and approximate double-sided shaders are not fallbacks.");
            if (!shader.isSupported)
                throw new InvalidOperationException("Production stage shader '" + identity
                    + "' is unsupported by the active graphics device. Native linkage must not silently fall back.");
            return shader;
        }

        private static string RequireIdentity(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Stage shader identity is missing.", nameof(name));
            string identity = NativeIdentity(name);
            if (!Supported.Contains(identity))
                throw new InvalidOperationException("Unlinked native stage/prop shader family '" + identity
                    + "'. Resolve existing C/Monitor mappings first; unknown families require an exact source port.");
            return identity;
        }
    }
}
'''
    write_new(path, header)


def variant_combinations(ps):
    keys = sorted({k for stage in ('vertex', 'fragment') for p in ps[stage] for k in p['keywords']})
    for bits in itertools.product((False, True), repeat=len(keys)):
        active = tuple(k for k, b in zip(keys, bits) if b)
        if '_ADDITIONAL_LIGHT_SHADOWS' in active and '_ADDITIONAL_LIGHTS' not in active: continue
        yield ' '.join(active)


def census(data, work, project):
    lines = ['// Native-backed schema; exact October bundle ' + data['bundleSha256'], '// Source counts are coverage only. They are NOT compile/GPU/ordinary-playback acceptance.', 'using System;', 'using System.Collections.Generic;', 'using NUnit.Framework;', '', 'internal static class LiveStageSourceShaderCensus', '{', '    internal const string BundleSha256 = ' + cs(data['bundleSha256']) + ';', '    internal const int NativeFamilyCount = ' + str(data['familyCount']) + ';', '    internal const int NativePassCount = ' + str(data['passCount']) + ';', '    internal const int NativeStageVariantCount = ' + str(data['stageVariantCount']) + ';', '    internal sealed class Family', '    {', '        internal readonly string Name, AssetPath;', '        internal readonly long PathId;', '        internal readonly Pass[] Passes;', '        internal readonly string[] Properties, Uniforms;', '        internal readonly int Queue;', '        internal string Resource => "LiveStageShaders/" + Name.Replace("/", "__");', '        internal string SourceName => "Hidden/UmaViewer/LiveNativeStage/" + Name;', '        internal Family(string name, string asset, long pathId, int queue, Pass[] passes, string[] properties, string[] uniforms)', '        { Name = name; AssetPath = asset; PathId = pathId; Queue = queue; Passes = passes; Properties = properties; Uniforms = uniforms; }', '        public override string ToString() => Name;', '    }', '    internal sealed class Pass', '    {', '        internal readonly string Name, LightMode;', '        internal readonly string[][] Keywords;', '        internal readonly string[] StateLines;', '        internal readonly int ColorMask;', '        internal readonly float Cull, ZWrite, ZTest;', '        internal Pass(string name, string mode, int mask, float cull, float zw, float zt, string[] states, params string[] keywords)', '        { Name = name; LightMode = mode; ColorMask = mask; Cull = cull; ZWrite = zw; ZTest = zt; StateLines = states; Keywords = Array.ConvertAll(keywords, k => k.Length == 0 ? Array.Empty<string>() : k.Split(\' \')); }', '    }']
    all_keys = sorted({k for f in data['shaders'] for ps in f['passes'] for stage in ('vertex', 'fragment') for e in ps[stage] for k in e['keywords']})
    globals_by_kind = collections.defaultdict(set)
    for family in data['shaders']:
        for name, d in family['uniforms'].items():
            if d['buffer'] == 'UnityPerMaterial': continue
            key = 'Matrix' if d['matrix'] else 'Vector' if d['dim'] > 1 else 'Float'
            if d['array']: key += 'Array'
            globals_by_kind[key].add(name)
    lines += ['    internal static readonly string[] VariantKeywords = ' + strings(all_keys) + ';']
    for key in ('Float', 'Vector', 'Matrix', 'FloatArray', 'VectorArray', 'MatrixArray'):
        lines += ['    internal static readonly string[] ' + key + 'Globals = ' + strings(sorted(globals_by_kind[key])) + ';']
    lines += ['    internal static readonly Family[] Families =', '    {']
    for family in data['shaders']:
        guard.memory_guard()
        tree = json.loads((work / 'native-extract' / family['name'].replace('/', '__') / 'tree.json').read_text(encoding='utf-8'))
        tags = {k.upper(): v for k, v in tree['m_ParsedForm']['m_SubShaders'][0]['m_Tags']['tags']}
        queue = tags.get('QUEUE', 'Geometry'); match = re.fullmatch('(Background|Geometry|AlphaTest|Transparent|Overlay)([+-][0-9]+)?', queue)
        assert match, queue
        queue_value = {'Background': 1000, 'Geometry': 2000, 'AlphaTest': 2450, 'Transparent': 3000, 'Overlay': 4000}[match[1]] + int(match[2] or 0)
        lines += ['        new Family(' + cs(family['name']) + ', ' + cs(family['nativeAssetPath']) + ', ' + str(family['pathId']) + 'L, ' + str(queue_value) + ', new[]', '        {']
        shader = (project / 'Assets/Resources' / (family['resource'] + '.shader')).read_text(encoding='utf-8')
        source_passes = re.split(r'(?m)^        // Native pass ', shader)[1:]
        assert len(source_passes) == len(family['passes'])
        for ps, source in zip(family['passes'], source_passes):
            state = ps['state']; mode = dict(state['m_Tags']['tags']).get('LIGHTMODE', '')
            state_lines = [line.strip() for line in source.split('HLSLPROGRAM', 1)[0].splitlines()[3:] if line.strip() and not line.strip().startswith('Name ')]
            values = ', '.join(str(int(state[k]['val'])) + 'f' for k in ('culling', 'zWrite', 'zTest'))
            lines += ['            new Pass(' + cs(ps['name']) + ', ' + cs(mode) + ', ' + str(int(state['rtBlend0']['colMask']['val'])) + ', ' + values + ', ' + strings(state_lines) + ', ' + ', '.join(cs(c) for c in variant_combinations(ps)) + '),']
        lines += ['        }, ' + strings([p['m_Name'] for p in family['properties']]) + ', ' + strings(sorted(family['uniforms'])) + '),']
    lines += ['    };', '    public static IEnumerable<TestCaseData> NativeFamilies', '    {', '        get', '        {', '            foreach (var family in Families)', '                yield return new TestCaseData(family.Name);', '        }', '    }', '    internal static Family Find(string name)', '    {', '        foreach (var family in Families) if (family.Name == name) return family;', '        throw new ArgumentOutOfRangeException(nameof(name), name, "No native stage shader census entry");', '    }', '}', '']
    write_new(project / 'Assets/Tests/Editor/LiveStageSourceShaderCensus.cs', '\n'.join(lines))


def main():
    parser = argparse.ArgumentParser(); parser.add_argument('work', type=pathlib.Path); parser.add_argument('project', type=pathlib.Path)
    args = parser.parse_args(); print('MEMORY', guard.memory_guard(64 * 1024 * 1024))
    path = args.work / 'source-manifest.json'; assert path.stat().st_size <= 20 * 1024 * 1024
    data = json.loads(path.read_text(encoding='utf-8')); assert data['bundleSha256'] == guard.BUNDLE_SHA
    library(data, args.project); census(data, args.work, args.project)
    meta(args.project / 'Assets/Resources/LiveStageShaders', folder=True)
    print('Generated exact library and test census', len(data['shaders']))


if __name__ == '__main__': main()
