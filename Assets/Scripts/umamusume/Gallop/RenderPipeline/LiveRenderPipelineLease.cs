using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    // Owns cloned renderer data/features without writing project assets. One session keeps the
    // entire renderer index map so unrelated cameras never fall back to a missing renderer.
    public sealed class LiveRenderPipelineLease : IDisposable
    {
        private static readonly BindingFlags InstanceFields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private static readonly FieldInfo RendererDataList = typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", InstanceFields);
        private static readonly FieldInfo RendererInstances = typeof(UniversalRenderPipelineAsset).GetField("m_Renderers", InstanceFields);
        private static readonly FieldInfo DefaultRendererIndex = typeof(UniversalRenderPipelineAsset).GetField("m_DefaultRendererIndex", InstanceFields);
        private static readonly FieldInfo CameraRendererIndex = typeof(UniversalAdditionalCameraData).GetField("m_RendererIndex", InstanceFields);
        private static readonly PropertyInfo RuntimeFeatures = typeof(ScriptableRenderer).GetProperty("rendererFeatures", InstanceFields);
        private static LiveRenderPipelineLease _active;

        private readonly List<ScriptableRendererData> _ownedData = new List<ScriptableRendererData>();
        private readonly List<ScriptableRendererFeature> _ownedFeatures = new List<ScriptableRendererFeature>();
        private readonly Dictionary<int, ScriptableRendererFeature[]> _baseline = new Dictionary<int, ScriptableRendererFeature[]>();
        private readonly Dictionary<Camera, (UniversalAdditionalCameraData data, int original, int installed)> _cameraIndices =
            new Dictionary<Camera, (UniversalAdditionalCameraData, int, int)>();
        private readonly RenderPipelineAsset _previousDefault, _previousQuality;
        private readonly UnityEngine.Object _owner;
        private ScriptableRendererData[] _data;
        private bool _installed, _disposed;
        public LiveOwnedPipelineAsset Pipeline { get; private set; }
        public bool IsInstalled => !_disposed && _installed && ReferenceEquals(_active, this)
            && GraphicsSettings.defaultRenderPipeline == Pipeline && QualitySettings.renderPipeline == Pipeline;

        public LiveRenderPipelineLease(UnityEngine.Object owner, UniversalRenderPipelineAsset template)
        {
            if (owner == null) throw new ArgumentNullException(nameof(owner));
            if (template == null) throw new ArgumentNullException(nameof(template));
            if (_active != null) throw new InvalidOperationException("Another live owns the render pipeline lease.");
            if (RendererDataList == null || RendererInstances == null || DefaultRendererIndex == null
                || CameraRendererIndex == null || RuntimeFeatures == null)
                throw new NotSupportedException("URP 14 renderer ownership API changed.");
            _owner = owner;
            _previousDefault = GraphicsSettings.defaultRenderPipeline;
            _previousQuality = QualitySettings.renderPipeline;
            var templates = RendererDataList.GetValue(template) as ScriptableRendererData[];
            int defaultIndex = (int)DefaultRendererIndex.GetValue(template);
            if (templates == null || defaultIndex < 0 || defaultIndex >= templates.Length || templates[defaultIndex] == null)
                throw new InvalidOperationException("The current pipeline has no valid default renderer.");
            try
            {
                _data = new ScriptableRendererData[templates.Length];
                for (int i = 0; i < templates.Length; i++)
                {
                    if (templates[i] == null) continue;
                    var clone = UnityEngine.Object.Instantiate(templates[i]);
                    clone.name = templates[i].name + " (live owned)";
                    clone.hideFlags = HideFlags.HideAndDontSave;
                    _ownedData.Add(clone);
                    clone.rendererFeatures.Clear();
                    foreach (var original in templates[i].rendererFeatures)
                    {
                        if (original == null) throw new InvalidOperationException("A renderer feature is missing from the source asset.");
                        var feature = UnityEngine.Object.Instantiate(original);
                        feature.hideFlags = HideFlags.HideAndDontSave;
                        feature.name = original.name;
                        _ownedFeatures.Add(feature);
                        // Instantiate invokes feature.Create via OnEnable; URP invokes Create
                        // again in its renderer constructor. Do not leak the first resource set.
                        feature.Dispose();
                        clone.rendererFeatures.Add(feature);
                    }
                    _data[i] = clone;
                    _baseline.Add(i, clone.rendererFeatures.ToArray());
                }
                Pipeline = ScriptableObject.CreateInstance<LiveOwnedPipelineAsset>();
                Pipeline.hideFlags = HideFlags.HideAndDontSave;
                Pipeline.name = template.name + " (live owned)";
                // JsonUtility copies only serialized pipeline settings, never the live renderer cache.
                // References are replaced with owned clones before any renderer can be requested.
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(template), Pipeline);
                RendererInstances.SetValue(Pipeline, new ScriptableRenderer[_data.Length]);
                RendererDataList.SetValue(Pipeline, _data);
                DefaultRendererIndex.SetValue(Pipeline, defaultIndex);
            }
            catch { Dispose(); throw; }
        }

        public int RendererIndex(Camera camera)
        {
            if (camera == null) throw new ArgumentNullException(nameof(camera));
            var additional = camera.GetUniversalAdditionalCameraData();
            int index = (int)CameraRendererIndex.GetValue(additional);
            return ResolveIndex(index);
        }

        private int ResolveIndex(int index)
        {
            if (index == -1) index = (int)DefaultRendererIndex.GetValue(Pipeline);
            if (index < 0 || index >= _data.Length || _data[index] == null)
                throw new InvalidOperationException("Requested renderer index is absent; no default substitution.");
            return index;
        }

        public IReadOnlyList<ScriptableRendererFeature> BaselineFeatures(int rendererIndex)
            => _baseline[ResolveIndex(rendererIndex)];

        public int AddSessionRenderer(int templateIndex)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(LiveRenderPipelineLease));
            if (_installed) throw new InvalidOperationException("Create session renderers before installation.");
            var template = _data[ResolveIndex(templateIndex)];
            if (!(template is UniversalRendererData))
                throw new NotSupportedException("Native live rendering requires the Universal Renderer.");
            var clone = UnityEngine.Object.Instantiate(template);
            clone.name = template.name + " (native live graph)";
            clone.hideFlags = HideFlags.HideAndDontSave;
            clone.rendererFeatures.Clear();
            var nativeData = (UniversalRendererData)clone;
            nativeData.intermediateTextureMode = IntermediateTextureMode.Always;
            nativeData.renderingMode = RenderingMode.Forward;
            // LiveNativeCharacterRenderFeature supplies native DEFAULT and FORWARD draws;
            // vanilla URP must not submit the same geometry again or prime empty draw masks.
            nativeData.opaqueLayerMask = 0;
            nativeData.transparentLayerMask = 0;
            nativeData.depthPrimingMode = DepthPrimingMode.Disabled;
            _ownedData.Add(clone);
            int index = _data.Length;
            Array.Resize(ref _data, index + 1);
            _data[index] = clone;
            _baseline.Add(index, Array.Empty<ScriptableRendererFeature>());
            RendererDataList.SetValue(Pipeline, _data);
            RendererInstances.SetValue(Pipeline, new ScriptableRenderer[_data.Length]);
            return index;
        }

        public T OwnFeature<T>(T feature) where T : ScriptableRendererFeature
        {
            if (_disposed) throw new ObjectDisposedException(nameof(LiveRenderPipelineLease));
            if (feature == null) throw new ArgumentNullException(nameof(feature));
            if (_ownedFeatures.Contains(feature)) return feature;
            feature.hideFlags = HideFlags.HideAndDontSave;
            _ownedFeatures.Add(feature);
            return feature;
        }

        public void SetFeatures(int rendererIndex, IReadOnlyList<ScriptableRendererFeature> features)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(LiveRenderPipelineLease));
            if (_installed) throw new InvalidOperationException("Set the owned renderer graph before installation.");
            int index = ResolveIndex(rendererIndex);
            if (features == null) throw new ArgumentNullException(nameof(features));
            var unique = new HashSet<ScriptableRendererFeature>();
            foreach (var feature in features)
                if (feature == null || !_ownedFeatures.Contains(feature) || !unique.Add(feature))
                    throw new InvalidOperationException("Renderer graph requires unique session-owned features.");
            _data[index].rendererFeatures.Clear();
            foreach (var feature in features) _data[index].rendererFeatures.Add(feature);
        }

        public void BindCamera(Camera camera, int rendererIndex = -1)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(LiveRenderPipelineLease));
            if (camera == null) throw new ArgumentNullException(nameof(camera));
            var additional = camera.GetUniversalAdditionalCameraData();
            int original = (int)CameraRendererIndex.GetValue(additional);
            int installed = rendererIndex == -1 ? ResolveIndex(original) : ResolveIndex(rendererIndex);
            if (_cameraIndices.TryGetValue(camera, out var current))
            {
                if (current.installed != installed) throw new InvalidOperationException("Camera renderer already bound differently.");
                return;
            }
            _cameraIndices.Add(camera, (additional, original, installed));
            additional.SetRenderer(installed);
        }

        // Release a dynamic camera before its owner destroys it; leave foreign renderer changes alone.
        public void UnbindCamera(Camera camera)
        {
            if (ReferenceEquals(camera, null) || !_cameraIndices.TryGetValue(camera, out var entry)) return;
            _cameraIndices.Remove(camera);
            if (entry.data != null && (int)CameraRendererIndex.GetValue(entry.data) == entry.installed)
                entry.data.SetRenderer(entry.original);
        }

        public void Install()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(LiveRenderPipelineLease));
            if (_installed) { AssertCurrent(); return; }
            if (_owner == null || _active != null || GraphicsSettings.defaultRenderPipeline != _previousDefault
                || QualitySettings.renderPipeline != _previousQuality)
                throw new InvalidOperationException("Pipeline ownership changed before installation.");
            _active = this;
            _installed = true;
            try
            {
                GraphicsSettings.defaultRenderPipeline = Pipeline;
                QualitySettings.renderPipeline = Pipeline;
            }
            catch { Dispose(); throw; }
        }

        public void AssertCurrent()
        {
            if (!IsInstalled) throw new InvalidOperationException("The live render pipeline was replaced by another owner.");
        }

        // Renderer data can be invalidated independently of its pipeline. URP calls Create again;
        // bound feature state must survive its Dispose/Create cycle or be explicitly rebound by caller.
        public void VisitRenderer(Camera camera, Action<ScriptableRenderer, IReadOnlyList<ScriptableRendererFeature>> visit)
        {
            AssertCurrent();
            if (visit == null) throw new ArgumentNullException(nameof(visit));
            int index = RendererIndex(camera);
            var renderer = Pipeline.GetRenderer(index);
            var features = RuntimeFeatures.GetValue(renderer) as List<ScriptableRendererFeature>;
            if (features == null) throw new InvalidOperationException("Owned renderer feature list is unavailable.");
            visit(renderer, features);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            foreach (var entry in _cameraIndices.Values)
                if (entry.data != null && (int)CameraRendererIndex.GetValue(entry.data) == entry.installed)
                    entry.data.SetRenderer(entry.original);
            _cameraIndices.Clear();
            if (_installed)
            {
                if (GraphicsSettings.defaultRenderPipeline == Pipeline) GraphicsSettings.defaultRenderPipeline = _previousDefault;
                if (QualitySettings.renderPipeline == Pipeline) QualitySettings.renderPipeline = _previousQuality;
                if (ReferenceEquals(_active, this)) _active = null;
                _installed = false;
            }
            if (Pipeline != null) Pipeline.ReleaseOwnedRenderers();
            foreach (var feature in _ownedFeatures)
            {
                if (feature == null) continue;
                feature.Dispose();
                CoreUtils.Destroy(feature);
            }
            _ownedFeatures.Clear();
            foreach (var data in _ownedData) CoreUtils.Destroy(data);
            _ownedData.Clear();
            CoreUtils.Destroy(Pipeline); Pipeline = null;
        }
    }
}
