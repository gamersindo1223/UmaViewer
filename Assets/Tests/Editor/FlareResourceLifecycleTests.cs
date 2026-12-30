using System;
using System.Collections.Generic;
using System.IO;
using Gallop;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;
using Shape = Gallop.Live.CharacterFlareCollisionParameter.BoneCollisionParameter.CollisionParameter;
using Bone = Gallop.Live.CharacterFlareCollisionParameter.BoneCollisionParameter;

public class FlareResourceLifecycleTests
{
    private sealed class Resolver : ILiveFlareDataResolver
    {
        public LensFlareData Data;
        public int Acquired, Released;
        public int FailAt = int.MaxValue;
        public LiveFlareDataLease Acquire(CustomLensFlare flare)
        {
            if (++Acquired == FailAt) throw new InvalidDataException("intentional resolver failure");
            return new LiveFlareDataLease(Data, () => Released++);
        }
    }
    [Test]
    public void ExactControllerArrayAcquiresBeforeRegistrationRestoresAndDoesNotScanOtherChildren()
    {
        var root = new GameObject("Parent"); root.SetActive(false);
        var child = new GameObject("Authored"); child.transform.SetParent(root.transform, false);
        var flare = child.AddComponent<CustomLensFlare>(); var controller = child.AddComponent<UnityLensFlareController>();
        var ignored = new GameObject("not in authored array"); ignored.transform.SetParent(root.transform, false); ignored.AddComponent<CustomLensFlare>();
        var data = ScriptableObject.CreateInstance<LensFlareData>(); var atlas = new Texture2D(3, 5);
        data.Texture = atlas; data.ElementArray = Array.Empty<LensFlareData.Element>();
        var resolver = new Resolver { Data = data };
        using (var session = new LiveFlareSession(null, true, true, 0, resolver))
        {
            try
            {
                session.AddControllers(new[] { controller }, "_2", 102);
                Assert.That(flare.Flare, Is.SameAs(data)); Assert.That(flare.PoolHandle, Is.GreaterThanOrEqualTo(0));
                Assert.That(session.Manager.RegisteredCount, Is.EqualTo(1)); Assert.That(session.DataCount, Is.EqualTo(1));
                Assert.That(controller.NameHash, Is.EqualTo(LiveBgColor2Evaluator.NameHash("Authored_2")));
                session.RemoveControllers(new[] { controller });
                Assert.That(flare.Flare, Is.Null); Assert.That(flare.Manager, Is.Null); Assert.That(resolver.Released, Is.EqualTo(1));
                Assert.That(session.Manager.TexturePoolCount, Is.Zero); Assert.That(controller.SessionOwned, Is.False);
                session.AddControllers(new[] { controller }, "_2", 102); session.Dispose();
                Assert.That(resolver.Released, Is.EqualTo(2)); Assert.That(flare.Flare, Is.Null);
            }
            finally { session.Dispose(); Object.DestroyImmediate(root); Object.DestroyImmediate(data); Object.DestroyImmediate(atlas); }
        }
    }
    [Test]
    public void StageOrphanDisablesOnlyItselfAndDoesNotBlockSiblingRegistration()
    {
        var root = new GameObject("Stage"); root.SetActive(false);
        var orphan = root.AddComponent<UnityLensFlareController>();
        var child = new GameObject("Light"); child.transform.SetParent(root.transform, false);
        var flare = child.AddComponent<CustomLensFlare>();
        var valid = child.AddComponent<UnityLensFlareController>();
        var data = ScriptableObject.CreateInstance<LensFlareData>(); var atlas = new Texture2D(2, 2);
        data.Texture = atlas; data.ElementArray = Array.Empty<LensFlareData.Element>();
        var resolver = new Resolver { Data = data };
        try
        {
            using (var session = new LiveFlareSession(null, true, true, 0, resolver))
            {
                session.AddRoot(root);
                Assert.That(orphan.enabled || orphan.SessionOwned, Is.False);
                Assert.That(valid.SessionOwned, Is.True);
                Assert.That(session.ControllerCount, Is.EqualTo(1));
                Assert.That(session.Manager.RegisteredCount, Is.EqualTo(1));
            }
            Assert.That(valid.SessionOwned, Is.False);
            Assert.That(flare.Manager, Is.Null);
            Assert.That(resolver.Released, Is.EqualTo(1));
        }
        finally { Object.DestroyImmediate(root); Object.DestroyImmediate(data); Object.DestroyImmediate(atlas); }
    }
    [Test]
    public void PartialControllerRegistrationRollsBackDataAndBindings()
    {
        var root = new GameObject("Root"); root.SetActive(false); var controllers = new UnityLensFlareController[2];
        for (int i = 0; i < 2; i++) { var go = new GameObject("Flare" + i); go.transform.SetParent(root.transform, false); go.AddComponent<CustomLensFlare>(); controllers[i] = go.AddComponent<UnityLensFlareController>(); }
        var data = ScriptableObject.CreateInstance<LensFlareData>(); var atlas = new Texture2D(2, 2); data.Texture = atlas; data.ElementArray = Array.Empty<LensFlareData.Element>();
        var resolver = new Resolver { Data = data, FailAt = 2 };
        using (var session = new LiveFlareSession(null, true, true, 0, resolver))
        {
            try
            {
                Assert.Throws<InvalidDataException>(() => session.AddControllers(controllers));
                Assert.That(session.ControllerCount, Is.Zero); Assert.That(session.DataCount, Is.Zero);
                Assert.That(session.Manager.RegisteredCount, Is.Zero); Assert.That(resolver.Released, Is.EqualTo(1));
                Assert.That(controllers[0].GetComponent<CustomLensFlare>().Flare, Is.Null);
            }
            finally { Object.DestroyImmediate(root); Object.DestroyImmediate(data); Object.DestroyImmediate(atlas); }
        }
    }
    [Test]
    public void MissingNativeDataFailsBeforeManagerRegistrationInsteadOfInvisibleNoOp()
    {
        var root = new GameObject("missing data"); root.SetActive(false); root.AddComponent<CustomLensFlare>(); root.AddComponent<UnityLensFlareController>();
        using (var session = new LiveFlareSession(null, true, true, 0))
        {
            try { Assert.Throws<InvalidOperationException>(() => session.AddRoot(root)); Assert.That(session.Manager.RegisteredCount, Is.Zero); }
            finally { Object.DestroyImmediate(root); }
        }
    }
    [Test]
    public void CollisionUsesExactShapesDirectChildPrecedenceAndOnlyDestroysOwnedColliders()
    {
        var root = new GameObject("Target"); var branch = new GameObject("branch"); branch.transform.SetParent(root.transform, false);
        var deep = new GameObject("Target"); deep.transform.SetParent(branch.transform, false);
        var direct = new GameObject("Target"); direct.transform.SetParent(root.transform, false); direct.SetActive(false);
        var existing = direct.AddComponent<BoxCollider>(); existing.size = new Vector3(7, 8, 9);
        var data = ScriptableObject.CreateInstance<CharacterFlareCollisionParameter>();
        data._boneCollisionParameters = new[] { new Bone { _targetBoneName = "Target", _collisions = new[]
        {
            new Shape { _type = Shape.Type.Sphere, _radius = .37f, _center = new Vector3(1,2,3) },
            new Shape { _type = Shape.Type.Box, _size = new Vector3(4,5,6), _center = new Vector3(3,2,1) },
            new Shape { _type = Shape.Type.Capsule, _radius = .23f, _height = 2.75f, _direction = Shape.Direction.Z_Axis }
        } } };
        try
        {
            using (var lease = CharacterFlareCollision.Bind(root, data, "exact/test/flare"))
            {
                Assert.That(lease.Applied, Is.True); Assert.That(lease.Colliders.Count, Is.EqualTo(3));
                Assert.That(deep.GetComponents<Collider>(), Is.Empty); Assert.That(root.GetComponents<Collider>(), Is.Empty);
                Assert.That(direct.GetComponent<SphereCollider>().radius, Is.EqualTo(.37f));
                Assert.That(direct.GetComponent<CapsuleCollider>().direction, Is.EqualTo(2));
                Assert.That(direct.GetComponent<CapsuleCollider>().height, Is.EqualTo(2.75f));
                Assert.That(lease.Colliders[0].isTrigger, Is.False); Assert.That(existing.size, Is.EqualTo(new Vector3(7,8,9)));
            }
            Assert.That(direct.GetComponents<Collider>().Length, Is.EqualTo(1)); Assert.That(existing, Is.Not.Null);
        }
        finally { Object.DestroyImmediate(root); Object.DestroyImmediate(data); }
    }
    [Test]
    public void CollisionOptionalAbsenceAndWrongImportTypeAreDistinct()
    {
        var root = new GameObject("actor"); var wrong = new Texture2D(1, 1);
        try
        {
            using (var lease = CharacterFlareCollision.Bind(root, null)) Assert.That(lease.Applied, Is.False);
            Assert.Throws<InvalidOperationException>(() => CharacterFlareCollision.Bind(root, wrong, "wrong-type"));
        }
        finally { Object.DestroyImmediate(root); Object.DestroyImmediate(wrong); }
    }
}

