using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Gallop.Live;
using NUnit.Framework;
using UnityEngine;

// Independent, deliberately synthetic v22 fixtures. No installed path IDs, camera counts or camera defaults.
// These tests are authored only; execution/import/compilation is left to the integrating owner.
public sealed class LiveNativeCameraSettingsTests
{
    [TestCase("", 0)]
    [TestCase("uneven", 3)]
    [TestCase("名前", 2)]
    public void DirectorPrefixKeepsBloomAndCameraNodeOrderAfterVariableNameAndMonitorArray(string name, int monitors)
    {
        var fixture = new Fixture { ComponentName = name, MonitorCount = monitors, Bloom = false };
        var settings = fixture.Parse();
        Assert.That(settings.DirectorBloomEnabled, Is.False);
        Assert.That(settings.MainCameras.Count, Is.EqualTo(2)); // Synthetic fixture, not installed camera count.
        Assert.That(settings.MainCameras[0].Name, Is.EqualTo("child camera"));
        Assert.That(settings.MainCameras[1].Name, Is.EqualTo("arbitrary direct camera"));
        var child = settings.MainCameras[0];
        Assert.That(child.NodeIndex, Is.Not.EqualTo(child.DirectorNodeIndex));
        Assert.That(settings.MainHierarchy[child.DirectorNodeIndex].Name, Is.EqualTo("authored camera node"));
        Assert.That(settings.MainHierarchy[child.NodeIndex].ParentIndex, Is.EqualTo(child.DirectorNodeIndex));
        Assert.That(settings.MainHierarchy[0].Name, Is.EqualTo("Director"));
        Assert.That(settings.MainHierarchy[0].ParentIndex, Is.EqualTo(-1));
        Assert.That(settings.MainHierarchy.Count, Is.EqualTo(5));
        Assert.That(settings.InsetHierarchy[0].Name, Is.EqualTo("MultiCameraComposite"));
        Assert.That(settings.InsetCamera.NodeIndex, Is.EqualTo(0));
        Assert.That(settings.InsetCamera.DirectorNodeIndex, Is.EqualTo(0));
        for (int i = 1; i < settings.MainHierarchy.Count; i++)
            Assert.That(settings.MainHierarchy[i].ParentIndex, Is.InRange(0, i - 1));
        Assert.That(fixture.ReadIds.Contains(73), Is.False, "Unrelated same-name Camera must never be sampled.");
    }

    [Test]
    public void ReadsEveryCameraFieldAndSeparatesAbsentDisabledAndEnabledFlare()
    {
        var fixture = new Fixture();
        var settings = fixture.Parse(); var state = settings.MainCameras[0]; var expected = fixture.ChildCamera;
        Assert.That(state.Enabled, Is.EqualTo(expected.Enabled));
        Assert.That(state.ClearFlags, Is.EqualTo(expected.Clear));
        Assert.That(state.Background, Is.EqualTo(expected.Background));
        Assert.That(state.Rect, Is.EqualTo(expected.Rect));
        Assert.That(state.Near, Is.EqualTo(expected.Near)); Assert.That(state.Far, Is.EqualTo(expected.Far));
        Assert.That(state.Fov, Is.EqualTo(expected.Fov)); Assert.That(state.Depth, Is.EqualTo(expected.Depth));
        Assert.That(state.Orthographic, Is.EqualTo(expected.Orthographic)); Assert.That(state.OrthoSize, Is.EqualTo(expected.Ortho));
        Assert.That(state.CullingMask, Is.EqualTo(expected.Mask)); Assert.That(state.RenderingPath, Is.EqualTo(RenderingPath.UsePlayerSettings));
        Assert.That(state.Hdr, Is.EqualTo(expected.Hdr)); Assert.That(state.Msaa, Is.EqualTo(expected.Msaa));
        Assert.That(state.DynamicResolution, Is.True); Assert.That(state.ForceIntoRenderTexture, Is.True);
        Assert.That(state.OcclusionCulling, Is.False); Assert.That(state.TargetDisplay, Is.EqualTo(2));
        Assert.That(state.TargetEye, Is.EqualTo(StereoTargetEyeMask.None));
        Assert.That(state.StereoConvergence, Is.EqualTo(12f)); Assert.That(state.StereoSeparation, Is.EqualTo(.03f));
        Assert.That(state.UsePhysicalProperties, Is.False); Assert.That(state.GateFit, Is.EqualTo(Camera.GateFitMode.Horizontal));
        Assert.That(state.Iso, Is.EqualTo(320)); Assert.That(state.ShutterSpeed, Is.EqualTo(.02f));
        Assert.That(state.Aperture, Is.EqualTo(7f)); Assert.That(state.FocusDistance, Is.EqualTo(6f));
        Assert.That(state.FocalLength, Is.EqualTo(38f)); Assert.That(state.BladeCount, Is.EqualTo(6));
        Assert.That(state.Curvature, Is.EqualTo(new Vector2(3, 9))); Assert.That(state.BarrelClipping, Is.EqualTo(.2f));
        Assert.That(state.Anamorphism, Is.EqualTo(.4f)); Assert.That(state.SensorSize, Is.EqualTo(new Vector2(32, 18)));
        Assert.That(state.LensShift, Is.EqualTo(new Vector2(.1f, -.2f)));
        Assert.That(state.HasFlareLayer, Is.True); Assert.That(state.FlareLayerEnabled, Is.False);
        Assert.That(settings.MainCameras[1].HasFlareLayer, Is.False);
        Assert.That(settings.InsetCamera.HasFlareLayer, Is.True); Assert.That(settings.InsetCamera.FlareLayerEnabled, Is.True);
        Assert.That(state.LocalPosition, Is.EqualTo(fixture.Child.Position));
        Assert.That(state.LocalRotation, Is.EqualTo(fixture.Child.Rotation));
        Assert.That(state.LocalScale, Is.EqualTo(fixture.Child.Scale));
        Assert.That(settings.MainCameras[1].Hdr, Is.False); Assert.That(settings.MainCameras[1].Msaa, Is.True);
    }

