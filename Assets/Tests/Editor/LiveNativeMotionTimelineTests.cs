using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Isolated source/pose regression fixture: no bundle, audio, scene load or camera render.
    public sealed class LiveNativeMotionTimelineTests
    {
        GameObject root;
        LiveTimelineControl control;
        LiveTimelineWorkSheet sheet;
        MultiCamera[] cameras;
        Camera main;
        LiveTimelineControl.InsetCamMode oldMode;
        static void Invoke(object target, string name, params object[] args)
        {
            var method = target.GetType().GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.That(method, Is.Not.Null, name); method.Invoke(target, args);
        }
        static T Field<T>(object target, string name)
            => (T)target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(target);
        [SetUp]
        public void Setup()
        {
            oldMode = LiveTimelineControl.InsetMode;
            LiveTimelineControl.InsetMode = LiveTimelineControl.InsetCamMode.HeadAnchor;
            MultiCameraCompositeRenderFeature.Disable();
            root = new GameObject("Native timeline isolation fixture"); root.SetActive(false);
            control = root.AddComponent<LiveTimelineControl>();
            int[] layers = Enumerable.Range(0, 25).ToArray(); layers[0] = 29;
            control.NativeLayers = new LiveNativeModelLayerMap(layers, new[] { 1, 15, 16 });
            cameras = new MultiCamera[4];
            for (int i = 0; i < cameras.Length; i++)
            {
                var node = new GameObject("source " + i); node.transform.SetParent(root.transform, false);
                cameras[i] = node.AddComponent<MultiCamera>(); cameras[i].Initialize();
                cameras[i].transform.position = new Vector3(i + 1, 2, -5);
            }
            control.SetMultiCamera(cameras);
            var mainNode = new GameObject("main"); mainNode.transform.SetParent(root.transform, false);
            main = mainNode.AddComponent<Camera>(); main.enabled = false;
            control.cameraArray[0] = new CacheCamera(main);
            sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>(); sheet.enableAtRuntime = true;
            sheet.multiCameraPosKeys = new List<LiveTimelineMultiCameraPositionData>();
            sheet.multiCameraLookAtKeys = new List<LiveTimelineMultiCameraLookAtData>();
            sheet.cameraPosKeys = new LiveTimelineKeyCameraPositionDataList();
        }
        [TearDown]
        public void Cleanup()
        {
            MultiCameraCompositeRenderFeature.ReleaseAll();
            if (root != null) Object.DestroyImmediate(root);
            if (sheet != null) Object.DestroyImmediate(sheet);
            LiveTimelineControl.InsetMode = oldMode;
        }
        void Pair(int destination, Vector3 position, Vector3 target)
        {
            var positions = new LiveTimelineKeyMultiCameraPositionDataList();
            positions.Add(new LiveTimelineKeyMultiCameraPositionData { frame = 0, position = position,
                setType = LiveCameraPositionType.Direct, enableMultiCamera = false, fadeTime = 0,
                fov = 45, nearClip = .1f, farClip = 100,
                maskType = LiveTimelineKeyMultiCameraPositionData.MaskType.Right });
            sheet.multiCameraPosKeys.Add(new LiveTimelineMultiCameraPositionData { MultiCameraNo = destination, keys = positions });
            var looks = new LiveTimelineKeyMultiCameraLookAtDataList();
            looks.Add(new LiveTimelineKeyMultiCameraLookAtData { frame = 0, position = target,
                lookAtType = LiveCameraLookAtType.Direct });
            sheet.multiCameraLookAtKeys.Add(new LiveTimelineMultiCameraLookAtData { MultiCameraNo = -1, keys = looks });
        }
        [Test]
        public void NativeDofLookAtHistoryUsesGroupOrdinalNotDestinationId()
        {
            var a = new Vector3(5, 3, 8); var b = new Vector3(-2, 4, 9);
            Pair(3, Vector3.zero, a); Pair(2, Vector3.zero, b);
            Invoke(control, "AlterUpdate_MultiCameraLookAt", sheet, 0f);
            var values = Field<Vector3[]>(control, "_multiCameraLookAtArray");
            Assert.That(values[0], Is.EqualTo(a)); Assert.That(values[1], Is.EqualTo(b));
            Assert.That(values[2], Is.EqualTo(Vector3.zero)); Assert.That(values[3], Is.EqualTo(Vector3.zero));
            Assert.That(Vector3.Dot(cameras[3].transform.forward, (a - cameras[3].transform.position).normalized), Is.GreaterThan(.9999f));
            Assert.That(Vector3.Dot(cameras[2].transform.forward, (b - cameras[2].transform.position).normalized), Is.GreaterThan(.9999f));
        }
        [Test]
        public void NativePositionIgnoresDiagnosticHeadAnchorWithoutCreatingAnInsetTarget()
        {
            var position = new Vector3(3, 5, -7);
            Pair(3, position, new Vector3(10, 20, 30));
            typeof(LiveTimelineControl).GetField("_oldFrame", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(control, -1f);
            // Disabled key crosses its native zero-length fade boundary, so pose evaluates
            // while the output panel stays disabled: no RT allocation/render is required.
            Invoke(control, "AlterUpdate_MultiCameraPosition", sheet, 0f);
            Assert.That(cameras[3].transform.position, Is.EqualTo(position));
            Assert.That(cameras[3].GetCamera().targetTexture, Is.Null);
        }
        [Test]
        public void NativeInstalledLayer29IsNotStrippedAsLegacyPostFx()
        {
            sheet.cameraPosKeys.Add(new LiveTimelineKeyCameraPositionData { frame = 0,
                setType = LiveCameraPositionType.Direct, position = Vector3.one,
                nearClip = .1f, farClip = 100, attribute = (LiveTimelineKeyAttribute)0x20000,
                cullingLayer = LiveCameraCullingLayer.NotLayer3d });
            Invoke(control, "AlterUpdate_CameraPos", sheet, 0f);
            Assert.That(main.cullingMask & (1 << 29), Is.Not.Zero,
                "Native TagManager maps Default to29 in this fixture; legacy overlay policy must not erase it.");
        }
    }
}
