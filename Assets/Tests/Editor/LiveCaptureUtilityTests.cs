using System;
using System.IO;
using Gallop.Live;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveCaptureUtilityTests
    {
        [Test]
        public void CancelClearsAnArmedRequestBeforeRecorderCreation()
        {
            const string key = "UmaViewer.Fidelity.PendingCapture";
            string previous = UnityEditor.SessionState.GetString(key, "");
            Assert.That(UnityEngine.Object.FindObjectsOfType<LiveFrameRecorder>().Length, Is.Zero,
                "Do not cancel a user's running recorder in this fixture.");
            try
            {
                UnityEditor.SessionState.SetString(key, "synthetic pending request");
                LiveFrameRecorder.Cancel();
                Assert.That(UnityEditor.SessionState.GetString(key, ""), Is.Empty);
            }
            finally
            {
                if (string.IsNullOrEmpty(previous)) UnityEditor.SessionState.EraseString(key);
                else UnityEditor.SessionState.SetString(key, previous);
            }
        }

        [Test]
        public void CaptureDescriptorPreservesAnExistingTarget()
        {
            var gameObject = new GameObject("CaptureDescriptorTest");
            var target = new RenderTexture(64, 32, 24, RenderTextureFormat.ARGB32);
            try
            {
                var camera = gameObject.AddComponent<Camera>();
                camera.targetTexture = target;
                var descriptor = LiveCaptureUtility.CreateCaptureDescriptor(camera, 128, 72);
                Assert.That(descriptor.graphicsFormat, Is.EqualTo(target.graphicsFormat));
                Assert.That(descriptor.width, Is.EqualTo(128));
                Assert.That(descriptor.height, Is.EqualTo(72));
                Assert.That(descriptor.depthBufferBits, Is.EqualTo(target.depth));
                Assert.That(camera.targetTexture, Is.SameAs(target));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(gameObject);
                UnityEngine.Object.DestroyImmediate(target);
            }
        }

        [Test]
        public void CaptureDescriptorDoesNotForceHdrOnAnLdrCamera()
        {
            var gameObject = new GameObject("CaptureLdrTest");
            try
            {
                var camera = gameObject.AddComponent<Camera>();
                camera.allowHDR = false;
                var descriptor = LiveCaptureUtility.CreateCaptureDescriptor(camera, 32, 32);
                var ldr = new RenderTextureDescriptor(32, 32, RenderTextureFormat.Default, 32)
                {
                    sRGB = QualitySettings.activeColorSpace == ColorSpace.Linear
                };
                Assert.That(descriptor.graphicsFormat, Is.EqualTo(ldr.graphicsFormat));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(gameObject);
            }
        }

        [Test]
        public void FailedImageWriteRestoresCameraAndActiveTarget()
        {
            if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset))
                Assert.Ignore("This test exercises the project's Universal Render Pipeline.");

            var gameObject = new GameObject("CaptureCleanupTest");
            var originalTarget = new RenderTexture(32, 32, 24, RenderTextureFormat.ARGB32);
            var originalActive = RenderTexture.active;
            var missingFolder = Path.Combine(Path.GetTempPath(), "umaviewer-capture-" + Guid.NewGuid().ToString("N"));
            Assert.That(Directory.Exists(missingFolder), Is.False);
            try
            {
                originalTarget.Create();
                var camera = gameObject.AddComponent<Camera>();
                camera.enabled = false;
                camera.allowHDR = false;
                camera.cullingMask = 0;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.targetTexture = originalTarget;
                camera.aspect = 1.25f;
                RenderTexture.active = originalTarget;

                Assert.Throws<DirectoryNotFoundException>(() => LiveCaptureUtility.RenderToPng(
                    camera, 32, 32, Path.Combine(missingFolder, "frame.png"), LiveCaptureUtility.Options.Clean));
                Assert.That(camera.targetTexture, Is.SameAs(originalTarget));
                Assert.That(camera.aspect, Is.EqualTo(1.25f));
                Assert.That(RenderTexture.active, Is.SameAs(originalTarget));
            }
            finally
            {
                RenderTexture.active = originalActive;
                UnityEngine.Object.DestroyImmediate(gameObject);
                originalTarget.Release();
                UnityEngine.Object.DestroyImmediate(originalTarget);
            }
        }
    }
}