public class ProjectedAssetLifecycleTests
{
    private sealed class Provider : ILiveMovieAssetProvider
    {
        public Object Asset; public int Releases;
        public readonly List<string> Paths = new List<string>();
        public LiveMovieAssetLease Acquire(string path, Type type) { Paths.Add(path); return new LiveMovieAssetLease(Asset, () => Releases++); }
    }
    [Test]
    public void ProjectionTextureIdsStaySeparatedLastDuplicateWinsAndLeasesReleaseOnWrongType()
    {
        var texture = new Texture2D(2, 3); var provider = new Provider { Asset = texture };
        var settings = LiveSettingsParser.Parse("id,type,p1,p2,p3\n1,11,old,7,0\n2,11,new,7,0\n3,11,mirror,7,1\n");
        try
        {
            using (var library = LiveProjectionAssetLibrary.Load(settings, provider))
            {
                Assert.That(provider.Paths, Does.Not.Contain("3d/Env/Live/Common/Projector/old"));
                Assert.That(provider.Paths, Does.Contain("3d/Env/Live/Common/Projector/new"));
                Assert.That(provider.Paths, Does.Contain("3d/Env/Live/Common/ProjectorMirrorBall/mirror"));
                Assert.That(library.ResolveTexture(ProjectedContentType.Normal, 7), Is.SameAs(texture));
                Assert.That(library.ResolveTexture(ProjectedContentType.MirrorBall, 7), Is.SameAs(texture));
                Assert.That(library.ResolveTexture(ProjectedContentType.Normal, 8), Is.Null);
            }
            Assert.That(provider.Releases, Is.EqualTo(2));
            var wrong = ScriptableObject.CreateInstance<LensFlareData>();
            try { provider.Asset = wrong; Assert.Throws<InvalidOperationException>(() => LiveProjectionAssetLibrary.Load(settings, provider)); Assert.That(provider.Releases, Is.EqualTo(3)); }
            finally { Object.DestroyImmediate(wrong); }
        }
        finally { Object.DestroyImmediate(texture); }
    }
    [Test]
    public void LaserExplicitTemplateSharesSlotAndRestoresOriginalOnlyAfterLastOwner()
    {
        var root = new GameObject("laser root"); var controller = new GameObject("Controller"); controller.transform.SetParent(root.transform, false);
        var rayParent = new GameObject("ray parent"); rayParent.transform.SetParent(controller.transform, false);
        var ray = new GameObject("ray"); ray.transform.SetParent(rayParent.transform, false); var renderer = ray.AddComponent<MeshRenderer>();
        var shader = Resources.Load<Shader>("RenderPipeline/NativeLaser"); Assert.That(shader, Is.Not.Null);
        var source = new Material(shader); var template = new Material(shader); renderer.sharedMaterial = source; template.SetFloat("_ColorPower", 4);
        using (var first = RendererMaterialLease.Acquire(renderer, 0))
        {
            try
            {
                var originalInstance = first.Material;
                using (var laser = new LaserController())
                {
                    laser.Bind(root, controller.transform, new[] { ray }, Array.Empty<GameObject>(), 0, template);
                    Assert.That(renderer.sharedMaterial, Is.SameAs(originalInstance)); Assert.That(source.GetFloat("_ColorPower"), Is.EqualTo(1));
                    Assert.That(originalInstance.GetFloat("_ColorPower"), Is.EqualTo(4));
                }
                Assert.That(renderer.sharedMaterial, Is.SameAs(originalInstance));
            }
            finally { first.Dispose(); Assert.That(renderer.sharedMaterial, Is.SameAs(source)); Object.DestroyImmediate(root); Object.DestroyImmediate(source); Object.DestroyImmediate(template); }
        }
    }
}