    [Test]
    public void HierarchyApplyRetainsNonCameraParentsAndTheirOwnLocalTransforms()
    {
        var fixture = new Fixture(); var settings = fixture.Parse();
        var objects = new GameObject[settings.MainHierarchy.Count];
        try
        {
            for (int i = 0; i < objects.Length; i++)
            {
                objects[i] = new GameObject("session fixture");
                var node = settings.MainHierarchy[i];
                if (node.ParentIndex >= 0) objects[i].transform.SetParent(objects[node.ParentIndex].transform, false);
                node.Apply(objects[i].transform);
                Assert.That(objects[i].name, Is.EqualTo(node.Name));
                Assert.That(objects[i].layer, Is.EqualTo(node.Layer));
                Assert.That(objects[i].activeSelf, Is.EqualTo(node.ActiveSelf));
                Assert.That(objects[i].transform.localPosition, Is.EqualTo(node.LocalPosition));
                Assert.That(objects[i].transform.localRotation, Is.EqualTo(node.LocalRotation));
                Assert.That(objects[i].transform.localScale, Is.EqualTo(node.LocalScale));
            }
            var state = settings.MainCameras[0];
            var camera = objects[state.NodeIndex].AddComponent<Camera>(); state.Apply(camera);
            Assert.That(camera.transform.parent, Is.EqualTo(objects[state.DirectorNodeIndex].transform));
            Assert.That(camera.transform.parent.localPosition, Is.EqualTo(fixture.Branch.Position));
            Assert.That(camera.transform.localPosition, Is.EqualTo(fixture.Child.Position));
            Assert.That(camera.GetComponent<FlareLayer>().enabled, Is.False);
            Assert.That(camera.enabled, Is.EqualTo(state.Enabled));
            Assert.That(camera.backgroundColor, Is.EqualTo(state.Background));
            Assert.That(camera.rect, Is.EqualTo(state.Rect)); Assert.That(camera.cullingMask, Is.EqualTo(state.CullingMask));
            Assert.That(camera.allowHDR, Is.EqualTo(state.Hdr)); Assert.That(camera.allowMSAA, Is.EqualTo(state.Msaa));
            Assert.That(camera.useOcclusionCulling, Is.EqualTo(state.OcclusionCulling));
            Assert.That(camera.depth, Is.EqualTo(state.Depth)); Assert.That(camera.nearClipPlane, Is.EqualTo(state.Near));
            Assert.That(camera.farClipPlane, Is.EqualTo(state.Far)); Assert.That(camera.fieldOfView, Is.EqualTo(state.Fov).Within(.0001f));
            Assert.That(camera.targetTexture, Is.Null);
            Assert.That(objects[state.DirectorNodeIndex].GetComponent<Camera>(), Is.Null);
        }
        finally { foreach (var obj in objects) if (obj != null) UnityEngine.Object.DestroyImmediate(obj); }
    }

