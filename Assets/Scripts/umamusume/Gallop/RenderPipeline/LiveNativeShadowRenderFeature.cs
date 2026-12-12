using System;
using System.Collections.Generic;
using System.Reflection;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Gallop.RenderPipeline
{
    /// <summary>
    /// October Gallop main/additional shadow submission for an explicitly bound live
    /// session. Replaces only the stock shadow slots in that camera's transient URP14
    /// queue; it does not alter saved renderer assets, Light state or scene materials.
    /// </summary>
    public sealed class LiveNativeShadowRenderFeature : ScriptableRendererFeature
    {
        // GallopRenderer.ctor0x512F4DD/0x512F512 creates BOTH at50, main first.
        public const int NativeShadowEvent = 50;
        static readonly FieldInfo QueueField = typeof(ScriptableRenderer).GetField("m_ActiveRenderPassQueue", BindingFlags.Instance | BindingFlags.NonPublic);
        static readonly FieldInfo ModeField = typeof(UniversalRenderer).GetField("m_RenderingMode", BindingFlags.Instance | BindingFlags.NonPublic);
        static readonly Type MainShadowPassType = typeof(UniversalRenderer).Assembly.GetType("UnityEngine.Rendering.Universal.Internal.MainLightShadowCasterPass");
        static readonly Type AdditionalShadowPassType = typeof(UniversalRenderer).Assembly.GetType("UnityEngine.Rendering.Universal.Internal.AdditionalLightsShadowCasterPass");

        static readonly int IdMatrixV = Shader.PropertyToID("unity_MatrixV");
        static readonly int IdMatrixInvV = Shader.PropertyToID("unity_MatrixInvV");
        static readonly int IdMatrixVP = Shader.PropertyToID("unity_MatrixVP");
        static readonly int IdMatrixProj = Shader.PropertyToID("glstate_matrix_projection");
        static readonly int IdMainLightShadowParams = Shader.PropertyToID("_MainLightShadowParams");
        static readonly int IdMainLightShadowmapSize = Shader.PropertyToID("_MainLightShadowmapSize");
        static readonly int IdAdditionalShadowmapSize = Shader.PropertyToID("_AdditionalShadowmapSize");
        static readonly int IdAdditionalLightsCount = Shader.PropertyToID("_AdditionalLightsCount");
        static readonly int IdShadowBias = Shader.PropertyToID("_ShadowBias");
        static readonly int IdLightDirection = Shader.PropertyToID("_LightDirection");
        static readonly int IdLightPosition = Shader.PropertyToID("_LightPosition");
        static readonly int IdCascadeShadowSplitSphereRadii = Shader.PropertyToID("_CascadeShadowSplitSphereRadii");
        static readonly int IdCascadeShadowSplitSpheres0 = Shader.PropertyToID("_CascadeShadowSplitSpheres0");
        static readonly int IdCascadeShadowSplitSpheres1 = Shader.PropertyToID("_CascadeShadowSplitSpheres1");
        static readonly int IdCascadeShadowSplitSpheres2 = Shader.PropertyToID("_CascadeShadowSplitSpheres2");
        static readonly int IdCascadeShadowSplitSpheres3 = Shader.PropertyToID("_CascadeShadowSplitSpheres3");
        static readonly int IdShadowOffset0 = Shader.PropertyToID("_ShadowOffset0");
        static readonly int IdShadowOffset1 = Shader.PropertyToID("_ShadowOffset1");
        static readonly int IdShadowOffset2 = Shader.PropertyToID("_ShadowOffset2");
        static readonly int IdShadowOffset3 = Shader.PropertyToID("_ShadowOffset3");
        static readonly int IdAdditionalShadowOffset0 = Shader.PropertyToID("_AdditionalShadowOffset0");
        static readonly int IdAdditionalShadowOffset1 = Shader.PropertyToID("_AdditionalShadowOffset1");
        static readonly int IdAdditionalShadowOffset2 = Shader.PropertyToID("_AdditionalShadowOffset2");
        static readonly int IdAdditionalShadowOffset3 = Shader.PropertyToID("_AdditionalShadowOffset3");
        static readonly int IdMainLightShadowmapTexture = Shader.PropertyToID("_MainLightShadowmapTexture");
        static readonly int IdAdditionalLightsShadowmapTexture = Shader.PropertyToID("_AdditionalLightsShadowmapTexture");
        static readonly int IdLightTexture0 = Shader.PropertyToID("_LightTexture0");
        static readonly int IdMainLightShadowSliceUvRanges = Shader.PropertyToID("_MainLightShadowSliceUvRanges");
        static readonly int IdAdditionalShadowParams = Shader.PropertyToID("_AdditionalShadowParams");
        static readonly int IdAdditionalShadowSliceUvRanges = Shader.PropertyToID("_AdditionalShadowSliceUvRanges");
        static readonly int IdAdditionalLightsPosition = Shader.PropertyToID("_AdditionalLightsPosition");
        static readonly int IdMainLightWorldToShadow = Shader.PropertyToID("_MainLightWorldToShadow");
        static readonly int IdAdditionalLightsWorldToShadow = Shader.PropertyToID("_AdditionalLightsWorldToShadow");
        static readonly int IdAdditionalLightsWorldToLight = Shader.PropertyToID("_AdditionalLightsWorldToLight");
        static readonly int IdCustomLightIndices = Shader.PropertyToID("_CustomLightIndices");
        readonly Dictionary<Camera, Work> cameras = new Dictionary<Camera, Work>();
        LiveNativeShadowSession session;
        public void Bind(LiveNativeShadowSession value)
        {
            if (value == null || value.IsDisposed) throw new ArgumentException("Supply an alive native shadow session.", nameof(value));
            Unbind(); session = value; session.CameraReleased += Release;
        }
        public void Unbind()
        {
            if (session != null) session.CameraReleased -= Release;
            DisposeWork(); session = null;
        }
        public override void Create() => DisposeWork();
        protected override void Dispose(bool disposing) => DisposeWork();
        void OnDestroy() => Unbind();
        void DisposeWork() { foreach (var work in cameras.Values) work.Dispose(); cameras.Clear(); }
        void Release(Camera camera) { if (cameras.TryGetValue(camera, out var work)) { cameras.Remove(camera); work.Dispose(); } }
        bool Alive(Work work) => session != null && session.Alive(work.Registration) && !work.Disposed;

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data)
        {
            Camera camera = data.cameraData.camera;
            if (data.cameraData.cameraType != CameraType.Game || session == null || !session.TryGet(camera, out var registration, out var parameters))
            { if (camera != null) Release(camera); return; }
            if (!(renderer is UniversalRenderer) || QueueField == null || ModeField == null
                || (RenderingMode)ModeField.GetValue(renderer) != RenderingMode.Forward)
                throw new NotSupportedException("Native shadow integration requires the verified URP14 Forward UniversalRenderer queue.");
            if (camera.targetTexture != null && camera.targetTexture.format == RenderTextureFormat.Depth)
                throw new NotSupportedException("Native scene shadows cannot use URP's depth-only-camera shortcut.");
            if (camera.stereoEnabled || data.cameraData.cameraTargetDescriptor.dimension != TextureDimension.Tex2D)
                throw new NotSupportedException("Native shadow ownership requires an explicitly decoded non-XR2D camera.");
            if (!cameras.TryGetValue(camera, out var work) || !ReferenceEquals(work.Registration, registration))
            { work?.Dispose(); work = new Work(this, registration); cameras[camera] = work; }
            work.Parameters = parameters;
            work.Prepare(ref data);
            // Enqueue even when disabled: explicit clear keywords/receiver constants must
            // not inherit another camera's shadows. No synthetic white-texture fallback.
            renderer.EnqueuePass(work.Main);
            renderer.EnqueuePass(work.Additional);
        }
        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData data)
        {
            if (!cameras.TryGetValue(data.cameraData.camera, out var work) || !Alive(work)) return;
            var queue = QueueField?.GetValue(renderer) as List<ScriptableRenderPass>;
            if (queue == null) throw new NotSupportedException("Native shadow renderer queue is unavailable.");
            int ownMain = 0, ownAdditional = 0;
            foreach (var pass in queue) { if (ReferenceEquals(pass, work.Main)) ownMain++; if (ReferenceEquals(pass, work.Additional)) ownAdditional++; }
            if (ownMain != 1 || ownAdditional != 1) throw new InvalidOperationException("Native shadow queue has duplicate or missing owned passes.");
            // URP appends its stock shadow passes after feature.AddRenderPasses. Removing
            // just those two entries retains native culling/lighting setup, unlike turning
            // pipeline shadow support off (which would disable culling before this owner).
            for (int i = queue.Count - 1; i >= 0; i--)
            {
                var passType = queue[i].GetType();
                if (ReferenceEquals(passType, MainShadowPassType) || ReferenceEquals(passType, AdditionalShadowPassType))
                    queue.RemoveAt(i);
            }
            queue.Remove(work.Main); queue.Remove(work.Additional);
            int insertion = -1;
            for (int i = 0; i < queue.Count; i++)
                if ((int)queue[i].renderPassEvent >= NativeShadowEvent) { insertion = i; break; }
            if (insertion < 0) insertion = queue.Count;
            queue.Insert(insertion, work.Main); queue.Insert(insertion + 1, work.Additional);
        }
        public bool TryGetReport(Camera camera, out Report report)
        {
            report = null;
            if (camera == null || !cameras.TryGetValue(camera, out var work) || !Alive(work)) return false;
            report = work.LastReport; return report != null;
        }
        public sealed class Report
        {
            public int MainSlices { get; internal set; }
            public int AdditionalSlices { get; internal set; }
            public int AdditionalLightCount { get; internal set; }
            public int RejectedSlices { get; internal set; }
            public int AtlasScale { get; internal set; }
            public Vector2Int MainSize { get; internal set; }
            public Vector2Int AdditionalSize { get; internal set; }
            public int DrawShadowsCalls { get; internal set; }
            internal void Reset()
            {
                MainSlices = AdditionalSlices = AdditionalLightCount = RejectedSlices = AtlasScale = DrawShadowsCalls = 0;
                MainSize = AdditionalSize = Vector2Int.zero;
            }
        }
        struct Slice
        {
            internal int VisibleIndex, AdditionalIndex, Face;
            internal ShadowSliceData Data;
            internal VisibleLight Light;
        }
        sealed class Work : IDisposable
        {
            internal readonly LiveNativeShadowRenderFeature Owner;
            internal readonly LiveNativeShadowSession.Registration Registration;
            internal readonly MainPass Main;
            internal readonly AdditionalPass Additional;
            internal LiveNativeShadowCameraParameters Parameters;
            internal bool Disposed;
            internal Report LastReport;
            internal readonly List<Slice> MainSlices = new List<Slice>(4);
            internal readonly List<Slice> AdditionalSlices = new List<Slice>(16);
            internal readonly List<LiveNativeShadowAtlas.LightRequest> ScratchRequests = new List<LiveNativeShadowAtlas.LightRequest>(16);
            internal readonly List<Vector4> ScratchBias = new List<Vector4>(32);
            internal int[] ScratchAdditional = Array.Empty<int>();
            internal Matrix4x4[] MainMatrices = new Matrix4x4[5];
            internal Vector4[] CascadeSpheres = new Vector4[4], MainUv = new Vector4[4];
            internal Matrix4x4[] AdditionalMatrices, WorldToLight;
            internal Vector4[] AdditionalParameters, AdditionalUv, LightPositions;
            internal float[] CustomIndices;
            internal RTHandle MainTargetHandle, AdditionalTargetHandle;
            internal RenderTexture MainTarget => MainTargetHandle?.rt;
            internal RenderTexture AdditionalTarget => AdditionalTargetHandle?.rt;
            internal bool MainReady, AdditionalReady, MainSoft, AdditionalSoft;
            internal Vector4 MainReceiver;
            internal CullingResults Culling;
            readonly Snapshot snapshot = new Snapshot();
            internal Snapshot Saved;
            internal Work(LiveNativeShadowRenderFeature owner, LiveNativeShadowSession.Registration registration)
            { Owner = owner; Registration = registration; Main = new MainPass(this); Additional = new AdditionalPass(this); }

            internal void Prepare(ref RenderingData data)
            {
                if (Saved != null) throw new InvalidOperationException("Previous native shadow camera did not complete cleanup.");
                MainSlices.Clear(); AdditionalSlices.Clear(); MainReady = AdditionalReady = MainSoft = AdditionalSoft = false;
                if (LastReport == null) LastReport = new Report(); else LastReport.Reset();
                MainReceiver = Vector4.zero;
                Culling = data.cullResults;
                Array.Clear(MainMatrices, 0, MainMatrices.Length); Array.Clear(CascadeSpheres, 0, CascadeSpheres.Length); Array.Clear(MainUv, 0, MainUv.Length);
                int lightCapacity = Parameters.NativeMaxVisibleAdditionalLights + 1;
                int sliceCapacity = LiveNativeShadowMath.SliceCapacity(Parameters.NativeMaxVisibleAdditionalLights);
                int uvCapacity = Math.Max(lightCapacity, LiveNativeShadowMath.ShaderAdditionalCapacity);
                if (AdditionalMatrices == null || AdditionalMatrices.Length != sliceCapacity) AdditionalMatrices = new Matrix4x4[sliceCapacity];
                else Array.Clear(AdditionalMatrices, 0, AdditionalMatrices.Length);
                if (WorldToLight == null || WorldToLight.Length != sliceCapacity) WorldToLight = new Matrix4x4[sliceCapacity];
                else Array.Clear(WorldToLight, 0, WorldToLight.Length);
                if (AdditionalParameters == null || AdditionalParameters.Length != lightCapacity) AdditionalParameters = new Vector4[lightCapacity];
                if (AdditionalUv == null || AdditionalUv.Length != uvCapacity) AdditionalUv = new Vector4[uvCapacity];
                if (LightPositions == null || LightPositions.Length != Parameters.NativeMaxVisibleAdditionalLights)
                    LightPositions = new Vector4[Parameters.NativeMaxVisibleAdditionalLights];
                else Array.Clear(LightPositions, 0, LightPositions.Length);
                if (CustomIndices == null || CustomIndices.Length != Parameters.NativeMaxPerObjectAdditionalLights)
                    CustomIndices = new float[Parameters.NativeMaxPerObjectAdditionalLights];
                else Array.Clear(CustomIndices, 0, CustomIndices.Length);
                for (int i = 0; i < AdditionalParameters.Length; i++) AdditionalParameters[i] = new Vector4(0, 0, 0, -1);
                for (int i = 0; i < AdditionalUv.Length; i++) AdditionalUv[i] = new Vector4(0, 1, 0, 1);
                if (!Parameters.Enabled) return;
                PrepareMain(ref data);
                PrepareAdditional(ref data);
            }
            void PrepareMain(ref RenderingData data)
            {
                int index = data.lightData.mainLightIndex;
                if (index < 0 || index >= data.lightData.visibleLights.Length) return;
                var light = data.lightData.visibleLights[index];
                if (light.light == null) throw new InvalidOperationException("Native main visible light has no authored Unity Light.");
                MainReceiver = LiveNativeShadowMath.DistanceFade(light.light.shadowStrength,
                    Parameters.SupportsSoft && light.light.shadows == LightShadows.Soft, Parameters.MaxShadowDistance, Registration.Camera.farClipPlane);
                if (!Parameters.SupportsMain || light.light.shadows == LightShadows.None || !Culling.GetShadowCasterBounds(index, out _)) return;
                if (light.lightType != LightType.Directional) throw new InvalidOperationException("Native main shadow owner requires the selected directional main light.");
                int count = Parameters.CascadeCount;
                int width = Parameters.MainAtlasWidth, height = count == 2 ? Parameters.MainAtlasHeight / 2 : Parameters.MainAtlasHeight;
                int resolution = ShadowUtils.GetMaxTileResolutionInAtlas(Parameters.MainAtlasWidth, Parameters.MainAtlasHeight, count);
                var shadow = data.shadowData;
                shadow.mainLightShadowCascadesCount = count; shadow.mainLightShadowCascadesSplit = Parameters.CascadeSplit;
                for (int cascade = 0; cascade < count; cascade++)
                {
                    if (!ShadowUtils.ExtractDirectionalLightMatrix(ref Culling, ref shadow, index, cascade, width, height, resolution,
                        light.light.shadowNearPlane, out Vector4 sphere, out ShadowSliceData slice))
                    { MainSlices.Clear(); return; }
                    // Native Gallop receiver retains the pre-offset culling sphere. Native
                    // Execute applies offsets after directional extraction, not reculling.
                    CascadeSpheres[cascade] = sphere;
                    if (Parameters.CascadeOffset != null)
                    {
                        if (Parameters.CascadeOffset.Count < count) throw new InvalidOperationException("Incomplete native cascade offset arrays.");
                        LiveNativeShadowMath.OffsetCascade(ref slice.viewMatrix, ref slice.projectionMatrix, Parameters.CascadeOffset, cascade);
                        slice.shadowTransform = LiveNativeShadowMath.ShadowTransform(slice.projectionMatrix, slice.viewMatrix, SystemInfo.usesReversedZBuffer);
                        if (count > 1) slice.shadowTransform = LiveNativeShadowMath.AtlasTransform(slice.shadowTransform,
                            new RectInt(slice.offsetX, slice.offsetY, slice.resolution, slice.resolution), width, height);
                    }
                    MainMatrices[cascade] = slice.shadowTransform;
                    MainUv[cascade] = LiveNativeShadowMath.SliceUv(new RectInt(slice.offsetX, slice.offsetY, resolution, resolution), width, height);
                    MainSlices.Add(new Slice { VisibleIndex = index, Light = light, Data = slice });
                }
                var empty = Matrix4x4.zero; empty.m22 = SystemInfo.usesReversedZBuffer ? 1 : 0;
                for (int i = count; i < MainMatrices.Length; i++) MainMatrices[i] = empty;
                EnsureTarget(ref MainTargetHandle, width, height, "Live.NativeMainShadow");
                MainReady = true; MainSoft = Parameters.SupportsSoft && light.light.shadows == LightShadows.Soft;
                LastReport.MainSlices = MainSlices.Count; LastReport.MainSize = new Vector2Int(width, height);
            }
            void PrepareAdditional(ref RenderingData data)
            {
                var visible = data.lightData.visibleLights;
                int main = data.lightData.mainLightIndex;
                var requests = ScratchRequests; requests.Clear();
                if (ScratchAdditional.Length < visible.Length) ScratchAdditional = new int[Math.Max(visible.Length, 32)];
                var additional = ScratchAdditional;
                for (int i = 0; i < visible.Length; i++) additional[i] = -1;
                int count = 0;
                for (int i = 0; i < visible.Length; i++)
                {
                    if (i == main) { additional[i] = -1; continue; }
                    if (count >= Parameters.NativeMaxVisibleAdditionalLights) break;
                    int ai = count++; additional[i] = ai;
                    if (ai < CustomIndices.Length) CustomIndices[ai] = ai; // Native traversal order0x50FB57x, no song/name selection.
                    var light = visible[i]; Vector4 position = light.localToWorldMatrix.GetColumn(3); position.w = light.lightType == LightType.Directional ? 0 : 1;
                    if (light.lightType == LightType.Directional) { position = -light.localToWorldMatrix.GetColumn(2); position.w = 0; }
                    LightPositions[ai] = position;
                    if (!Parameters.SupportsAdditional || !LiveNativeShadowMath.IsCaster(light.light, light.lightType, false)) continue;
                    int slices = LiveNativeShadowMath.SliceCount(light.lightType); if (slices == 0) continue;
                    int resolution = LiveNativeShadowMath.RequestedResolution(light.light, light.lightType, Parameters.NativeDefaultShadowResolution, SystemInfo.graphicsMemorySize);
                    if (resolution <= 0) throw new InvalidOperationException("Native light requests unsupported shadow resolution.");
                    requests.Add(new LiveNativeShadowAtlas.LightRequest(i, resolution, light.light.shadows == LightShadows.Soft,
                        light.lightType == LightType.Point, (Registration.Camera.transform.position - light.light.transform.position).sqrMagnitude));
                }
                LastReport.AdditionalLightCount = count;
                if (!Parameters.SupportsAdditional || requests.Count == 0) return;
                var atlas = LiveNativeShadowAtlas.Build(requests, Parameters.AdditionalAtlasWidth, Parameters.NativeMaxVisibleAdditionalLights);
                LastReport.RejectedSlices = atlas.RemovedSlices; LastReport.AtlasScale = atlas.Scale;
                if (!atlas.Fits) throw new InvalidOperationException("Native shadow atlas cannot fit its admitted minimum-resolution slices.");
                if (atlas.Slices.Count == 0) return;
                int globalSlice = 0;
                for (int i = 0; i < visible.Length; i++)
                {
                    if (i == main) continue;
                    int ai = additional[i]; if (ai < 0 || ai >= count) continue;
                    var light = visible[i]; int faces = LiveNativeShadowMath.SliceCount(light.lightType);
                    if (!LiveNativeShadowMath.IsCaster(light.light, light.lightType, false) || !Culling.GetShadowCasterBounds(i, out _)) continue;
                    if (!atlas.TryGet(i, 0, out _) || globalSlice + faces > atlas.Slices.Count) continue;
                    // Pinned compiled receiver UBO is256 slots. Refuse an out-of-range
                    // shader address rather than silently wrap/drop or claim valid parity.
                    if (globalSlice + faces > LiveNativeShadowMath.ShaderAdditionalCapacity)
                        throw new NotSupportedException("Native admitted shadow slices exceed the pinned receiver's256-matrix UBO; an exact larger variant is required.");
                    int first = globalSlice;
                    int listStart = AdditionalSlices.Count;
                    bool completeCube = true;
                    for (int face = 0; face < faces; face++)
                    {
                        if (!atlas.TryGet(i, face, out var allocation)) throw new InvalidOperationException("Incomplete native point-light shadow cube allocation.");
                        bool extracted; Matrix4x4 view, projection; ShadowSplitData split;
                        if (light.lightType == LightType.Point)
                        {
                            extracted = Culling.ComputePointShadowMatricesAndCullingPrimitives(i, (CubemapFace)face, 0, out view, out projection, out split);
                            // Gallop0x50F8480 matches native spot orientation, point FOV bias0.
                            view.m10 = -view.m10; view.m11 = -view.m11; view.m12 = -view.m12; view.m13 = -view.m13;
                        }
                        else extracted = Culling.ComputeSpotShadowMatricesAndCullingPrimitives(i, out view, out projection, out split);
                        if (!extracted) { completeCube = false; break; }
                        var matrix = LiveNativeShadowMath.AtlasTransform(LiveNativeShadowMath.ShadowTransform(projection, view, SystemInfo.usesReversedZBuffer), allocation.Rect, atlas.Width, atlas.Height);
                        var slice = new ShadowSliceData { viewMatrix = view, projectionMatrix = projection, shadowTransform = matrix,
                            splitData = split, offsetX = allocation.Rect.x, offsetY = allocation.Rect.y, resolution = allocation.Rect.width };
                        AdditionalMatrices[globalSlice] = matrix;
                        AdditionalUv[globalSlice] = LiveNativeShadowMath.SliceUv(allocation.Rect, atlas.Width, atlas.Height);
                        bool soft = Parameters.SupportsSoft && light.light.shadows == LightShadows.Soft;
                        AdditionalParameters[ai] = new Vector4(light.light.shadowStrength, soft ? 1 : 0, light.lightType == LightType.Point ? 1 : 0, first);
                        if (light.lightType == LightType.Spot) WorldToLight[ai] = LiveNativeShadowMath.SpotWorldToLight(light.light.transform.worldToLocalMatrix, light.spotAngle, light.range);
                        AdditionalSlices.Add(new Slice { VisibleIndex = i, AdditionalIndex = ai, Face = face, Light = light, Data = slice });
                        globalSlice++; AdditionalSoft |= soft;
                    }
                    if (!completeCube)
                    {
                        AdditionalSlices.RemoveRange(listStart, AdditionalSlices.Count - listStart);
                        for (int slot = first; slot < globalSlice; slot++) { AdditionalMatrices[slot] = Matrix4x4.zero; AdditionalUv[slot] = Vector4.zero; }
                        globalSlice = first; AdditionalParameters[ai] = new Vector4(0, 0, 0, -1);
                        throw new InvalidOperationException("Native culling did not produce a complete admitted punctual shadow; refusing a partial cube receiver.");
                    }
                }
                if (AdditionalSlices.Count == 0) return;
                EnsureTarget(ref AdditionalTargetHandle, atlas.Width, atlas.Height, "Live.NativeAdditionalShadow");
                AdditionalReady = true; LastReport.AdditionalSlices = AdditionalSlices.Count; LastReport.AdditionalSize = new Vector2Int(atlas.Width, atlas.Height);
            }
            internal void Capture()
            {
                if (Saved == null) { snapshot.Capture(); Saved = snapshot; }
            }
            internal void UploadMain(CommandBuffer cmd)
            {
                CoreUtils.SetKeyword(cmd, "_MAIN_LIGHT_SHADOWS", MainReady);
                CoreUtils.SetKeyword(cmd, "_MAIN_LIGHT_SHADOWS_CASCADE", MainReady && MainSlices.Count > 1);
                CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT", MainSoft || AdditionalSoft);
                cmd.SetGlobalVector(IdMainLightShadowParams, MainReady || AdditionalReady ? MainReceiver : Vector4.zero);
                cmd.SetGlobalMatrixArray(IdMainLightWorldToShadow, MainMatrices);
                cmd.SetGlobalTexture(IdMainLightShadowmapTexture, MainReady ? MainTarget : null);
                if (!MainReady) return;
                cmd.SetGlobalVector(IdCascadeShadowSplitSpheres0, CascadeSpheres[0]);
                cmd.SetGlobalVector(IdCascadeShadowSplitSpheres1, CascadeSpheres[1]);
                cmd.SetGlobalVector(IdCascadeShadowSplitSpheres2, CascadeSpheres[2]);
                cmd.SetGlobalVector(IdCascadeShadowSplitSpheres3, CascadeSpheres[3]);
                cmd.SetGlobalVector(IdCascadeShadowSplitSphereRadii, new Vector4(CascadeSpheres[0].w * CascadeSpheres[0].w,
                    CascadeSpheres[1].w * CascadeSpheres[1].w, CascadeSpheres[2].w * CascadeSpheres[2].w, CascadeSpheres[3].w * CascadeSpheres[3].w));
                cmd.SetGlobalVectorArray(IdMainLightShadowSliceUvRanges, MainUv);
                UploadFilter(cmd, false, MainTarget.width, MainTarget.height, Parameters.SupportsBoxFilter);
                cmd.SetGlobalVector(IdMainLightShadowmapSize, new Vector4(1f / MainTarget.width, 1f / MainTarget.height, MainTarget.width, MainTarget.height));
            }
            internal void UploadAdditional(CommandBuffer cmd)
            {
                CoreUtils.SetKeyword(cmd, "_ADDITIONAL_LIGHT_SHADOWS", AdditionalReady);
                CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT", MainSoft || AdditionalSoft);
                cmd.SetGlobalVectorArray(IdAdditionalShadowParams, AdditionalParameters);
                cmd.SetGlobalVectorArray(IdAdditionalShadowSliceUvRanges, AdditionalUv);
                cmd.SetGlobalMatrixArray(IdAdditionalLightsWorldToShadow, AdditionalMatrices);
                cmd.SetGlobalMatrixArray(IdAdditionalLightsWorldToLight, WorldToLight);
                cmd.SetGlobalFloatArray(IdCustomLightIndices, CustomIndices);
                cmd.SetGlobalTexture(IdAdditionalLightsShadowmapTexture, AdditionalReady ? AdditionalTarget : null);
                if (!AdditionalReady) return;
                cmd.SetGlobalTexture(IdLightTexture0, Parameters.SoftTexture);
                // Native ForwardLights uses this same visible-light traversal; keep its
                // per-object max count (not total visible count) and index map untouched.
                // It runs before event50 in verified URP14 ScriptableRenderer.Execute.
                cmd.SetGlobalVector(IdMainLightShadowParams, MainReceiver);
                UploadFilter(cmd, true, Parameters.AdditionalAtlasWidth, Parameters.AdditionalAtlasHeight, Parameters.SupportsBoxFilter);
                // Native0x50F9F6F uses requested ShadowData dimensions, even after occupied-POT shrink.
                cmd.SetGlobalVector(IdAdditionalShadowmapSize, new Vector4(1f / Parameters.AdditionalAtlasWidth,
                    1f / Parameters.AdditionalAtlasHeight, Parameters.AdditionalAtlasWidth, Parameters.AdditionalAtlasHeight));
            }
            static void UploadFilter(CommandBuffer cmd, bool additional, int width, int height, bool box)
            {
                if (!box) return;
                float x = .5f / width, y = .5f / height;
                if (additional)
                {
                    cmd.SetGlobalVector(IdAdditionalShadowOffset0, new Vector4(-x, -y, 0, 0));
                    cmd.SetGlobalVector(IdAdditionalShadowOffset1, new Vector4(x, -y, 0, 0));
                    cmd.SetGlobalVector(IdAdditionalShadowOffset2, new Vector4(-x, y, 0, 0));
                    cmd.SetGlobalVector(IdAdditionalShadowOffset3, new Vector4(x, y, 0, 0));
                }
                else
                {
                    cmd.SetGlobalVector(IdShadowOffset0, new Vector4(-x, -y, 0, 0));
                    cmd.SetGlobalVector(IdShadowOffset1, new Vector4(x, -y, 0, 0));
                    cmd.SetGlobalVector(IdShadowOffset2, new Vector4(-x, y, 0, 0));
                    cmd.SetGlobalVector(IdShadowOffset3, new Vector4(x, y, 0, 0));
                }
            }
            internal void Cleanup(CommandBuffer cmd)
            {
                Saved?.Restore(cmd); Saved = null;
            }
            static void EnsureTarget(ref RTHandle targetHandle, int width, int height, string name)
            {
                var target = targetHandle?.rt;
                if (target != null && target.width == width && target.height == height && target.IsCreated()) return;
                // Core14.0.12 RTHandleSystem.Alloc(RenderTexture) stores m_RT;
                // RTHandle.Release destroys it. Keep exactly one owner on resize/dispose.
                RTHandles.Release(targetHandle); targetHandle = null;
                if (!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Shadowmap)) throw new NotSupportedException("Native comparison shadow target unsupported.");
                var descriptor = new RenderTextureDescriptor(width, height, GraphicsFormat.None,
                    GraphicsFormatUtility.GetDepthStencilFormat(LiveNativeShadowMath.ShadowDepthBits, 0))
                    { shadowSamplingMode = ShadowSamplingMode.CompareDepths, msaaSamples = 1 };
                target = new RenderTexture(descriptor) { name = name, filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
                try
                {
                    if (!target.Create()) throw new InvalidOperationException("Native shadow target allocation failed.");
                    targetHandle = RTHandles.Alloc(target);
                }
                catch
                {
                    CoreUtils.Destroy(target);
                    throw;
                }
            }
            public void Dispose()
            {
                if (Disposed) return; Disposed = true;
                if (Saved != null) { using (var cmd = new CommandBuffer()) { Cleanup(cmd); Graphics.ExecuteCommandBuffer(cmd); } }
                if (MainTargetHandle != null) { RTHandles.Release(MainTargetHandle); MainTargetHandle = null; }
                if (AdditionalTargetHandle != null) { RTHandles.Release(AdditionalTargetHandle); AdditionalTargetHandle = null; }
                MainSlices.Clear(); AdditionalSlices.Clear();
            }
        }
        sealed class MainPass : ScriptableRenderPass
        {
            readonly Work work;
            internal MainPass(Work value) { work = value; renderPassEvent = (RenderPassEvent)NativeShadowEvent; }
            public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData data)
            {
                if (work.MainReady && work.MainTargetHandle != null) { ConfigureTarget(work.MainTargetHandle); ConfigureClear(ClearFlag.All, Color.black); }
            }
            public override void Execute(ScriptableRenderContext context, ref RenderingData data)
            {
                if (!work.Owner.Alive(work)) return;
                work.Capture(); var cmd = CommandBufferPool.Get("Live.NativeMainShadow");
                try
                {
                    if (work.MainSlices.Count > 0)
                        PopulateBiasList(work.ScratchBias, data.lightData.visibleLights, work.Parameters.Bias);
                    for (int s = 0; s < work.MainSlices.Count; s++)
                    {
                        var item = work.MainSlices[s];
                        var light = item.Light; var slice = item.Data; var shadow = data.shadowData;
                        // Native main calls engine ShadowUtils.GetShadowBias0x5BF0370;
                        // supply the exact authored effective bias rather than URP asset defaults.
                        shadow.bias = work.ScratchBias;
                        shadow.supportsSoftShadows = work.Parameters.SupportsSoft;
                        Vector4 bias = ShadowUtils.GetShadowBias(ref light, item.VisibleIndex, ref shadow, slice.projectionMatrix, slice.resolution);
                        ShadowUtils.SetupShadowCasterConstantBuffer(cmd, ref light, bias);
                        CoreUtils.SetKeyword(cmd, "_CASTING_PUNCTUAL_LIGHT_SHADOW", false);
                        // URP14.0.12 MainLightShadowCasterPass uses orthographic batch culling for directional cascades.
                        var settings = new ShadowDrawingSettings(work.Culling, item.VisibleIndex, BatchCullingProjectionType.Orthographic) { splitData = slice.splitData };
                        ShadowUtils.RenderShadowSlice(cmd, ref context, ref slice, ref settings, slice.projectionMatrix, slice.viewMatrix);
                        work.LastReport.DrawShadowsCalls++;
                    }
                    work.UploadMain(cmd); context.ExecuteCommandBuffer(cmd);
                }
                finally { CommandBufferPool.Release(cmd); }
            }
        }
        sealed class AdditionalPass : ScriptableRenderPass
        {
            readonly Work work;
            internal AdditionalPass(Work value) { work = value; renderPassEvent = (RenderPassEvent)NativeShadowEvent; }
            public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData data)
            {
                if (work.AdditionalReady && work.AdditionalTargetHandle != null) { ConfigureTarget(work.AdditionalTargetHandle); ConfigureClear(ClearFlag.All, Color.black); }
            }
            public override void Execute(ScriptableRenderContext context, ref RenderingData data)
            {
                if (!work.Owner.Alive(work)) return;
                work.Capture(); var cmd = CommandBufferPool.Get("Live.NativeAdditionalShadow");
                try
                {
                    for (int s = 0; s < work.AdditionalSlices.Count; s++)
                    {
                        var item = work.AdditionalSlices[s];
                        var light = item.Light; var slice = item.Data;
                        Vector4 bias = LiveNativeShadowMath.AdditionalBias(light.lightType, light.range, light.spotAngle,
                            slice.projectionMatrix, slice.resolution, work.Parameters.Bias(light.light), work.Parameters.SupportsSoft && light.light.shadows == LightShadows.Soft);
                        ShadowUtils.SetupShadowCasterConstantBuffer(cmd, ref light, bias);
                        CoreUtils.SetKeyword(cmd, "_CASTING_PUNCTUAL_LIGHT_SHADOW", true);
                        var settings = new ShadowDrawingSettings(work.Culling, item.VisibleIndex, BatchCullingProjectionType.Perspective) { splitData = slice.splitData };
                        ShadowUtils.RenderShadowSlice(cmd, ref context, ref slice, ref settings);
                        work.LastReport.DrawShadowsCalls++;
                    }
                    work.UploadAdditional(cmd); context.ExecuteCommandBuffer(cmd);
                }
                finally { CommandBufferPool.Release(cmd); }
            }
            public override void OnCameraCleanup(CommandBuffer cmd) => work.Cleanup(cmd);
        }
        static void PopulateBiasList(List<Vector4> result, NativeArray<VisibleLight> lights, Func<Light, Vector2> resolve)
        {
            result.Clear();
            if (result.Capacity < lights.Length) result.Capacity = lights.Length;
            for (int i = 0; i < lights.Length; i++)
            {
                Vector2 v = lights[i].light == null ? Vector2.zero : resolve(lights[i].light);
                result.Add(new Vector4(v.x, v.y, 0, 0));
            }
        }

        // Global GPU state is borrowed for the duration of one camera and restored by
        // its cleanup pass. Snapshot is session-owned, not a standalone static override.
        sealed class Snapshot
        {
            static readonly Vector4[] EmptyVec4 = new Vector4[4];
            static readonly Vector4[] EmptyVec257 = new Vector4[257];
            static readonly Vector4[] EmptyAdditionalParams257 = CreateDefaultAdditionalParams();
            static readonly Matrix4x4[] EmptyMat5 = new Matrix4x4[5];
            static readonly Matrix4x4[] EmptyMat545 = new Matrix4x4[545];
            static readonly float[] EmptyFloat8 = new float[8];

            static Vector4[] CreateDefaultAdditionalParams()
            {
                var arr = new Vector4[257];
                for (int i = 0; i < arr.Length; i++) arr[i] = new Vector4(0, 0, 0, -1);
                return arr;
            }

            Matrix4x4 matrixV, matrixInvV, matrixVP, matrixProj;
            Vector4 mainShadowParams, mainShadowmapSize, additionalShadowmapSize, additionalLightsCount;
            Vector4 shadowBias, lightDirection, lightPosition, cascadeSplitRadii;
            Vector4 shadowOffset0, shadowOffset1, shadowOffset2, shadowOffset3;
            Vector4 addShadowOffset0, addShadowOffset1, addShadowOffset2, addShadowOffset3;
            Vector4 cascadeSphere0, cascadeSphere1, cascadeSphere2, cascadeSphere3;
            Texture mainShadowTex, addShadowTex, lightTex0;
            readonly List<Vector4> mainUvRanges = new List<Vector4>(4);
            readonly List<Vector4> addShadowParams = new List<Vector4>(257);
            readonly List<Vector4> addUvRanges = new List<Vector4>(257);
            readonly List<Vector4> addLightPositions = new List<Vector4>(257);
            readonly List<Matrix4x4> mainWorldToShadow = new List<Matrix4x4>(5);
            readonly List<Matrix4x4> addWorldToShadow = new List<Matrix4x4>(545);
            readonly List<Matrix4x4> addWorldToLight = new List<Matrix4x4>(545);
            readonly List<float> customLightIndices = new List<float>(8);
            bool kwMain, kwCascade, kwAdditional, kwSoft, kwPunctual;

            internal void Capture()
            {
                matrixV = Shader.GetGlobalMatrix(IdMatrixV);
                matrixInvV = Shader.GetGlobalMatrix(IdMatrixInvV);
                matrixVP = Shader.GetGlobalMatrix(IdMatrixVP);
                matrixProj = Shader.GetGlobalMatrix(IdMatrixProj);

                mainShadowParams = Shader.GetGlobalVector(IdMainLightShadowParams);
                mainShadowmapSize = Shader.GetGlobalVector(IdMainLightShadowmapSize);
                additionalShadowmapSize = Shader.GetGlobalVector(IdAdditionalShadowmapSize);
                additionalLightsCount = Shader.GetGlobalVector(IdAdditionalLightsCount);
                shadowBias = Shader.GetGlobalVector(IdShadowBias);
                lightDirection = Shader.GetGlobalVector(IdLightDirection);
                lightPosition = Shader.GetGlobalVector(IdLightPosition);
                cascadeSplitRadii = Shader.GetGlobalVector(IdCascadeShadowSplitSphereRadii);

                shadowOffset0 = Shader.GetGlobalVector(IdShadowOffset0);
                shadowOffset1 = Shader.GetGlobalVector(IdShadowOffset1);
                shadowOffset2 = Shader.GetGlobalVector(IdShadowOffset2);
                shadowOffset3 = Shader.GetGlobalVector(IdShadowOffset3);
                addShadowOffset0 = Shader.GetGlobalVector(IdAdditionalShadowOffset0);
                addShadowOffset1 = Shader.GetGlobalVector(IdAdditionalShadowOffset1);
                addShadowOffset2 = Shader.GetGlobalVector(IdAdditionalShadowOffset2);
                addShadowOffset3 = Shader.GetGlobalVector(IdAdditionalShadowOffset3);
                cascadeSphere0 = Shader.GetGlobalVector(IdCascadeShadowSplitSpheres0);
                cascadeSphere1 = Shader.GetGlobalVector(IdCascadeShadowSplitSpheres1);
                cascadeSphere2 = Shader.GetGlobalVector(IdCascadeShadowSplitSpheres2);
                cascadeSphere3 = Shader.GetGlobalVector(IdCascadeShadowSplitSpheres3);

                mainShadowTex = Shader.GetGlobalTexture(IdMainLightShadowmapTexture);
                addShadowTex = Shader.GetGlobalTexture(IdAdditionalLightsShadowmapTexture);
                lightTex0 = Shader.GetGlobalTexture(IdLightTexture0);

                mainUvRanges.Clear(); Shader.GetGlobalVectorArray(IdMainLightShadowSliceUvRanges, mainUvRanges);
                addShadowParams.Clear(); Shader.GetGlobalVectorArray(IdAdditionalShadowParams, addShadowParams);
                addUvRanges.Clear(); Shader.GetGlobalVectorArray(IdAdditionalShadowSliceUvRanges, addUvRanges);
                addLightPositions.Clear(); Shader.GetGlobalVectorArray(IdAdditionalLightsPosition, addLightPositions);

                mainWorldToShadow.Clear(); Shader.GetGlobalMatrixArray(IdMainLightWorldToShadow, mainWorldToShadow);
                addWorldToShadow.Clear(); Shader.GetGlobalMatrixArray(IdAdditionalLightsWorldToShadow, addWorldToShadow);
                addWorldToLight.Clear(); Shader.GetGlobalMatrixArray(IdAdditionalLightsWorldToLight, addWorldToLight);

                customLightIndices.Clear(); Shader.GetGlobalFloatArray(IdCustomLightIndices, customLightIndices);

                kwMain = Shader.IsKeywordEnabled("_MAIN_LIGHT_SHADOWS");
                kwCascade = Shader.IsKeywordEnabled("_MAIN_LIGHT_SHADOWS_CASCADE");
                kwAdditional = Shader.IsKeywordEnabled("_ADDITIONAL_LIGHT_SHADOWS");
                kwSoft = Shader.IsKeywordEnabled("_SHADOWS_SOFT");
                kwPunctual = Shader.IsKeywordEnabled("_CASTING_PUNCTUAL_LIGHT_SHADOW");
            }
            internal void Restore(CommandBuffer cmd)
            {
                cmd.SetGlobalVector(IdMainLightShadowParams, mainShadowParams);
                cmd.SetGlobalVector(IdMainLightShadowmapSize, mainShadowmapSize);
                cmd.SetGlobalVector(IdAdditionalShadowmapSize, additionalShadowmapSize);
                cmd.SetGlobalVector(IdAdditionalLightsCount, additionalLightsCount);
                cmd.SetGlobalVector(IdShadowBias, shadowBias);
                cmd.SetGlobalVector(IdLightDirection, lightDirection);
                cmd.SetGlobalVector(IdLightPosition, lightPosition);
                cmd.SetGlobalVector(IdCascadeShadowSplitSphereRadii, cascadeSplitRadii);

                cmd.SetGlobalVector(IdShadowOffset0, shadowOffset0);
                cmd.SetGlobalVector(IdShadowOffset1, shadowOffset1);
                cmd.SetGlobalVector(IdShadowOffset2, shadowOffset2);
                cmd.SetGlobalVector(IdShadowOffset3, shadowOffset3);
                cmd.SetGlobalVector(IdAdditionalShadowOffset0, addShadowOffset0);
                cmd.SetGlobalVector(IdAdditionalShadowOffset1, addShadowOffset1);
                cmd.SetGlobalVector(IdAdditionalShadowOffset2, addShadowOffset2);
                cmd.SetGlobalVector(IdAdditionalShadowOffset3, addShadowOffset3);
                cmd.SetGlobalVector(IdCascadeShadowSplitSpheres0, cascadeSphere0);
                cmd.SetGlobalVector(IdCascadeShadowSplitSpheres1, cascadeSphere1);
                cmd.SetGlobalVector(IdCascadeShadowSplitSpheres2, cascadeSphere2);
                cmd.SetGlobalVector(IdCascadeShadowSplitSpheres3, cascadeSphere3);

                cmd.SetGlobalTexture(IdMainLightShadowmapTexture, mainShadowTex);
                cmd.SetGlobalTexture(IdAdditionalLightsShadowmapTexture, addShadowTex);
                cmd.SetGlobalTexture(IdLightTexture0, lightTex0);

                // Unity cannot reset a global array to length0. Neutralize the previously
                // absent storage rather than leave stale shadow transforms/indices visible
                // to another camera; all admission keywords and params are restored too.
                if (mainUvRanges.Count > 0) cmd.SetGlobalVectorArray(IdMainLightShadowSliceUvRanges, mainUvRanges);
                else cmd.SetGlobalVectorArray(IdMainLightShadowSliceUvRanges, EmptyVec4);

                if (addShadowParams.Count > 0) cmd.SetGlobalVectorArray(IdAdditionalShadowParams, addShadowParams);
                else cmd.SetGlobalVectorArray(IdAdditionalShadowParams, EmptyAdditionalParams257);

                if (addUvRanges.Count > 0) cmd.SetGlobalVectorArray(IdAdditionalShadowSliceUvRanges, addUvRanges);
                else cmd.SetGlobalVectorArray(IdAdditionalShadowSliceUvRanges, EmptyVec257);

                if (addLightPositions.Count > 0) cmd.SetGlobalVectorArray(IdAdditionalLightsPosition, addLightPositions);
                else cmd.SetGlobalVectorArray(IdAdditionalLightsPosition, EmptyVec257);

                if (mainWorldToShadow.Count > 0) cmd.SetGlobalMatrixArray(IdMainLightWorldToShadow, mainWorldToShadow);
                else cmd.SetGlobalMatrixArray(IdMainLightWorldToShadow, EmptyMat5);

                if (addWorldToShadow.Count > 0) cmd.SetGlobalMatrixArray(IdAdditionalLightsWorldToShadow, addWorldToShadow);
                else cmd.SetGlobalMatrixArray(IdAdditionalLightsWorldToShadow, EmptyMat545);

                if (addWorldToLight.Count > 0) cmd.SetGlobalMatrixArray(IdAdditionalLightsWorldToLight, addWorldToLight);
                else cmd.SetGlobalMatrixArray(IdAdditionalLightsWorldToLight, EmptyMat545);

                if (customLightIndices.Count > 0) cmd.SetGlobalFloatArray(IdCustomLightIndices, customLightIndices);
                else cmd.SetGlobalFloatArray(IdCustomLightIndices, EmptyFloat8);

                CoreUtils.SetKeyword(cmd, "_MAIN_LIGHT_SHADOWS", kwMain);
                CoreUtils.SetKeyword(cmd, "_MAIN_LIGHT_SHADOWS_CASCADE", kwCascade);
                CoreUtils.SetKeyword(cmd, "_ADDITIONAL_LIGHT_SHADOWS", kwAdditional);
                CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT", kwSoft);
                CoreUtils.SetKeyword(cmd, "_CASTING_PUNCTUAL_LIGHT_SHADOW", kwPunctual);

                cmd.SetGlobalMatrix(IdMatrixV, matrixV);
                cmd.SetGlobalMatrix(IdMatrixInvV, matrixInvV);
                cmd.SetGlobalMatrix(IdMatrixVP, matrixVP);
                cmd.SetGlobalMatrix(IdMatrixProj, matrixProj);
                cmd.SetGlobalDepthBias(0, 0);
            }
        }
    }
}
