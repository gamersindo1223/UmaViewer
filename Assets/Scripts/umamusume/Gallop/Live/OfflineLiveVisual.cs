using System;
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
        LiveActiveOutfitOwner owner;
        GameObject pivot, model;
        OfflineAvatarPose[] poses;
        Renderer[] renderers;
        bool released;
        public static void ValidatePrefab(GameObject prefab)
        {
            if (!prefab || !prefab.activeSelf) throw new ArgumentException("Missing or inactive offline model.");
            foreach (var component in prefab.GetComponentsInChildren<Component>(true))
                if (!(component is Transform || component is Animator || component is MeshFilter ||
                    component is MeshRenderer || component is SkinnedMeshRenderer))
                    throw new ArgumentException("Only passive mesh rigs are supported. Remove scripts, cameras, physics and legacy Animation components.");
            int skinned = 0;
            foreach (var r in prefab.GetComponentsInChildren<Renderer>(true))
            {
                if (r.sharedMaterials.Length == 0 || r.sharedMaterials.Any(m => !m || !m.shader || m.shader.name == "Hidden/InternalErrorShader"))
                    throw new ArgumentException("Missing material or shader on: " + r.name);
                if (r is SkinnedMeshRenderer skin)
                {
                    if (!skin.sharedMesh || skin.bones.Length == 0 || skin.bones.Any(b => !b || !b.IsChildOf(prefab.transform)) ||
                        skin.sharedMesh.bindposes.Length != skin.bones.Length)
                        throw new ArgumentException("Missing skin mesh, bind poses or internal bones: " + r.name);
                    if (skin.enabled && !skin.forceRenderingOff) skinned++;
                }
            }
            if (skinned == 0) throw new ArgumentException("A renderable skinned mesh is required.");
        }

        internal static void TryAttach(LiveActiveOutfitOwner actor)
        {
            OfflineLiveVisual follower = null;
            try
            {
                if (!Application.isPlaying) return;
                var d = Director.instance;
                if (!d || !d.NativeRenderingRequested) return;
                var file = Resources.Load<TextAsset>(Folder + "catalog");
                if (!file) return;
                int slot = 0;
                for (int i = 0; i < d.NativeActors.Count; i++) if (d.NativeActors[i] == actor) { slot = i + 1; break; }
                if (slot == 0) return;
                var profile = JsonUtility.FromJson<OfflineCatalog>(file.text)?.Select(slot, d.live.MusicId);
                if (profile == null) return;
                var prefab = Resources.Load<GameObject>(Folder + "Models/" + profile.model);
                ValidatePrefab(prefab); // No Instantiate before checking the component allowlist.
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
            pivot = new GameObject("OfflineVisual_" + profile.slot);
            pivot.SetActive(false);
            SceneManager.MoveGameObjectToScene(pivot, actor.gameObject.scene);
            model = Instantiate(prefab, pivot.transform, false);
            model.transform.localRotation = Quaternion.Euler(profile.rotation) * model.transform.localRotation;
            model.transform.localPosition += profile.offset;
            model.transform.localScale *= profile.scale;
            foreach (var animator in model.GetComponentsInChildren<Animator>(true)) animator.enabled = false;
            foreach (var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                skin.updateWhenOffscreen = true;
            renderers = model.GetComponentsInChildren<Renderer>(true);
            if (!renderers.Any(r => r is SkinnedMeshRenderer && r.enabled && !r.forceRenderingOff &&
                    AncestorsEnabled(r.transform, pivot.transform)))
                throw new ArgumentException("No active visible skin in the supplied model.");
            poses = new OfflineAvatarPose[actor.Models.Count];
            for (int i = 0; i < poses.Length; i++)
                poses[i] = new OfflineAvatarPose(actor.Models[i].Container.Position, pivot.transform, model.transform, profile);
        }
        static bool AncestorsEnabled(Transform node, Transform before)
        {
            while (node && node != before)
            {
                if (!node.gameObject.activeSelf) return false;
                node = node.parent;
            }
            return true;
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
                int layer = active.RenderState.ResolveLayer();
                foreach (var renderer in renderers)
                {
                    if (!renderer || renderer.sharedMaterial == null || !renderer.sharedMaterial.shader.isSupported)
                        throw new InvalidOperationException("An offline renderer or supported material was lost.");
                    if (renderer.gameObject.layer != layer) renderer.gameObject.layer = layer;
                }
                if (!pivot.activeSelf) pivot.SetActive(true);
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
            renderers = null;
            enabled = false;
        }
    }
}
