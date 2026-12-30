using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Gallop.Live
{
    // Runs after Director.LateUpdate and before camera culling; native actor retains music,
    // IK, formation, outfit and cleanup ownership. No resources means no visual replacement.
    [DefaultExecutionOrder(30000), DisallowMultipleComponent]
    public sealed class OfflineLiveVisual : MonoBehaviour
    {
        public const string Folder = "UmaViewerExternal/";
        static string catalogText;
        static OfflineCatalog catalog;
        public static float StageTint { get; set; } = .5f;
        public static bool Shadows { get; set; } = true;
        public static bool CgssFaceSync { get; set; } = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCatalog() { catalogText = null; catalog = null; StageTint = .5f; Shadows = true; CgssFaceSync = true; }

        // Imported diffuse atlases already include their base shading. Reduce the extra
        // color cast without changing peak light intensity, blackout, or blend-mode alpha.
        public static Color Tint(Color light, float amount)
        {
            if (amount >= 1f) return light;
            float peak = light.maxColorComponent;
            return Color.Lerp(new Color(peak, peak, peak, light.a), light, amount);
        }

        internal static OfflineCatalog LocalCatalog()
        {
            var file = Resources.Load<TextAsset>(Folder + "catalog");
            var text = file ? file.text : null;
            if (catalog != null && catalogText == text) return catalog;

            var local = file ? JsonUtility.FromJson<OfflineCatalog>(text) : new OfflineCatalog();
            if (local == null) throw new ArgumentException("Invalid local catalog.");
            // Read small registration records only. Meshes and textures load on selection.
            var profiles = new List<OfflineSlot>();
            foreach (var asset in Resources.LoadAll<TextAsset>(Folder + "Profiles"))
            {
                try
                {
                    var row = JsonUtility.FromJson<OfflineSlot>(asset.text);
                    if (row == null || row.model != asset.name) throw new ArgumentException("Profile ID must match its file name.");
                    row.Validate();
                    profiles.Add(row);
                }
                catch (ArgumentException error) { Debug.LogWarning("Skipped model " + asset.name + ": " + error.Message); }
            }
            local.profiles = profiles.ToArray();
            catalog = local;
            catalogText = text;
            return catalog;
        }

        LiveActiveOutfitOwner owner;
        GameObject pivot, model;
        OfflineAvatarPose[] poses;
        OfflineLiveFace face;
        CgssLiveFace cgssFace;
        OfflineLiveSprings springs;
        int lastOutfit = -1;
        Renderer[] renderers;
        internal Renderer[] Parts => renderers ?? Array.Empty<Renderer>();
        bool[] headParts;
        readonly List<BoundSkin> skins = new List<BoundSkin>();
        readonly List<Material> materialScratch = new List<Material>();
        bool released;
        int actorIndex;
        readonly List<(LiveProp prop, SkinnedMeshRenderer skin, Transform[] bones, Transform root, Transform grip)> held = new();

        // 1083's handheld prop is skinned to one Root. Move a private skin binding, not the
        // native socket or prop transform consumed by the timeline, cameras and IK.
        void FollowHands(Director director)
        {
            if (actorIndex < 0 || director.propsManager == null) return;
            if (lastOutfit != owner.ActiveModelIndex)
            {
                RestoreHands();
                if (!director.propsManager.TryGetPropsStageObjectWorkList(actorIndex, out var props)) return;
                foreach (var item in props)
                {
                    if (item.DressIndex != owner.ActiveModelIndex || !item.Prop) continue;
                    foreach (var renderer in item.Prop.Renderers)
                    {
                        if (!(renderer is SkinnedMeshRenderer skin) || !skin.sharedMesh || skin.sharedMesh.bindposeCount != 1) continue;
                        var bones = skin.bones;
                        if (bones.Length != 1 || !bones[0] || !bones[0].IsChildOf(item.Prop.transform)) continue;
                        var grip = new GameObject("OfflineGrip").transform;
                        grip.SetParent(bones[0], false);
                        held.Add((item.Prop, skin, bones, skin.rootBone, grip));
                        skin.bones = new[] { grip };
                        skin.rootBone = grip;
                    }
                }
            }
            foreach (var item in held)
                if (item.grip && item.prop)
                    item.grip.position = item.bones[0].position + poses[owner.ActiveModelIndex].HandOffset(item.prop.transform.parent);
        }

        void RestoreHands()
        {
            foreach (var item in held)
            {
                if (item.skin) { item.skin.bones = item.bones; item.skin.rootBone = item.root; }
                if (item.grip) Destroy(item.grip.gameObject);
            }
            held.Clear();
        }

        // The imported rig is passive. Capture its bone array once, never once per weight or frame.
        readonly struct BoundSkin
        {
            readonly SkinnedMeshRenderer renderer;
            readonly Mesh mesh;
            readonly Transform[] bones;

            public BoundSkin(SkinnedMeshRenderer skin, Transform root)
            {
                renderer = skin;
                mesh = skin.sharedMesh;
                bones = skin.bones;
                if (!mesh || bones.Length == 0 || mesh.bindposeCount != bones.Length ||
                    bones.Any(b => !b || !b.IsChildOf(root)) || (skin.rootBone && !skin.rootBone.IsChildOf(root)))
                    throw new ArgumentException("Missing skin mesh, bind poses or internal bones: " + skin.name);
            }

            public bool Visible(Transform root)
            {
                if (!renderer || !renderer.enabled || renderer.forceRenderingOff || !mesh ||
                    renderer.sharedMesh != mesh || mesh.bindposeCount != bones.Length || !HasTriangleGeometry(mesh))
                    return false;
                for (var node = renderer.transform; node; node = node.parent)
                {
                    if (!node.gameObject.activeSelf) return false;
                    if (node == root)
                    {
                        foreach (var bone in bones) if (!bone || !bone.IsChildOf(root)) return false;
                        return true;
                    }
                }
                return false;
            }

            public bool HasWeights()
            {
                if (!HasTriangleGeometry(mesh)) return false;
                // Unity owns these mesh views. Consume them synchronously, without retaining them.
                var counts = mesh.GetBonesPerVertex();
                var weights = mesh.GetAllBoneWeights();
                if (!counts.IsCreated || !weights.IsCreated || counts.Length != mesh.vertexCount) return false;
                int index = 0;
                for (int i = 0; i < counts.Length; i++)
                {
                    int count = counts[i];
                    if (count == 0 || count > weights.Length - index) return false;
                    for (int j = 0; j < count; j++)
                    {
                        var weight = weights[index++];
                        if (weight.boneIndex < 0 || weight.boneIndex >= bones.Length ||
                            !(weight.weight > 0) || float.IsInfinity(weight.weight)) return false;
                    }
                }
                return index == weights.Length;
            }
        }

        static bool HasTriangleGeometry(Mesh mesh)
        {
            if (!mesh || mesh.vertexCount <= 0 || mesh.subMeshCount <= 0) return false;
            for (int i = 0; i < mesh.subMeshCount; i++)
                if (mesh.GetTopology(i) == MeshTopology.Triangles && mesh.GetIndexCount(i) >= 3) return true;
            return false;
        }

        static bool Supported(Material material)
        {
            var shader = material ? material.shader : null;
            return shader && shader.isSupported && shader.name != "Hidden/InternalErrorShader";
        }

        static void ValidateComponents(GameObject prefab)
        {
            if (!prefab || !prefab.activeSelf) throw new ArgumentException("Missing or inactive offline model.");
            foreach (var component in prefab.GetComponentsInChildren<Component>(true))
                if (!(component is Transform || component is Animator || component is MeshFilter ||
                    component is MeshRenderer || component is SkinnedMeshRenderer))
                    throw new ArgumentException("Only passive mesh rigs are supported. Remove scripts, cameras, physics and legacy Animation components.");
        }

        public static GameObject LoadPrefab(OfflineSlot profile)
        {
            profile.Validate();
            if (profile.loadLocal != null) return profile.loadLocal();
            // A verified unified export may sit beside the original split rig, using the same catalog paths.
            var unified = Resources.Load<GameObject>(Folder + "Unified/" + profile.model);
            return unified ? unified : Resources.Load<GameObject>(Folder + "Models/" + profile.model);
        }

        public static void ValidatePrefab(GameObject prefab)
        {
            ValidateComponents(prefab);
            InspectRenderers(prefab.transform, prefab.GetComponentsInChildren<Renderer>(true), null);
        }

        static void InspectRenderers(Transform root, Renderer[] parts, List<BoundSkin> bindings)
        {
            bool visible = false;
            foreach (var renderer in parts)
            {
                var materials = renderer.sharedMaterials;
                if (materials.Length == 0 || !materials.All(Supported))
                    throw new ArgumentException("Missing or unsupported material or shader on: " + renderer.name);
                if (!(renderer is SkinnedMeshRenderer skin)) continue;
                var binding = new BoundSkin(skin, root);
                if (!binding.HasWeights()) continue;
                bindings?.Add(binding);
                if (binding.Visible(root)) visible = true;
            }
            if (!visible) throw new ArgumentException("A visible weighted skin with triangle geometry is required.");
        }

        internal static void TryAttach(LiveActiveOutfitOwner actor)
        {
            OfflineLiveVisual follower = null;
            try
            {
                if (!Application.isPlaying) return;
                var d = Director.instance;
                if (!d || !d.NativeRenderingRequested || d.liveMode != 1) return;
                var local = LocalCatalog();
                if (local == null) return;
                int slot = 0;
                for (int i = 0; i < d.NativeActors.Count; i++) if (d.NativeActors[i] == actor) { slot = i + 1; break; }
                if (slot == 0 || d.GetVrmActor(slot - 1) != null) return;
                var profile = local.Select(slot, d.live.MusicId);
                if (profile == null) return;
                var prefab = LoadPrefab(profile);
                ValidateComponents(prefab); // Check the allowlist before instantiating the inactive rig.
                follower = actor.gameObject.AddComponent<OfflineLiveVisual>();
                follower.Bind(actor, profile, prefab);
            }
            catch (Exception error)
            {
                if (follower) follower.Release();
                Debug.LogWarning("Offline model skipped; original performer retained. " + error.Message);
            }
        }

        void Bind(LiveActiveOutfitOwner actor, OfflineSlot profile, GameObject prefab)
        {
            owner = actor;
            actorIndex = profile.bones?.Any(b => b.source == "Wrist_R" && b.target.EndsWith("Bip001 R Hand", StringComparison.Ordinal)) == true
                ? profile.slot - 1 : -1;
            pivot = new GameObject("OfflineVisual_" + profile.slot);
            pivot.SetActive(false);
            SceneManager.MoveGameObjectToScene(pivot, actor.gameObject.scene);
            model = Instantiate(prefab, pivot.transform, false);
            model.transform.localRotation = Quaternion.Euler(profile.rotation) * model.transform.localRotation;
            model.transform.localPosition += profile.offset;
            model.transform.localScale *= profile.scale;
            foreach (var animator in model.GetComponentsInChildren<Animator>(true)) animator.enabled = false;
            renderers = model.GetComponentsInChildren<Renderer>(true);
            InspectRenderers(model.transform, renderers, skins);
            OfflineAvatarPose.HideParkedGear(model.transform, profile, renderers);
            face = OfflineLiveFace.Bind(renderers);
            if (CgssFaceSync && profile.rig == "cgss") cgssFace = CgssLiveFace.TryBind(model.transform, profile);
            foreach (var renderer in renderers)
                if (renderer is SkinnedMeshRenderer skin) skin.updateWhenOffscreen = true;
            poses = new OfflineAvatarPose[actor.Models.Count];
            for (int i = 0; i < poses.Length; i++)
                poses[i] = new OfflineAvatarPose(actor.Models[i].Container.Position, pivot.transform, model.transform, profile);

            if (profile.alignLimbs) springs = new OfflineLiveSprings(model.transform);

            // Every outfit drives the same target rig. Cache its part roles once, including
            // rigid accessories under the separate head. Never change the source prefab.
            var head = poses[0].HeadAssemblyRoot;
            headParts = new bool[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
            {
                var renderer = renderers[i];
                // The diffuse-only FBX adapter reuses the atlas as _ToonMap. TSER DXBC 106-110
                // otherwise adds full white specular from the missing mask's default green channel.
                var mat = renderer.sharedMaterial;
                if (mat.shader.name == "Hidden/UmaViewer/LiveNative/Gallop/3D/Chara/Toon/TSER" &&
                    mat.mainTexture && mat.GetTexture("_ToonMap") == mat.mainTexture)
                {
                    var mask = mat.GetTexture("_TripleMaskMap");
                    if (!mask || mask.name == mat.name + "_mask")
                    {
                        var block = new MaterialPropertyBlock();
                        renderer.GetPropertyBlock(block);
                        block.SetColor("_SpecularColor", Color.black);
                        renderer.SetPropertyBlock(block);
                    }
                }
                if (!Shadows)
                {
                    renderer.receiveShadows = false;
                    renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    var block = new MaterialPropertyBlock();
                    renderer.GetPropertyBlock(block);
                    if (mat.HasProperty("_Shadows")) block.SetFloat("_Shadows",0); // Sekai
                    if (mat.HasProperty("_ToonStep")) block.SetFloat("_ToonStep",0); // TSER
                    if (mat.HasProperty("_IsRich")) block.SetFloat("_IsRich",0); // CGSS diffuse path
                    renderer.SetPropertyBlock(block);
                }
                // FBX face and hair renderers can be siblings of the skeleton, not children of Head.
                headParts[i] = (head && renderer.transform.IsChildOf(head)) ||
                    (renderer is SkinnedMeshRenderer skin && skin.rootBone && skin.rootBone.IsChildOf(poses[0].HeadSkinRoot));
                // LiveRenderSession binds this filter for both ordinary and auxiliary cameras.
                renderer.renderingLayerMask |= Gallop.RenderPipeline.LiveNativeCharacterRenderFeature.NativeDefaultRenderingLayerMask;
            }
        }

        // Called only for actors selected by LiveNativeReflectionSession.EnterActorLayers.
        // The session restores the previous layers when this camera finishes.
        internal void ApplyMirrorLayer(LiveNativeReflectionLayerScope scope, int layer, bool includeHead)
        {
            if (released || !pivot || !pivot.activeInHierarchy) return;
            for (int i = 0; i < renderers.Length; i++)
                if (renderers[i] && (includeHead || !headParts[i]))
                    scope.Set(renderers[i].gameObject, layer);
        }

        bool HasVisibleSkin()
        {
            if (!model.transform.IsChildOf(pivot.transform)) return false;
            foreach (var skin in skins)
                if (skin.Visible(model.transform)) return true;
            return false;
        }

        void LateUpdate()
        {
            if (released || !owner) return;
            try
            {
                var active = owner.CurrentModel;
                if (active == null || active.IsDisposed || !pivot || !model) { Release(); return; }
                var d = Director.instance;
                if (!d || !d._isLiveSetup || !owner.Visible || !owner.isActiveAndEnabled || !active.Container.gameObject.activeInHierarchy)
                { Hide(); return; }
                Transform position = active.Container.Position;
                var scale = position.lossyScale;
                if (scale.x == 0 || scale.y == 0 || scale.z == 0) { Hide(); return; }
                pivot.transform.SetPositionAndRotation(position.position, position.rotation);
                pivot.transform.localScale = scale;
                poses[owner.ActiveModelIndex].Apply();
                face?.Apply(active.Container);
                cgssFace?.Apply(active.Container.FaceDrivenKeyTarget);
                if (!HasVisibleSkin())
                    throw new InvalidOperationException("No enabled skinned renderer retains triangle geometry.");
                int bodyLayer = active.RenderState.ResolveLayer();
                int headLayer = active.RenderState.ResolveLayer(headPart: true);
                for (int i = 0; i < renderers.Length; i++)
                {
                    var renderer = renderers[i];
                    if (!renderer) throw new InvalidOperationException("An offline renderer was removed.");
                    int layer = headParts[i] ? headLayer : bodyLayer;
                    if (renderer.gameObject.layer != layer) renderer.gameObject.layer = layer;
                    renderer.GetSharedMaterials(materialScratch);
                    if (materialScratch.Count == 0)
                        throw new InvalidOperationException("An offline renderer lost its materials.");
                    foreach (var material in materialScratch)
                        if (!Supported(material))
                            throw new InvalidOperationException("An offline renderer lost a supported material.");
                }
                materialScratch.Clear();
                bool rebind = !pivot.activeSelf || lastOutfit != owner.ActiveModelIndex;
                if (!pivot.activeSelf) pivot.SetActive(true);
                springs?.Apply(d, rebind);
                FollowHands(d);
                lastOutfit = owner.ActiveModelIndex;
                owner.UseExternalVisual(true);
            }
            catch (Exception error)
            {
                Release();
                Debug.LogWarning("Offline model removed; native rendering restored. " + error.Message);
            }
        }
        void Hide()
        {
            RestoreHands();
            lastOutfit = -1;
            if (pivot) pivot.SetActive(false);
            if (owner) owner.UseExternalVisual(false);
        }
        void OnDisable() { Hide(); }
        void OnDestroy() { Release(); }
        internal void Release()
        {
            if (released) return;
            released = true;
            Hide();
            if (pivot) Destroy(pivot);
            owner = null;
            poses = null;
            face = null;
            cgssFace = null;
            springs = null;
            renderers = null;
            headParts = null;
            skins.Clear();
            materialScratch.Clear();
            enabled = false;
        }
    }
}