    [Test]
    public void ApplyingAbsentFlareDoesNotInferEligibilityFromUiMonitorOrMultiCameraName()
    {
        foreach (string name in new[] { "UICamera", "MonitorCamera", "MultiCamera1" })
        {
            var fixture = new Fixture(); fixture.Direct.Name = name;
            var state = fixture.Parse().MainCameras[1];
            var obj = new GameObject("session-owned test camera");
            try
            {
                var camera = obj.AddComponent<Camera>(); state.Apply(camera);
                Assert.That(camera.GetComponent<FlareLayer>(), Is.Null);
                obj.AddComponent<FlareLayer>();
                Assert.Throws<InvalidOperationException>(() => state.Apply(camera));
            }
            finally { UnityEngine.Object.DestroyImmediate(obj); }
        }
    }

    [Test]
    public void AuthoredEnabledInsetFlareIsAddedOnceAndNullTargetsAreRejected()
    {
        var state = new Fixture().Parse().InsetCamera;
        var obj = new GameObject("owned inset fixture");
        try
        {
            var camera = obj.AddComponent<Camera>(); state.Apply(camera); state.Apply(camera);
            Assert.That(camera.GetComponents<FlareLayer>().Length, Is.EqualTo(1));
            Assert.That(camera.GetComponent<FlareLayer>().enabled, Is.True);
            Assert.Throws<ArgumentNullException>(() => state.Apply(null));
        }
        finally { UnityEngine.Object.DestroyImmediate(obj); }
    }

    [Test]
    public void ExactComponentIdentityDoesNotAcceptZeroOrMultipleScriptMatches()
    {
        var missing = new Fixture { DirectorMatches = 0 }; Assert.Throws<InvalidDataException>(() => missing.Parse());
        var multiple = new Fixture { DirectorMatches = 2 }; Assert.Throws<InvalidDataException>(() => multiple.Parse());
        var missingInset = new Fixture { InsetMatches = 0 }; Assert.Throws<InvalidDataException>(() => missingInset.Parse());
        var multipleInsets = new Fixture { InsetMatches = 2 }; Assert.Throws<InvalidDataException>(() => multipleInsets.Parse());
        var renamed = new Fixture(); renamed.Root.Name = "not Director"; Assert.Throws<InvalidDataException>(() => renamed.Parse());
        var detached = new Fixture(); detached.Root.Components.Remove(900); Assert.Throws<InvalidDataException>(() => detached.Parse());
        var wrongInset = new Fixture(); wrongInset.Inset.Components.Remove(901); Assert.Throws<InvalidDataException>(() => wrongInset.Parse());
        var noInsetCamera = new Fixture(); noInsetCamera.Inset.Components.Remove(72); Assert.Throws<InvalidDataException>(() => noInsetCamera.Parse());
    }

    [Test]
    public void ExternalMissingWrongClassAndMismatchedOwnersFailClosed()
    {
        var external = new Fixture(); external.OverrideDirector(bytes => Put(bytes, external.NodeCountOffset + 4, 1));
        Assert.Throws<NotSupportedException>(() => external.Parse());
        var missing = new Fixture(); missing.CameraNodes[0] = 9999; Assert.Throws<InvalidDataException>(() => missing.Parse());
        var outside = new Fixture(); outside.CameraNodes[0] = 700; Assert.Throws<InvalidDataException>(() => outside.Parse());
        var wrongClass = new Fixture(); wrongClass.Overrides[40] = (224, wrongClass.Child.TransformBytes());
        Assert.Throws<InvalidDataException>(() => wrongClass.Parse());
        var cameraOwner = new Fixture(); cameraOwner.Override(71, 20, bytes => PutLong(bytes, 4, 200));
        Assert.Throws<InvalidDataException>(() => cameraOwner.Parse());
        var transformOwner = new Fixture(); transformOwner.Override(40, 4, bytes => PutLong(bytes, 4, 200));
        Assert.Throws<InvalidDataException>(() => transformOwner.Parse());
        var flareOwner = new Fixture(); flareOwner.Override(81, 124, bytes => PutLong(bytes, 4, 200));
        Assert.Throws<InvalidDataException>(() => flareOwner.Parse());
        var externalFlare = new Fixture(); externalFlare.Override(81, 124, bytes => Put(bytes, 0, 1));
        Assert.Throws<NotSupportedException>(() => externalFlare.Parse());
    }

