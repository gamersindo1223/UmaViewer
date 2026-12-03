using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace UmaViewer.Fidelity.Tests
{
    // Pure Photo mode rules. No camera, scene or game asset is touched.
    public class PhotoTests
    {
        [Test]
        public void SizePresetsAreStandardAndPositive()
        {
            Assert.AreEqual(3, PhotoCatalog.SizePresets.Length);
            CollectionAssert.AreEqual(new[] { "1920 × 1080", "2560 × 1440", "3840 × 2160" },
                PhotoCatalog.SizePresets.Select(a => a.Label).ToArray());
            foreach (var preset in PhotoCatalog.SizePresets)
            {
                Assert.Greater(preset.Width, 0);
                Assert.Greater(preset.Height, 0);
                Assert.AreEqual(preset.Width, preset.Size.Width);
                Assert.AreEqual(preset.Height, preset.Size.Height);
            }
        }

        [Test]
        public void ResolveSizeClampsBothDimensions()
        {
            Assert.AreEqual(new PhotoSize(1920, 1080), PhotoCatalog.ResolveSize(1920, 1080));
            Assert.AreEqual(PhotoCatalog.MinDimension, PhotoCatalog.ResolveSize(1, 1).Width);
            Assert.AreEqual(PhotoCatalog.MaxDimension, PhotoCatalog.ResolveSize(99999, 99999).Height);
            Assert.AreEqual(64, PhotoCatalog.ClampDimension(0));
            Assert.AreEqual(7680, PhotoCatalog.ClampDimension(7681));
        }

        [Test]
        public void TryParseSizeAcceptsWhitespaceAndRejectsBadValues()
        {
            PhotoSize size;
            string error;
            Assert.IsTrue(PhotoCatalog.TryParseSize(" 2560 ", "1440", out size, out error));
            Assert.IsNull(error);
            Assert.AreEqual(new PhotoSize(2560, 1440), size);

            Assert.IsTrue(PhotoCatalog.TryParseSize("99999", "99999", out size, out error));
            Assert.AreEqual(new PhotoSize(7680, 7680), size);

            Assert.IsFalse(PhotoCatalog.TryParseSize("abc", "1080", out size, out error));
            Assert.IsNotNull(error);
            Assert.IsFalse(PhotoCatalog.TryParseSize("0", "1080", out size, out error));
            Assert.IsNotNull(error);
            Assert.IsFalse(PhotoCatalog.TryParseSize(null, null, out size, out error));
        }

        [Test]
        public void FileNameIsStableAndCultureIndependent()
        {
            var stamp = new DateTime(2026, 11, 28, 13, 5, 9);
            Assert.AreEqual("uma_20261128_130509_1920x1080.png",
                PhotoCatalog.FileName(stamp, 1920, 1080));
            Assert.AreEqual("uma_20261128_130509_3840x2160.png",
                PhotoCatalog.FileName(stamp, new PhotoSize(3840, 2160)));
        }

        [Test]
        public void CostumeIdsKeepOnlyExactPerCharacterBodies()
        {
            var names = new[]
            {
                "3d/chara/body/bdy1001_00/pfb_bdy1001_00",
                "3d/chara/body/bdy1001_02/pfb_bdy1001_02",
                "3d/chara/body/bdy1001_02/pfb_bdy1001_02",
                "3d/chara/body/bdy1001_02/textures/tex_bdy1001_02_00",
                "3d/chara/body/bdy1001_30/clothes/pfb_bdy1001_30_cloth00",
                "3d/chara/body/bdy0001_00/pfb_bdy0001_00_01_0_0_0",
                "3d/chara/body/bdy1002_00/pfb_bdy1002_00"
            };
            CollectionAssert.AreEqual(new[] { "00", "02" },
                PhotoCatalog.CostumeIds("1001", names).ToArray());
            CollectionAssert.IsEmpty(PhotoCatalog.CostumeIds(null, names));
            CollectionAssert.IsEmpty(PhotoCatalog.CostumeIds("1001", null));
        }

        [Test]
        public void CostumeLabelPrefersTheDressName()
        {
            Assert.AreEqual("Summer uniform", PhotoCatalog.CostumeLabel("02", "Summer uniform"));
            Assert.AreEqual("Outfit 02", PhotoCatalog.CostumeLabel("02", null));
            Assert.AreEqual("Outfit 02", PhotoCatalog.CostumeLabel("02", string.Empty));
        }

        [Test]
        public void PoseFilterAcceptsOnlyLoopBodyMotions()
        {
            Assert.IsTrue(PhotoCatalog.IsPoseMotion("3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_idle01_loop"));
            Assert.IsTrue(PhotoCatalog.IsPoseMotion("3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_idle01_01_loop"));

            string[] rejected =
            {
                "3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_idle01_loop_mirror",
                "3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_idle01_e",
                "3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_idle01_s",
                "3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_idle01_pose",
                "3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_idle01_sl",
                "3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_idle01_cam",
                "3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_idle01_facial",
                "3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_idle01",
                "3d/motion/mini/body/chara/chr1001_00/anm_eve_chr1001_00_idle01_loop",
                "3d/motion/event/prop/chr1001_00/anm_eve_chr1001_00_idle01_loop",
                "3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_act01"
            };
            foreach (string name in rejected)
                Assert.IsFalse(PhotoCatalog.IsPoseMotion(name), name);
        }

        [Test]
        public void PoseAssetNamesPreferOwnCharacterThenFallBack()
        {
            var names = new[]
            {
                "3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_idle01_loop",
                "3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_idle01_loop_mirror",
                "3d/motion/event/body/chara/chr1002_00/anm_eve_chr1002_00_idle02_loop",
                "3d/motion/event/body/chara/chr1002_00/anm_eve_chr1002_00_act01"
            };
            CollectionAssert.AreEqual(
                new[] { "3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_idle01_loop" },
                PhotoCatalog.PoseAssetNames("1001", names).ToArray());

            CollectionAssert.AreEqual(
                new[]
                {
                    "3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_idle01_loop",
                    "3d/motion/event/body/chara/chr1002_00/anm_eve_chr1002_00_idle02_loop"
                },
                PhotoCatalog.PoseAssetNames("9999", names).ToArray());
        }

        [Test]
        public void PoseLabelStripsTheEventPrefixAndLoopSuffix()
        {
            Assert.AreEqual("Idle01",
                PhotoCatalog.PoseLabel("3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_idle01_loop"));
            Assert.AreEqual("Idle01 01",
                PhotoCatalog.PoseLabel("3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_idle01_01_loop"));
            Assert.AreEqual("Act01",
                PhotoCatalog.PoseLabel("3d/motion/event/body/chara/chr1001_00/anm_eve_chr1001_00_act01"));
            Assert.AreEqual(string.Empty, PhotoCatalog.PoseLabel(null));
        }

        [Test]
        public void CaptureAlphaKeepsSolidColorsOpaque()
        {
            Assert.IsTrue(PhotoCatalog.CaptureAlpha(true, PhotoBackgroundKind.Scene));
            Assert.IsTrue(PhotoCatalog.CaptureAlpha(true, PhotoBackgroundKind.Transparent));
            Assert.IsFalse(PhotoCatalog.CaptureAlpha(true, PhotoBackgroundKind.SolidColor));
            Assert.IsFalse(PhotoCatalog.CaptureAlpha(false, PhotoBackgroundKind.Scene));
            Assert.IsFalse(PhotoCatalog.CaptureAlpha(false, PhotoBackgroundKind.Transparent));
            Assert.IsFalse(PhotoCatalog.CaptureAlpha(false, PhotoBackgroundKind.SolidColor));
        }

        [Test]
        public void CameraPresetsAreInsideTheOrbitSliders()
        {
            Assert.AreEqual(6, PhotoCatalog.CameraPresets.Length);
            Assert.AreEqual(PhotoCatalog.CameraPresets.Length,
                PhotoCatalog.CameraPresets.Select(a => a.Label).Distinct().Count());
            foreach (var preset in PhotoCatalog.CameraPresets)
            {
                Assert.GreaterOrEqual(preset.Distance, 1f);
                Assert.LessOrEqual(preset.Distance, 15f);
                Assert.Greater(preset.TargetHeight, 0f);
                Assert.GreaterOrEqual(preset.Fov, 20f);
                Assert.LessOrEqual(preset.Fov, 90f);
                Assert.GreaterOrEqual(preset.Rotation, -180f);
                Assert.LessOrEqual(preset.Rotation, 180f);
            }

            Assert.AreEqual(90f, PhotoCatalog.CameraPresets.Single(a => a.Label == "Profile").Yaw);
            Assert.AreEqual(0f, PhotoCatalog.CameraPresets[0].Yaw);
        }
    }
}
