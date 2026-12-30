using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Gallop;
using Gallop.Live;
using NUnit.Framework;
using UnityEngine;
using ViewerVrm;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class UmaVrmTests
    {
        static byte[] MakeMinimalVrmGlb(string name, int? slot = null, string specVersion = "1.0", bool includeVrm = true)
        {
            string extras = slot.HasValue ? $",\"extras\":{{\"slot\":{slot.Value}}}" : "";
            string extensions = includeVrm
                ? $",\"extensions\":{{\"VRMC_vrm\":{{\"specVersion\":\"{specVersion}\",\"meta\":{{\"name\":\"{name}\"}}}}}}"
                : "";
            string json = $"{{\"asset\":{{\"version\":\"2.0\"{extras}}}{extensions}}}";
            byte[] jsonBytes = Encoding.UTF8.GetBytes(json);
            int jsonPad = (4 - (jsonBytes.Length & 3)) & 3;
            int jsonChunkLen = jsonBytes.Length + jsonPad;
            byte[] binBytes = new byte[4];
            int total = 12 + 8 + jsonChunkLen + 8 + binBytes.Length;

            using var ms = new MemoryStream(total);
            using var bw = new BinaryWriter(ms, Encoding.UTF8, leaveOpen: true);
            bw.Write(0x46546c67u); // glTF
            bw.Write(2u);
            bw.Write((uint)total);
            bw.Write((uint)jsonChunkLen);
            bw.Write(0x4e4f534au); // JSON
            bw.Write(jsonBytes);
            for (int i = 0; i < jsonPad; i++) bw.Write((byte)0x20);
            bw.Write((uint)binBytes.Length);
            bw.Write(0x004e4942u); // BIN
            bw.Write(binBytes);
            return ms.ToArray();
        }

        [Test]
        public void SelectionResolvesDefault00ExactManualAndRejectsInvalid()
        {
            string dir = Path.Combine(Path.GetTempPath(), "uma-vrm-test-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            try
            {
                string f00 = Path.Combine(dir, "Mai_Sakurajima_00_School.vrm");
                string f01 = Path.Combine(dir, "Mai_Sakurajima_01_Stage.vrm");
                string nonVrm = Path.Combine(dir, "plain.vrm");
                File.WriteAllBytes(f00, MakeMinimalVrmGlb("Mai 00", 0));
                File.WriteAllBytes(f01, MakeMinimalVrmGlb("Mai 01", 1));
                File.WriteAllBytes(nonVrm, MakeMinimalVrmGlb("Plain", includeVrm: false));

                var def = UmaVrmSelection.FromFolder(dir);
                Assert.That(def.ResolvedPath, Is.EqualTo(Path.GetFullPath(f00)));
                Assert.That(def.OutfitSlot, Is.EqualTo(0));
                Assert.That(def.Reason, Is.EqualTo("auto-default-00"));
                Assert.That(def.IsManualFile, Is.False);

                var exact = UmaVrmSelection.FromFolder(dir, 1);
                Assert.That(exact.ResolvedPath, Is.EqualTo(Path.GetFullPath(f01)));
                Assert.That(exact.OutfitSlot, Is.EqualTo(1));
                Assert.That(exact.Reason, Is.EqualTo("auto-exact"));

                var manual = UmaVrmSelection.FromFile(f01);
                Assert.That(manual.ResolvedPath, Is.EqualTo(Path.GetFullPath(f01)));
                Assert.That(manual.IsManualFile, Is.True);
                Assert.That(manual.Reason, Is.EqualTo("manual"));

                Assert.Throws<InvalidDataException>(() => UmaVrmSelection.FromFile(nonVrm));
                Assert.Throws<InvalidDataException>(() => UmaVrmSelection.FromFolder(dir, 99));

                var cli = UmaVrmSelection.ParseCommandLine(new[] { "--vrm-center", dir, "--vrm-outfit", "1" });
                Assert.That(cli.ContainsKey(0), Is.True);
                Assert.That(cli[0].ResolvedPath, Is.EqualTo(Path.GetFullPath(f01)));

                var cliSlot = UmaVrmSelection.ParseCommandLine(new[] { "--vrm-slot", "2=" + f00 });
                Assert.That(cliSlot[2].ResolvedPath, Is.EqualTo(Path.GetFullPath(f00)));

                Assert.Throws<InvalidDataException>(() => UmaVrmSelection.ParseCommandLine(new[] { "--vrm-center", dir, "--vrm-slot", "0=" + f01 }));
                Assert.Throws<InvalidDataException>(() => UmaVrmSelection.ParseCommandLine(new[] { "--vrm-outfit", "0" }));
                Assert.Throws<InvalidDataException>(() => UmaVrmSelection.ParseCommandLine(new[] { "--vrm-slot", "-1=" + f00 }));
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void CommandLineFillRandomKeepsCenter00AndAssignsUniqueOutfits()
        {
            string dir = Path.Combine(Path.GetTempPath(), "uma-vrm-rand-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            try
            {
                for (int i = 0; i < 6; i++)
                {
                    string f = Path.Combine(dir, $"Mai_{i:00}_Outfit.vrm");
                    File.WriteAllBytes(f, MakeMinimalVrmGlb($"Mai {i:00}", i));
                }

                var map = UmaVrmSelection.ParseCommandLine(
                    new[] { "--vrm-center", dir, "--vrm-outfit", "0", "--vrm-fill-random", dir, "--vrm-seed", "42" },
                    rosterCount: 5);
                Assert.That(map.Count, Is.EqualTo(5));
                Assert.That(map[0].OutfitSlot, Is.EqualTo(0));
                Assert.That(map[0].Reason, Is.EqualTo("auto-exact"));

                var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < 5; i++)
                {
                    Assert.That(paths.Add(map[i].ResolvedPath), Is.True, "Duplicate VRM assigned at slot " + i);
                    if (i > 0) Assert.That(map[i].Reason, Is.EqualTo("auto-random-unique"));
                }

                Assert.Throws<InvalidDataException>(() => UmaVrmSelection.ParseCommandLine(
                    new[] { "--vrm-center", dir, "--vrm-outfit", "0", "--vrm-fill-random", dir },
                    rosterCount: 10));
                Assert.Throws<InvalidDataException>(() => UmaVrmSelection.ParseCommandLine(
                    new[] { "--vrm-seed", "1" }, rosterCount: 3));
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void FaceMappingCoversAllFiveVowelsMoodsSplitBlinkAndGaze()
        {
            var target = ScriptableObject.CreateInstance<FaceDrivenKeyTarget>();
            try
            {
                FacialMorph Mouth(FacialMouthId id, float weight = 0f)
                {
                    var m = new FacialMorph { index = (int)id, weight = weight, tag = id.ToString() };
                    target.MouthMorphs.Add(m);
                    return m;
                }
                FacialMorph Eye(FacialEyeId id, bool left, float weight = 0f)
                {
                    var m = new FacialMorph { index = (int)id, direction = left, weight = weight, tag = id.ToString() };
                    target.EyeMorphs.Add(m);
                    return m;
                }

                var aS = Mouth(FacialMouthId.TalkA_A_S);
                var aL = Mouth(FacialMouthId.TalkB_A_L);
                var iC = Mouth(FacialMouthId.TalkC_I);
                var uL = Mouth(FacialMouthId.TalkA_U_L);
                var eL = Mouth(FacialMouthId.TalkB_E_L);
                var oL = Mouth(FacialMouthId.TalkA_O_L);
                var happyM = Mouth(FacialMouthId.WaraiA);
                var closeL = Eye(FacialEyeId.CloseA, true);
                var closeR = Eye(FacialEyeId.CloseA, false);
                var waraiL = Eye(FacialEyeId.WaraiA, true);
                var waraiR = Eye(FacialEyeId.WaraiA, false);
                target.LeftEyeXrange = Eye(FacialEyeId.XRange, true);
                target.RightEyeXrange = Eye(FacialEyeId.XRange, false);
                target.LeftEyeYrange = Eye(FacialEyeId.YRange, true);
                target.RightEyeYrange = Eye(FacialEyeId.YRange, false);

                aS.weight = 1f;
                var pA = UmaVrmFace.Read(target);
                Assert.That(pA.A, Is.EqualTo(0.7f).Within(1e-4f));
                Assert.That(pA.I + pA.U + pA.E + pA.O, Is.EqualTo(0f));

                aS.weight = 0f; aL.weight = 1f;
                Assert.That(UmaVrmFace.Read(target).A, Is.EqualTo(1f).Within(1e-4f));
                aL.weight = 0f;

                iC.weight = 0.8f;
                Assert.That(UmaVrmFace.Read(target).I, Is.EqualTo(0.8f).Within(1e-4f));
                iC.weight = 0f;

                uL.weight = 0.9f;
                Assert.That(UmaVrmFace.Read(target).U, Is.EqualTo(0.9f).Within(1e-4f));
                uL.weight = 0f;

                eL.weight = 0.75f;
                Assert.That(UmaVrmFace.Read(target).E, Is.EqualTo(0.75f).Within(1e-4f));
                eL.weight = 0f;

                oL.weight = 0.6f;
                Assert.That(UmaVrmFace.Read(target).O, Is.EqualTo(0.6f).Within(1e-4f));
                oL.weight = 0f;

                // Split blink L vs R
                closeL.weight = 1f; closeR.weight = 0f;
                var blink = UmaVrmFace.Read(target);
                Assert.That(blink.BlinkL, Is.EqualTo(1f).Within(1e-4f));
                Assert.That(blink.BlinkR, Is.EqualTo(0f));
                closeL.weight = 0f;

                // Asymmetric smiling wink drives only that eye's blink, not bilateral happy
                waraiL.weight = 0.9f; waraiR.weight = 0f;
                var wink = UmaVrmFace.Read(target);
                Assert.That(wink.BlinkL, Is.EqualTo(0.9f).Within(1e-4f));
                Assert.That(wink.BlinkR, Is.EqualTo(0f));
                Assert.That(wink.Happy, Is.EqualTo(0f));

                // Bilateral smiling eyes + mouth map to Happy
                waraiR.weight = 0.9f; happyM.weight = 0.5f;
                var smile = UmaVrmFace.Read(target);
                Assert.That(smile.Happy, Is.EqualTo(0.9f).Within(1e-4f));
                Assert.That(smile.BlinkL, Is.EqualTo(0f));

                // Singing while smiling keeps total vowel + mood <= 1.0 (prevents jaw over-opening)
                // and preserves smiling-eye closure without exceeding 1.0 eyelid closure.
                waraiL.weight = 1f; waraiR.weight = 1f; oL.weight = 0.75f;
                var singSmile = UmaVrmFace.Read(target);
                Assert.That(singSmile.O, Is.EqualTo(0.75f).Within(1e-4f));
                Assert.That(singSmile.Happy, Is.EqualTo(0.25f).Within(1e-4f));
                Assert.That(singSmile.O + singSmile.Happy, Is.LessThanOrEqualTo(1.0001f));
                Assert.That(singSmile.BlinkL, Is.EqualTo(0.75f).Within(1e-4f));
                Assert.That(singSmile.BlinkR, Is.EqualTo(0.75f).Within(1e-4f));
                Assert.That(singSmile.Happy + singSmile.BlinkL, Is.LessThanOrEqualTo(1.0001f));
                waraiL.weight = waraiR.weight = happyM.weight = oL.weight = 0f;

                // Gaze matches SetEyeTrack(x, y) -> (lx=x, ly=y, rx=x, ry=-y)
                target.LeftEyeXrange.weight = 0.5f; target.RightEyeXrange.weight = 0.5f;
                target.LeftEyeYrange.weight = 0.5f; target.RightEyeYrange.weight = -0.5f;
                var gaze = UmaVrmFace.Read(target);
                Assert.That(gaze.Yaw, Is.EqualTo(15f).Within(1e-3f));
                Assert.That(gaze.Pitch, Is.EqualTo(10f).Within(1e-3f));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(target);
            }
        }

        [TestCase(true)]
        [TestCase(false)]
        public void PoseBindAlignsHeightFacingLimbsAndScale(bool withUpperChest)
        {
            var cleanup = new List<GameObject>();
            Transform Make(string name, Transform parent, Vector3 worldPos)
            {
                var go = new GameObject(name);
                if (parent == null) cleanup.Add(go);
                else go.transform.SetParent(parent, true);
                go.transform.position = worldPos;
                return go.transform;
            }

            try
            {
                // Build synthetic Uma skeleton (facing +Z, height 1.50m, A-pose arms).
                var srcRoot = Make("SrcRoot", null, Vector3.zero);
                var src = new Dictionary<string, Transform>();
                src["Hip"] = Make("Hip", srcRoot, new Vector3(0f, 0.90f, 0f));
                src["Waist"] = Make("Waist", src["Hip"], new Vector3(0f, 1.00f, 0f));
                src["Spine"] = Make("Spine", src["Waist"], new Vector3(0f, 1.15f, 0f));
                src["Chest"] = Make("Chest", src["Spine"], new Vector3(0f, 1.30f, 0f));
                src["Neck"] = Make("Neck", src["Chest"], new Vector3(0f, 1.42f, 0f));
                src["Head"] = Make("Head", src["Neck"], new Vector3(0f, 1.55f, 0f));
                src["Arm_L"] = Make("Arm_L", src["Chest"], new Vector3(-0.18f, 1.35f, 0f));
                src["Elbow_L"] = Make("Elbow_L", src["Arm_L"], new Vector3(-0.36f, 1.15f, 0f));
                src["Wrist_L"] = Make("Wrist_L", src["Elbow_L"], new Vector3(-0.52f, 0.98f, 0f));
                src["Arm_R"] = Make("Arm_R", src["Chest"], new Vector3(0.18f, 1.35f, 0f));
                src["Elbow_R"] = Make("Elbow_R", src["Arm_R"], new Vector3(0.36f, 1.15f, 0f));
                src["Wrist_R"] = Make("Wrist_R", src["Elbow_R"], new Vector3(0.52f, 0.98f, 0f));
                src["Thigh_L"] = Make("Thigh_L", src["Hip"], new Vector3(-0.10f, 0.85f, 0f));
                src["Knee_L"] = Make("Knee_L", src["Thigh_L"], new Vector3(-0.10f, 0.45f, 0f));
                src["Ankle_L"] = Make("Ankle_L", src["Knee_L"], new Vector3(-0.10f, 0.05f, 0f));
                src["Thigh_R"] = Make("Thigh_R", src["Hip"], new Vector3(0.10f, 0.85f, 0f));
                src["Knee_R"] = Make("Knee_R", src["Thigh_R"], new Vector3(0.10f, 0.45f, 0f));
                src["Ankle_R"] = Make("Ankle_R", src["Knee_R"], new Vector3(0.10f, 0.05f, 0f));

                // Build synthetic VRM rig (2x taller, T-pose arms, rotated 180 deg initially).
                var dstRoot = Make("VrmRoot", null, new Vector3(5f, 0f, 0f));
                var dst = new Dictionary<HumanBodyBones, Transform>();
                dst[HumanBodyBones.Hips] = Make("Hips", dstRoot, new Vector3(5f, 1.80f, 0f));
                dst[HumanBodyBones.Spine] = Make("Spine", dst[HumanBodyBones.Hips], new Vector3(5f, 2.00f, 0f));
                dst[HumanBodyBones.Chest] = Make("Chest", dst[HumanBodyBones.Spine], new Vector3(5f, 2.30f, 0f));
                Transform chestTop = dst[HumanBodyBones.Chest];
                if (withUpperChest)
                {
                    dst[HumanBodyBones.UpperChest] = Make("UpperChest", chestTop, new Vector3(5f, 2.60f, 0f));
                    chestTop = dst[HumanBodyBones.UpperChest];
                }
                dst[HumanBodyBones.Neck] = Make("Neck", chestTop, new Vector3(5f, 2.84f, 0f));
                dst[HumanBodyBones.Head] = Make("Head", dst[HumanBodyBones.Neck], new Vector3(5f, 3.10f, 0f));
                dst[HumanBodyBones.LeftUpperArm] = Make("L_Arm", chestTop, new Vector3(5.36f, 2.70f, 0f));
                dst[HumanBodyBones.LeftLowerArm] = Make("L_Elbow", dst[HumanBodyBones.LeftUpperArm], new Vector3(5.86f, 2.70f, 0f));
                dst[HumanBodyBones.LeftHand] = Make("L_Hand", dst[HumanBodyBones.LeftLowerArm], new Vector3(6.30f, 2.70f, 0f));
                dst[HumanBodyBones.RightUpperArm] = Make("R_Arm", chestTop, new Vector3(4.64f, 2.70f, 0f));
                dst[HumanBodyBones.RightLowerArm] = Make("R_Elbow", dst[HumanBodyBones.RightUpperArm], new Vector3(4.14f, 2.70f, 0f));
                dst[HumanBodyBones.RightHand] = Make("R_Hand", dst[HumanBodyBones.RightLowerArm], new Vector3(3.70f, 2.70f, 0f));
                dst[HumanBodyBones.LeftUpperLeg] = Make("L_Thigh", dst[HumanBodyBones.Hips], new Vector3(5.20f, 1.70f, 0f));
                dst[HumanBodyBones.LeftLowerLeg] = Make("L_Knee", dst[HumanBodyBones.LeftUpperLeg], new Vector3(5.20f, 0.90f, 0f));
                dst[HumanBodyBones.LeftFoot] = Make("L_Ankle", dst[HumanBodyBones.LeftLowerLeg], new Vector3(5.20f, 0.10f, 0f));
                dst[HumanBodyBones.RightUpperLeg] = Make("R_Thigh", dst[HumanBodyBones.Hips], new Vector3(4.80f, 1.70f, 0f));
                dst[HumanBodyBones.RightLowerLeg] = Make("R_Knee", dst[HumanBodyBones.RightUpperLeg], new Vector3(4.80f, 0.90f, 0f));
                dst[HumanBodyBones.RightFoot] = Make("R_Ankle", dst[HumanBodyBones.RightLowerLeg], new Vector3(4.80f, 0.10f, 0f));

                var pose = UmaVrmPose.Bind(
                    name => src.TryGetValue(name, out var t) ? t : null,
                    bone => dst.TryGetValue(bone, out var t) ? t : null,
                    dstRoot);

                Assert.That(pose.BaseScale, Is.EqualTo(0.5f).Within(1e-3f));
                Assert.That(pose.JointCount, Is.EqualTo(withUpperChest ? 18 : 17));

                // Move source hip & apply; VRM hip follows exact world position and A-pose arm direction.
                src["Hip"].position = new Vector3(1.25f, 0.95f, -0.4f);
                pose.Apply(1f);
                Assert.That(Vector3.Distance(dst[HumanBodyBones.Hips].position, src["Hip"].position), Is.LessThan(1e-4f));

                var srcArmDir = (src["Elbow_L"].position - src["Arm_L"].position).normalized;
                var dstArmDir = (dst[HumanBodyBones.LeftLowerArm].position - dst[HumanBodyBones.LeftUpperArm].position).normalized;
                Assert.That(Vector3.Dot(srcArmDir, dstArmDir), Is.GreaterThan(0.999f));

                // Scale factor updates VRM root scale cleanly.
                pose.Apply(1.2f);
                Assert.That(dstRoot.localScale.y, Is.EqualTo(0.6f).Within(1e-3f));
            }
            finally
            {
                foreach (var go in cleanup) UnityEngine.Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void OutfitSuppressionHidesAllNativeModelsAcrossSwitchesAndRestoresCleanly()
        {
            var owned = new List<UnityEngine.Object>();
            var loaded = new List<LiveLoadedModelParts>();
            LiveActiveOutfitOwner owner = null;
            T Own<T>(T item) where T : UnityEngine.Object { owned.Add(item); return item; }
            try
            {
                var data = new LiveModelDataSource(new[] { LiveModelPlanTests.Dress() },
                    new[] { LiveModelPlanTests.Chara() }, LiveModelPlanTests.BaseAssets());
                var plan = LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(second: 7, secondColor: 3), data);
                var root = Own(new GameObject("VrmOwnerFixture"));
                LiveLoadedModelParts MakeParts(LiveModelPlan modelPlan)
                {
                    var container = Own(new GameObject("Outfit" + modelPlan.DressIndex)).AddComponent<UmaContainerCharacter>();
                    container.transform.SetParent(root.transform, false);
                    var body = Own(new GameObject("Body")); body.transform.SetParent(container.transform, false);
                    var renderer = Own(new GameObject("M_Body")).AddComponent<MeshRenderer>();
                    renderer.transform.SetParent(body.transform, false);
                    var entry = new UmaDatabaseEntry { Name = modelPlan.AssetKey(LiveModelResourceRole.Body), Type = UmaFileType._3d_cutt };
                    container.Body = body;
                    var parts = new LiveLoadedModelParts(modelPlan, container, new List<LiveLoadedModelResource> {
                        new LiveLoadedModelResource(entry, LiveModelResourceRole.Body, body) }, new Dictionary<string, Texture>(), () => { });
                    loaded.Add(parts);
                    return parts;
                }
                var first = MakeParts(plan.Models[0]);
                var second = MakeParts(plan.Models[1]);
                owner = root.AddComponent<LiveActiveOutfitOwner>();
                owner.Initialize(plan, new[] { first, second }, _ => { }, _ => { });

                Assert.That(first.AllRenderers[0].forceRenderingOff, Is.False);
                Assert.That(second.AllRenderers[0].forceRenderingOff, Is.True);

                owner.SetNativeVisualsSuppressed(true);
                Assert.That(owner.NativeVisualsSuppressed, Is.True);
                Assert.That(first.AllRenderers[0].forceRenderingOff, Is.True);
                Assert.That(second.AllRenderers[0].forceRenderingOff, Is.True);

                // Outfit switch and refresh keep native renderers suppressed while VRM guest owns visuals.
                owner.SetActiveModel(1);
                owner.RefreshRendererGates();
                Assert.That(first.AllRenderers[0].forceRenderingOff, Is.True);
                Assert.That(second.AllRenderers[0].forceRenderingOff, Is.True);

                // Unsuppress restores active outfit visibility without leaking inactive outfit.
                owner.SetNativeVisualsSuppressed(false);
                Assert.That(owner.NativeVisualsSuppressed, Is.False);
                Assert.That(first.AllRenderers[0].forceRenderingOff, Is.True);
                Assert.That(second.AllRenderers[0].forceRenderingOff, Is.False);
            }
            finally
            {
                owner?.Dispose();
                foreach (var parts in loaded) parts.Dispose();
                for (int i = owned.Count - 1; i >= 0; i--) if (owned[i] != null) UnityEngine.Object.DestroyImmediate(owned[i]);
            }
        }

        [Test]
        public void CharacterLoadPreservesVrmOnPrimarySlotAndDoesNotDuplicateOnExpansion()
        {
            string dir = Path.Combine(Path.GetTempPath(), "uma-vrm-expand-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            var go = new GameObject("SelectorFixture");
            try
            {
                string file = Path.Combine(dir, "Mai_Sakurajima_00_School.vrm");
                File.WriteAllBytes(file, MakeMinimalVrmGlb("Mai 00", 0));
                var vrm = UmaVrmSelection.FromFolder(dir);

                var data = new LiveModelDataSource(new[] { LiveModelPlanTests.Dress() },
                    new[] { LiveModelPlanTests.Chara() }, LiveModelPlanTests.BaseAssets());
                var plan = LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(), data);
                var chara = new CharaEntry { Id = plan.Context.Selection.IdentityId, Name = "Driver" };

                var sel = go.AddComponent<LiveCharacterSelect>();
                sel.SetNative(chara, plan);
                sel.VrmOverride = vrm;
                Assert.That(sel.IsEmpty, Is.False);

                var resolved = LiveCharacterLoad.ResolveSelection(0, sel, data);
                Assert.That(resolved.VrmOverride, Is.SameAs(vrm));

                var settings = LiveSettingsParser.Parse("id,type,param1,param2,param3,param4,param5\n1,13,0,,,,\n");
                var expanded = LiveCharacterLoad.Expand(settings, new[] { resolved }, 20, data);
                Assert.That(expanded.Count, Is.EqualTo(2));
                Assert.That(expanded[0].VrmOverride, Is.SameAs(vrm));
                Assert.That(expanded[1].IsExpansion, Is.True);
                Assert.That(expanded[1].VrmOverride, Is.Null);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void StandaloneRecordArgsFailClosedAndAcceptFreshDirectory()
        {
            Assert.That(LiveRehearsalCapture.TryParseStandaloneArgs(Array.Empty<string>(), out _, out string err0), Is.False);
            Assert.That(err0, Is.Null);

            Assert.That(LiveRehearsalCapture.TryParseStandaloneArgs(new[] { "--record-live", "1083" }, out _, out string err1), Is.False);
            Assert.That(err1, Is.Not.Null);

            string dir = Path.Combine(Path.GetTempPath(), "uma-rec-test-" + Guid.NewGuid().ToString("N"));
            string fakeFfmpeg = Path.Combine(dir, "ffmpeg.exe");
            string outDir = Path.Combine(dir, "out");
            Directory.CreateDirectory(dir);
            try
            {
                File.WriteAllBytes(fakeFfmpeg, new byte[] { 0 });
                Assert.That(LiveRehearsalCapture.TryParseStandaloneArgs(
                    new[] { "--record-live", "1083", "--record-out", outDir, "--record-ffmpeg", fakeFfmpeg, "--record-seconds", "12.5" },
                    out var req, out string err2), Is.True);
                Assert.That(err2, Is.Null);
                Assert.That(req.MusicId, Is.EqualTo(1083));
                Assert.That(req.OutputDir, Is.EqualTo(Path.GetFullPath(outDir)));
                Assert.That(req.FfmpegPath, Is.EqualTo(Path.GetFullPath(fakeFfmpeg)));
                Assert.That(req.MaxSeconds, Is.EqualTo(12.5f).Within(1e-4f));

                File.WriteAllBytes(Path.Combine(outDir, "picture.mp4"), new byte[] { 0 });
                Assert.That(LiveRehearsalCapture.TryParseStandaloneArgs(
                    new[] { "--record-live", "1083", "--record-out", outDir, "--record-ffmpeg", fakeFfmpeg },
                    out _, out string err3), Is.False);
                Assert.That(err3, Does.Contain("fresh"));
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void OptionalRealVrmSkirtClearancePreventsPenetrationAndLiningZFighting()
        {
            string vrmPath = Environment.GetEnvironmentVariable("UMA_TEST_VRM_PATH");
            if (string.IsNullOrEmpty(vrmPath) || !File.Exists(vrmPath))
            {
                Assert.Pass("UMA_TEST_VRM_PATH not set; skipping real-asset skirt clearance probe.");
                return;
            }

            using var avatar = VrmAvatar.LoadAsync(vrmPath).GetAwaiter().GetResult();
            avatar.Show();
            Assert.That(avatar.HasSkirtClearance, Is.True, "Expected SkirtClearance active on VRM.");
            avatar.StartSkirtCheck();

            var hips = avatar.Bone(HumanBodyBones.Hips);
            var left = avatar.Bone(HumanBodyBones.LeftUpperLeg);
            var right = avatar.Bone(HumanBodyBones.RightUpperLeg);
            var leftKnee = avatar.Bone(HumanBodyBones.LeftLowerLeg);
            var rightKnee = avatar.Bone(HumanBodyBones.RightLowerLeg);
            Assert.That(hips, Is.Not.Null);
            Assert.That(left, Is.Not.Null);
            Assert.That(right, Is.Not.Null);

            // Exercise forward bend, side lean, scissor split (previous 0.35mm failure pose), and bent knees,
            // including a zero-delta paused call (delta=0, reset=false) to verify unconditional clearance.
            var poses = new (Vector3 lEuler, Vector3 rEuler, Vector3 lkEuler, Vector3 rkEuler, float dt, bool reset)[]
            {
                (new Vector3(45f, 0f, -20f), new Vector3(45f, 0f, -15f), Vector3.zero, Vector3.zero, 0f, true),
                (new Vector3(60f, 15f, -25f), new Vector3(60f, -15f, 25f), new Vector3(-70f, 0f, 0f), new Vector3(-70f, 0f, 0f), 1f / 30f, false),
                (new Vector3(86f, 39f, -22f), new Vector3(-71f, 53f, 44f), new Vector3(-30f, 0f, 0f), new Vector3(-20f, 0f, 0f), 0f, false),
                (new Vector3(-40f, 0f, 0f), new Vector3(55f, 0f, 0f), new Vector3(-60f, 0f, 0f), new Vector3(-50f, 0f, 0f), 1f / 30f, false),
            };

            float t = 0f;
            foreach (var p in poses)
            {
                left.localRotation = Quaternion.Euler(p.lEuler);
                right.localRotation = Quaternion.Euler(p.rEuler);
                if (leftKnee) leftKnee.localRotation = Quaternion.Euler(p.lkEuler);
                if (rightKnee) rightKnee.localRotation = Quaternion.Euler(p.rkEuler);
                avatar.Process(p.dt, p.reset);
                t += 0.1f;
                avatar.CheckSkirt(t, transport: false);
            }

            Assert.That(avatar.EndSkirtCheck(poses.Length, expectedTransport: -1), Is.True,
                $"Skirt clearance penetrated capsule: stats={avatar.SkirtStats}");

            // On dual-shell skirts (e.g. outer pleats + inner lining), pair each front-thigh inner vertex
            // with its closest outer vertex at rest and verify outer stays outside inner when bent (no Z-fighting).
            foreach (var skin in avatar.Root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var mesh = skin.sharedMesh;
                if (!mesh || mesh.subMeshCount < 2) continue;
                if (!skin.name.Contains("Skirt", StringComparison.OrdinalIgnoreCase)) continue;
                var mats = skin.sharedMaterials;
                int outerSub = 0, innerSub = 1;
                for (int s = 0; s < mats.Length && s < mesh.subMeshCount; s++)
                {
                    if (mats[s] && mats[s].name.IndexOf("Lining", StringComparison.OrdinalIgnoreCase) >= 0) innerSub = s;
                    if (mats[s] && mats[s].name.IndexOf("Pleat", StringComparison.OrdinalIgnoreCase) >= 0) outerSub = s;
                }
                if (outerSub == innerSub) continue;

                // Reset to rest pose to match inner->outer vertex pairs (< 5mm apart in bind pose).
                left.localRotation = Quaternion.identity;
                right.localRotation = Quaternion.identity;
                avatar.Process(0f, true);
                var restBaked = new Mesh();
                var bentBaked = new Mesh();
                try
                {
                    skin.BakeMesh(restBaked);
                    var rVerts = restBaked.vertices;
                    var worldRest = Matrix4x4.TRS(skin.transform.position, skin.transform.rotation, Vector3.one);
                    var toHipRest = hips.worldToLocalMatrix * worldRest;
                    var outerVerts = new HashSet<int>(mesh.GetIndices(outerSub));
                    var innerVerts = new HashSet<int>(mesh.GetIndices(innerSub));
                    var outerPts = new List<(int vi, Vector3 p)>(outerVerts.Count);
                    foreach (int vi in outerVerts) outerPts.Add((vi, toHipRest.MultiplyPoint3x4(rVerts[vi])));

                    var pairs = new List<(int innerVi, int outerVi)>();
                    foreach (int vi in innerVerts)
                    {
                        var p = toHipRest.MultiplyPoint3x4(rVerts[vi]);
                        if (p.y > -0.10f || p.y < -0.22f || p.z > -0.04f) continue;
                        int best = -1; float bestSq = 0.006f * 0.006f;
                        for (int k = 0; k < outerPts.Count; k++)
                        {
                            float sq = (outerPts[k].p - p).sqrMagnitude;
                            if (sq < bestSq) { bestSq = sq; best = outerPts[k].vi; }
                        }
                        if (best >= 0) pairs.Add((vi, best));
                    }
                    Assert.That(pairs.Count, Is.GreaterThan(20), "Expected matched front-thigh inner/outer pairs.");

                    left.localRotation = Quaternion.Euler(45f, 0f, -20f);
                    right.localRotation = Quaternion.Euler(45f, 0f, -15f);
                    avatar.Process(0f, false);
                    skin.BakeMesh(bentBaked);
                    var bVerts = bentBaked.vertices;
                    var worldBent = Matrix4x4.TRS(skin.transform.position, skin.transform.rotation, Vector3.one);
                    var toHipBent = hips.worldToLocalMatrix * worldBent;

                    var seps = new List<float>(pairs.Count);
                    foreach (var (ivi, ovi) in pairs)
                    {
                        var pi = toHipBent.MultiplyPoint3x4(bVerts[ivi]);
                        var po = toHipBent.MultiplyPoint3x4(bVerts[ovi]);
                        float ri = Mathf.Sqrt(pi.x * pi.x + pi.z * pi.z);
                        float ro = Mathf.Sqrt(po.x * po.x + po.z * po.z);
                        seps.Add(ro - ri);
                    }
                    seps.Sort();
                    float p10 = seps[seps.Count / 10];
                    float p50 = seps[seps.Count / 2];
                    Debug.Log($"[UmaVrmTest] Dual-shell separation pairs={pairs.Count} p10={p10 * 1000f:F2}mm p50={p50 * 1000f:F2}mm");
                    Assert.That(p50, Is.GreaterThan(0.002f),
                        $"Outer pleats collapsed onto inner lining (median sep={p50 * 1000f:F2}mm) — would Z-fight.");
                    Assert.That(p10, Is.GreaterThan(0.0005f),
                        $"Lower-decile outer pleats collapsed onto inner lining (p10 sep={p10 * 1000f:F2}mm) — would Z-fight.");
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(restBaked);
                    UnityEngine.Object.DestroyImmediate(bentBaked);
                }
            }
        }
    }
}