    [Test]
    public void DuplicateComponentsRepeatedNodesAndAmbiguousChildrenAreNeverFirstMatchChoices()
    {
        var duplicate = new Fixture(); duplicate.Direct.Components.Add(70); Assert.Throws<InvalidDataException>(() => duplicate.Parse());
        var duplicateClass = new Fixture(); duplicateClass.Direct.Components.Add(74);
        duplicateClass.Overrides[74] = (20, duplicateClass.DirectCamera.Bytes());
        Assert.Throws<InvalidDataException>(() => duplicateClass.Parse());
        var repeated = new Fixture(); repeated.CameraNodes[1] = repeated.CameraNodes[0];
        Assert.Throws<InvalidDataException>(() => repeated.Parse());
        var sameCamera = new Fixture(); sameCamera.CameraNodes[1] = 400;
        Assert.Throws<InvalidDataException>(() => sameCamera.Parse());
        var ambiguous = new Fixture(); ambiguous.Branch.Children.Add(50); ambiguous.Root.Children.Remove(50);
        ambiguous.Aux.Father = 30; ambiguous.Aux.Active = true; ambiguous.Aux.Components.Add(74);
        ambiguous.Overrides[74] = (20, new CameraFixture { Owner = 500 }.Bytes());
        Assert.Throws<InvalidDataException>(() => ambiguous.Parse());
        var missingCamera = new Fixture(); missingCamera.Child.Components.Remove(71);
        Assert.Throws<InvalidDataException>(() => missingCamera.Parse());
    }

    [Test]
    public void DirectCameraWinsBeforeChildSearchWithoutDiscardingChildHierarchy()
    {
        var fixture = new Fixture();
        fixture.Branch.Components.Add(74);
        fixture.Overrides[74] = (20, new CameraFixture { Owner = 300, Fov = 43 }.Bytes());
        var result = fixture.Parse();
        Assert.That(result.MainCameras[0].NodeIndex, Is.EqualTo(result.MainCameras[0].DirectorNodeIndex));
        Assert.That(result.MainCameras[0].Fov, Is.EqualTo(43));
        Assert.That(result.MainHierarchy.Count, Is.EqualTo(5));
    }

    [Test]
    public void InactiveDescendantBranchesArePreservedButNotSelectedByChildSearch()
    {
        var fixture = new Fixture(); fixture.Branch.Children.Add(50); fixture.Root.Children.Remove(50);
        fixture.Aux.Father = 30; fixture.Aux.Components.Add(74);
        fixture.Overrides[74] = (20, new CameraFixture { Owner = 500 }.Bytes());
        Assert.That(fixture.Parse().MainCameras[0].Name, Is.EqualTo("child camera"));
        fixture.Child.Active = false;
        Assert.Throws<InvalidDataException>(() => fixture.Parse());
        fixture.Direct.Active = false; fixture.CameraNodes = new long[] { 200 };
        Assert.That(fixture.Parse().MainCameras[0].Name, Is.EqualTo("arbitrary direct camera"));
    }

    [Test]
    public void CyclicNonreciprocalAndOversizedHierarchyFailWithinBudgets()
    {
        var cyclic = new Fixture(); cyclic.Child.Children.Add(10); Assert.Throws<InvalidDataException>(() => cyclic.Parse());
        var broken = new Fixture(); broken.Child.Father = 10; Assert.Throws<InvalidDataException>(() => broken.Parse());
        var rootParent = new Fixture(); rootParent.Root.Father = 30; Assert.Throws<InvalidDataException>(() => rootParent.Parse());
        var duplicateChild = new Fixture(); duplicateChild.Root.Children.Add(20); Assert.Throws<InvalidDataException>(() => duplicateChild.Parse());
        var count = new Fixture(); count.Override(10, 4, bytes => Put(bytes, 52, 257));
        Assert.Throws<InvalidDataException>(() => count.Parse());
        var tooMany = new Fixture();
        for (int i = 0; i < 253; i++)
        {
            var leaf = new NodeFixture { Owner = 3000 + i, Transform = 4000 + i, Father = 50, Name = "budget fixture" };
            leaf.Components.Add(leaf.Transform); tooMany.Aux.Children.Add(leaf.Transform); tooMany.ExtraNodes.Add(leaf);
        }
        Assert.Throws<InvalidDataException>(() => tooMany.Parse());
        var tooDeep = new Fixture(); var parent = tooDeep.Aux;
        for (int i = 0; i < 64; i++)
        {
            var next = new NodeFixture { Owner = 3000 + i, Transform = 4000 + i, Father = parent.Transform, Name = "depth fixture" };
            next.Components.Add(next.Transform); parent.Children.Add(next.Transform); tooDeep.ExtraNodes.Add(next); parent = next;
        }
        Assert.Throws<InvalidDataException>(() => tooDeep.Parse());
    }

    [Test]
    public void NegativeExcessiveTruncatedAndNonfiniteRecordsAreRejected()
    {
        var negative = new Fixture(); negative.OverrideDirector(bytes => Put(bytes, 44, -1));
        Assert.Throws<InvalidDataException>(() => negative.Parse());
        var count = new Fixture(); count.OverrideDirector(bytes => Put(bytes, count.NodeCountOffset, 257));
        Assert.Throws<InvalidDataException>(() => count.Parse());
        var truncated = new Fixture(); truncated.DirectorOverride = new byte[truncated.NodeCountOffset + 5];
        Array.Copy(truncated.DirectorBytes(), truncated.DirectorOverride, truncated.DirectorOverride.Length);
        Assert.Throws<InvalidDataException>(() => truncated.Parse());
        var huge = new Fixture { DirectorOverride = new byte[1024 * 1024 + 1] };
        Assert.Throws<InvalidDataException>(() => huge.Parse());
        var nonfiniteTransform = new Fixture(); nonfiniteTransform.Override(30, 4, bytes => PutFloat(bytes, 28, float.NaN));
        Assert.Throws<InvalidDataException>(() => nonfiniteTransform.Parse());
        var boolValue = new Fixture(); boolValue.OverrideDirector(bytes => bytes[40] = 2);
        Assert.Throws<InvalidDataException>(() => boolValue.Parse());
        var badName = new Fixture(); badName.Override(200, 1, bytes => bytes[4 + badName.Direct.Components.Count * 12 + 8] = 255);
        Assert.Throws<InvalidDataException>(() => badName.Parse());
        var badRotation = new Fixture(); badRotation.Child.Rotation = new Quaternion(0, 0, 0, 0);
        Assert.Throws<InvalidDataException>(() => badRotation.Parse());
    }

    [TestCase(20, float.NaN)]
    [TestCase(116, float.NegativeInfinity)]
    [TestCase(120, .1f)]
    [TestCase(124, 181f)]
    [TestCase(132, -2f)]
    [TestCase(92, float.NaN)]
    public void CameraFiniteAndProjectionChecksRejectPlausibleMisreads(int offset, float value)
    {
        var fixture = new Fixture(); fixture.Override(71, 20, bytes => PutFloat(bytes, offset, value));
        Assert.Throws<InvalidDataException>(() => fixture.Parse());
    }

    [Test]
    public void CameraLayoutUnknownProjectionTargetsAndFlareBooleansFailExplicitly()
    {
        var shortCamera = new Fixture(); var bytes = shortCamera.ChildCamera.Bytes(); Array.Resize(ref bytes, bytes.Length - 1);
        shortCamera.Overrides[71] = (20, bytes); Assert.Throws<InvalidDataException>(() => shortCamera.Parse());
        var projection = new Fixture(); projection.Override(71, 20, b => Put(b, 36, 0));
        Assert.Throws<NotSupportedException>(() => projection.Parse());
        var target = new Fixture(); target.Override(71, 20, b => PutLong(b, 152, 999));
        Assert.Throws<NotSupportedException>(() => target.Parse());
        var invalidFlag = new Fixture(); invalidFlag.Override(71, 20, b => b[169] = 2);
        Assert.Throws<InvalidDataException>(() => invalidFlag.Parse());
        var invalidFlare = new Fixture(); invalidFlare.Override(81, 124, b => b[12] = 2);
        Assert.Throws<InvalidDataException>(() => invalidFlare.Parse());
        var disabledScript = new Fixture(); disabledScript.OverrideDirector(b => b[12] = 0);
        Assert.Throws<NotSupportedException>(() => disabledScript.Parse());
    }

    [Test]
    public void MissingInstallationNeverCreatesPersistentDirectoryOrFallsBack()
    {
        string root = Path.Combine(Path.GetTempPath(), "missing-live-camera-" + Guid.NewGuid().ToString("N"));
        Assert.Throws<DirectoryNotFoundException>(() => LiveNativeCameraSettings.ReadInstalled(Path.Combine(root, "Persistent")));
        Assert.That(Directory.Exists(root), Is.False);
        Assert.Throws<ArgumentException>(() => LiveNativeCameraSettings.ReadInstalled(""));
    }

    [Test, Explicit("Read-only installed fingerprint check; set UMAVIEWER_NATIVE_PERSISTENT_PATH. No Unity assets are imported.")]
    public void InstalledReadPreservesBothSourceFingerprintsWithoutConfigOrContentDefaults()
    {
        string persistent = Environment.GetEnvironmentVariable("UMAVIEWER_NATIVE_PERSISTENT_PATH");
        if (string.IsNullOrWhiteSpace(persistent)) Assert.Ignore("Explicit installed Persistent path is required.");
        AssertHeadroom();
        string directory = Directory.GetParent(Path.GetFullPath(persistent)).FullName;
        string scripts = Path.Combine(directory, "globalgamemanagers.assets"), resources = Path.Combine(directory, "resources.assets");
        string beforeScripts = Fingerprint(scripts), beforeResources = Fingerprint(resources);
        var result = LiveNativeCameraSettings.ReadInstalled(persistent);
        Assert.That(result.MainCameras.Count, Is.GreaterThan(0));
        foreach (var state in result.MainCameras)
        {
            Assert.That(state.NodeIndex, Is.InRange(0, result.MainHierarchy.Count - 1));
            Assert.That(state.DirectorNodeIndex, Is.InRange(0, result.MainHierarchy.Count - 1));
            Assert.That(state.Name, Is.EqualTo(result.MainHierarchy[state.NodeIndex].Name));
            TestContext.WriteLine(state.Name + " node=" + state.DirectorNodeIndex + " camera=" + state.NodeIndex
                + " fov=" + state.Fov + " flare=" + state.HasFlareLayer + "/" + state.FlareLayerEnabled);
        }
        Assert.That(result.InsetCamera.Name, Is.EqualTo("MultiCameraComposite"));
        Assert.That(Fingerprint(scripts), Is.EqualTo(beforeScripts));
        Assert.That(Fingerprint(resources), Is.EqualTo(beforeResources));
        TestContext.WriteLine("DirectorBloomEnabled=" + result.DirectorBloomEnabled + "; scripts=" + beforeScripts + "; resources=" + beforeResources);
        AssertHeadroom();
    }

    static string Fingerprint(string path)
    {
        var info = new FileInfo(path);
        using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, FileOptions.SequentialScan))
        using (var sha = SHA256.Create())
            return info.Length + ":" + info.LastWriteTimeUtc.Ticks + ":" + BitConverter.ToString(sha.ComputeHash(stream));
    }
    [StructLayout(LayoutKind.Sequential)]
    struct MemoryStatus
    {
        public uint Length, Load;
        public ulong TotalPhysical, AvailablePhysical, TotalCommit, AvailableCommit, TotalVirtual, AvailableVirtual, ExtendedVirtual;
    }
    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool GlobalMemoryStatusEx(ref MemoryStatus status);
    static void AssertHeadroom()
    {
        if (Environment.OSVersion.Platform != PlatformID.Win32NT) Assert.Ignore("Installed fixture requires the Windows game.");
        var status = new MemoryStatus { Length = (uint)Marshal.SizeOf(typeof(MemoryStatus)) };
        Assert.That(GlobalMemoryStatusEx(ref status), Is.True);
        const ulong floor = 2UL * 1024 * 1024 * 1024;
        if (status.AvailablePhysical < floor || status.AvailableCommit < floor) Assert.Ignore("Need 2 GiB physical and commit headroom.");
    }

    sealed class Fixture
    {
        public string ComponentName = "";
        public int MonitorCount, DirectorMatches = 1, InsetMatches = 1;
        public bool Bloom = true;
        public long[] CameraNodes = { 300, 200 };
        public byte[] DirectorOverride;
        public readonly Dictionary<long, (int Type, byte[] Bytes)> Overrides = new Dictionary<long, (int, byte[])>();
        public readonly HashSet<long> ReadIds = new HashSet<long>();
        public readonly List<NodeFixture> ExtraNodes = new List<NodeFixture>();
        public readonly NodeFixture Root = new NodeFixture { Owner = 100, Transform = 10, Name = "Director", Components = new List<long> { 900, 10 }, Children = new List<long> { 20, 30, 50 }, Position = new Vector3(2, 3, 4) };
        public readonly NodeFixture Direct = new NodeFixture { Owner = 200, Transform = 20, Father = 10, Name = "arbitrary direct camera", Components = new List<long> { 70, 20 } };
        public readonly NodeFixture Branch = new NodeFixture { Owner = 300, Transform = 30, Father = 10, Name = "authored camera node", Components = new List<long> { 30 }, Children = new List<long> { 40 }, Position = new Vector3(4, 5, 6), Scale = new Vector3(2, 3, 4) };
        public readonly NodeFixture Child = new NodeFixture { Owner = 400, Transform = 40, Father = 30, Name = "child camera", Components = new List<long> { 81, 71, 40 }, Position = new Vector3(-7, 8, 9), Rotation = new Quaternion(0, 0, 1, 0), Scale = new Vector3(1, 2, 3) };
        public readonly NodeFixture Aux = new NodeFixture { Owner = 500, Transform = 50, Father = 10, Name = "non-camera authored helper", Active = false, Components = new List<long> { 50 } };
        public readonly NodeFixture Inset = new NodeFixture { Owner = 600, Transform = 60, Name = "MultiCameraComposite", Components = new List<long> { 901, 82, 72, 60 } };
        public readonly CameraFixture DirectCamera = new CameraFixture { Owner = 200, Hdr = false, Msaa = true, Fov = 37, Depth = -4 };
        public readonly CameraFixture ChildCamera = new CameraFixture { Owner = 400, Enabled = false, Hdr = true, Msaa = false, Fov = 71, Depth = 3 };
        public int NodeCountOffset => ((32 + Encoding.UTF8.GetByteCount(ComponentName) + 3) & ~3) + 28 + 12 * MonitorCount;
        public byte[] DirectorBytes() => Bytes(writer =>
        {
            Header(writer, 100, ComponentName); writer.Write(2); writer.Write(17.25f); writer.Write(Bloom); Align(writer);
            writer.Write(MonitorCount); for (int i = 0; i < MonitorCount; i++) Reference(writer, 8000 + i);
            Reference(writer, 0); writer.Write(CameraNodes.Length); foreach (long node in CameraNodes) Reference(writer, node);
            writer.Write(1234); // Unrelated Director suffix is not mistaken for additional camera data.
        });
        public void OverrideDirector(Action<byte[]> change) { DirectorOverride = DirectorBytes(); change(DirectorOverride); }
        public void Override(long id, int type, Action<byte[]> change)
        {
            byte[] bytes = Objects()[id].Bytes; change(bytes); Overrides[id] = (type, bytes);
        }
        Dictionary<long, (int Type, byte[] Bytes)> Objects()
        {
            var result = new Dictionary<long, (int Type, byte[] Bytes)>();
            var nodes = new List<NodeFixture> { Root, Direct, Branch, Child, Aux, Inset }; nodes.AddRange(ExtraNodes);
            foreach (var node in nodes) { result.Add(node.Owner, (1, node.Bytes())); result.Add(node.Transform, (4, node.TransformBytes())); }
            result[70] = (20, DirectCamera.Bytes()); result[71] = (20, ChildCamera.Bytes());
            result[72] = (20, new CameraFixture { Owner = 600, Fov = 53, Depth = -2 }.Bytes());
            result[73] = (20, new CameraFixture { Owner = 700, Fov = 99 }.Bytes()); // Unattached decoy, never a name fallback.
            result[81] = (124, Bytes(writer => { Reference(writer, 400); writer.Write(false); Align(writer); }));
            result[82] = (124, Bytes(writer => { Reference(writer, 600); writer.Write(true); Align(writer); }));
            result[900] = (114, DirectorOverride ?? DirectorBytes()); result[901] = (114, Bytes(writer => Header(writer, 600, "inset")));
            foreach (var pair in Overrides) result[pair.Key] = pair.Value;
            return result;
        }
        public LiveNativeCameraSettings Parse()
        {
            var objects = Objects(); var directors = new Dictionary<long, byte[]>(); var insets = new Dictionary<long, byte[]>();
            for (int i = 0; i < DirectorMatches; i++) directors.Add(900 + i * 100L, objects[900].Bytes);
            for (int i = 0; i < InsetMatches; i++) insets.Add(901 + i * 100L, objects[901].Bytes);
            Func<long, int, byte[]> read = (id, type) =>
            {
                ReadIds.Add(id);
                if (!objects.TryGetValue(id, out var value) || value.Type != type) throw new InvalidDataException("Synthetic object missing/wrong class.");
                return value.Bytes;
            };
            Func<long, int> classOf = id =>
            {
                if (!objects.TryGetValue(id, out var value)) throw new InvalidDataException("Synthetic component missing.");
                return value.Type;
            };
            try
            {
                return (LiveNativeCameraSettings)typeof(LiveNativeCameraSettings).GetMethod("Parse", BindingFlags.Static | BindingFlags.NonPublic)
                    .Invoke(null, new object[] { directors, insets, read, classOf });
            }
            catch (TargetInvocationException exception) { throw exception.InnerException; }
        }
    }

    sealed class NodeFixture
    {
        public long Owner, Transform, Father;
        public string Name;
        public int Layer = 7;
        public bool Active = true;
        public Vector3 Position, Scale = Vector3.one;
        public Quaternion Rotation = Quaternion.identity;
        public List<long> Components = new List<long>(), Children = new List<long>();
        public byte[] Bytes() => LiveNativeCameraSettingsTests.Bytes(writer =>
        {
            writer.Write(Components.Count); foreach (long id in Components) Reference(writer, id);
            writer.Write(Layer); Str(writer, Name); writer.Write((ushort)0); writer.Write(Active);
        });
        public byte[] TransformBytes() => LiveNativeCameraSettingsTests.Bytes(writer =>
        {
            Reference(writer, Owner); writer.Write(Rotation.x); writer.Write(Rotation.y); writer.Write(Rotation.z); writer.Write(Rotation.w);
            Vec(writer, Position); Vec(writer, Scale); writer.Write(Children.Count); foreach (long id in Children) Reference(writer, id);
            Reference(writer, Father);
        });
    }
    sealed class CameraFixture
    {
        public long Owner;
        public bool Enabled = true, Orthographic, Hdr, Msaa;
        public CameraClearFlags Clear = CameraClearFlags.Depth;
        public Color Background = new Color(.12f, .34f, .56f, .78f);
        public Rect Rect = new Rect(.1f, .2f, .7f, .6f);
        public float Near = .7f, Far = 217, Fov = 49, Ortho = 13, Depth;
        public int Mask = unchecked((int)0x80002149);
        public byte[] Bytes() => LiveNativeCameraSettingsTests.Bytes(writer =>
        {
            Reference(writer, Owner); writer.Write(Enabled); Align(writer); writer.Write((int)Clear);
            writer.Write(Background.r); writer.Write(Background.g); writer.Write(Background.b); writer.Write(Background.a);
            writer.Write(1); writer.Write((int)Camera.GateFitMode.Horizontal); writer.Write(320);
            writer.Write(.02f); writer.Write(7f); writer.Write(6f); writer.Write(38f); writer.Write(6);
            writer.Write(3f); writer.Write(9f); writer.Write(.2f); writer.Write(.4f);
            writer.Write(32f); writer.Write(18f); writer.Write(.1f); writer.Write(-.2f);
            writer.Write(Rect.x); writer.Write(Rect.y); writer.Write(Rect.width); writer.Write(Rect.height);
            writer.Write(Near); writer.Write(Far); writer.Write(Fov); writer.Write(Orthographic); Align(writer);
            writer.Write(Ortho); writer.Write(Depth); writer.Write(Mask); writer.Write((int)RenderingPath.UsePlayerSettings);
            Reference(writer, 0); writer.Write(2); writer.Write((int)StereoTargetEyeMask.None);
            writer.Write(Hdr); writer.Write(Msaa); writer.Write(true); writer.Write(true); writer.Write(false); Align(writer);
            writer.Write(12f); writer.Write(.03f);
        });
    }
    static byte[] Bytes(Action<BinaryWriter> write)
    {
        using (var stream = new MemoryStream())
        using (var writer = new BinaryWriter(stream, Encoding.UTF8))
        { write(writer); writer.Flush(); return stream.ToArray(); }
    }
    static void Header(BinaryWriter writer, long owner, string name)
    { Reference(writer, owner); writer.Write(true); Align(writer); writer.Write(1); writer.Write(987654L); Str(writer, name); }
    static void Reference(BinaryWriter writer, long id) { writer.Write(0); writer.Write(id); }
    static void Str(BinaryWriter writer, string text)
    { byte[] bytes = Encoding.UTF8.GetBytes(text); writer.Write(bytes.Length); writer.Write(bytes); Align(writer); }
    static void Align(BinaryWriter writer) { while (writer.BaseStream.Position % 4 != 0) writer.Write((byte)0); }
    static void Vec(BinaryWriter writer, Vector3 value) { writer.Write(value.x); writer.Write(value.y); writer.Write(value.z); }
    static void Put(byte[] bytes, int offset, int value) => BitConverter.GetBytes(value).CopyTo(bytes, offset);
    static void PutLong(byte[] bytes, int offset, long value) => BitConverter.GetBytes(value).CopyTo(bytes, offset);
    static void PutFloat(byte[] bytes, int offset, float value) => BitConverter.GetBytes(value).CopyTo(bytes, offset);
}
