using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using Gallop.Live;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveNativeRosterUiTests
    {
        static LiveModelDataSource Data() => new LiveModelDataSource(new[] { LiveModelPlanTests.Dress() },
            new[] { LiveModelPlanTests.Chara() }, LiveModelPlanTests.BaseAssets());
        static LiveReferenceRosterSnapshotMember Member(int vocal = 0) => new LiveReferenceRosterSnapshotMember(1, 1, 1001,
            7, 2, 7, 3, 1001, 0, 0, vocal, 34, 35);

        [Test]
        public void NativeUiConsumesBothOutfitsHeadsColorsAndVocalWithoutReconstructingPlan()
        {
            var request = LiveReferenceRosterRequest.CustomSnapshot(7331, 1, "explicit diagnostic cast", new[] { Member(1077) });
            var result = LiveReferenceRoster.BuildNativeRoster(request, Array.Empty<DataRow>(), Array.Empty<DataRow>(),
                new[] { new CharaEntry { Id = 1001, Name = "display" } }, Data());
            Assert.That(result.Errors, Is.Empty);
            var go = new GameObject("NativeUiSelector");
            try
            {
                var selector = go.AddComponent<LiveCharacterSelect>(); selector.SetReference(result.Members[0]);
                Assert.That(LiveNativeRosterUi.Matches(selector, result.Members[0]), Is.True);
                var snapshot = LiveNativeRosterUi.ToSnapshot(1, selector.ActorPlan);
                Assert.That(snapshot.SecondDressId, Is.EqualTo(7));
                Assert.That(snapshot.SecondDressColor, Is.EqualTo(3));
                Assert.That(snapshot.HeadSubId, Is.Zero); Assert.That(snapshot.SecondHeadSubId, Is.Zero);
                Assert.That(snapshot.ColorSetId, Is.EqualTo(34)); Assert.That(snapshot.SecondColorSetId, Is.EqualTo(35));
                Assert.That(snapshot.VocalCharaId, Is.EqualTo(1077));
                selector.CostumeId = "user changed costume";
                Assert.That(LiveNativeRosterUi.Matches(selector, result.Members[0]), Is.False);
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void RawIdentityWithoutUiNameIsNotExcludedAndDisplayRowsAreCopied()
        {
            var request = LiveReferenceRosterRequest.FreeChoice(7331, 1, "user chosen", new[] { Member() });
            var rawOnly = LiveReferenceRoster.BuildNativeRoster(request, Array.Empty<DataRow>(), Array.Empty<DataRow>(),
                Array.Empty<CharaEntry>(), Data());
            Assert.That(rawOnly.Errors, Is.Empty);
            Assert.That(rawOnly.Members[0].Character.Id, Is.EqualTo(1001));
            var display = new CharaEntry { Id = 1001, Name = "before" };
            var emptyName = LiveReferenceRoster.BuildNativeRoster(request, Array.Empty<DataRow>(), Array.Empty<DataRow>(),
                new[] { new CharaEntry { Id=1001, Name="" } }, Data());
            Assert.That(emptyName.Members[0].Character.Name, Is.EqualTo("1001"));
            var named = LiveReferenceRoster.BuildNativeRoster(request, Array.Empty<DataRow>(), Array.Empty<DataRow>(), new[] { display }, Data());
            display.Id = 42; display.Name = "mutated";
            Assert.That(named.Members[0].Character.Id, Is.EqualTo(1001));
            Assert.That(named.Members[0].Character.Name, Is.EqualTo("before"));
        }

        [Test]
        public void MissingEditableSlotIsExplicitAndNeverRandomFilled()
        {
            var go = new GameObject("EmptyNativeSelector");
            try
            {
                var selector = go.AddComponent<LiveCharacterSelect>();
                var error = Assert.Throws<InvalidOperationException>(() => LiveNativeRosterUi.BuildFreeChoice(7331, 1,
                    "manual", new[] { selector }, Array.Empty<DataRow>(), Array.Empty<CharaEntry>(), Data()));
                Assert.That(error.Message, Does.Contain("position 1"));
                Assert.That(selector.CharaEntry, Is.Null);
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void NativeRequestApiRetainsAllExplicitSourcesAndNoPerMusicWhitelist()
        {
            Assert.That(typeof(UmaViewerUI).GetMethod("PlayLiveReference", new[] { typeof(LiveReferenceRosterRequest), typeof(int), typeof(int) }), Is.Not.Null);
            Assert.That(typeof(UmaViewerUI).GetMethod("ApplyLiveReferenceRoster", new[] { typeof(LiveReferenceRosterRequest), typeof(int), typeof(int) }), Is.Not.Null);
            foreach (int id in new[] { 37, 7331, 123456 })
            {
                var request = LiveReferenceRosterRequest.FreeChoice(id, 1, "explicit", new[] { Member() });
                var result = LiveReferenceRoster.BuildNativeRoster(request, Array.Empty<DataRow>(), Array.Empty<DataRow>(), Array.Empty<CharaEntry>(), Data());
                Assert.That(result.Success, Is.True);
                Assert.That(result.Request.MusicId, Is.EqualTo(id));
            }
        }

        [Test]
        public void NativeFailuresKeepEveryUnresolvedActorInsteadOfAnExcludedPass()
        {
            var request = LiveReferenceRosterRequest.FreeChoice(7331, 2, "invalid actors", new[] {
                new LiveReferenceRosterSnapshotMember(1,1,7777,7,0,-1,0,7777,0),
                new LiveReferenceRosterSnapshotMember(2,1,8888,7,0,-1,0,8888,0) });
            var result = LiveReferenceRoster.BuildNativeRoster(request, Array.Empty<DataRow>(), Array.Empty<DataRow>(), Array.Empty<CharaEntry>(), Data());
            Assert.That(result.Success, Is.False); Assert.That(result.Members, Is.Empty);
            Assert.That(result.Errors.Count, Is.EqualTo(2));
            Assert.That(result.Errors[0], Does.Contain("7777")); Assert.That(result.Errors[1], Does.Contain("8888"));
        }

        static LiveModelDataSource OrdinaryData()
        {
            // Synthetic native rows/assets; the default outfit identity comes from Builder's
            // retained upstream viewer policy, not a per-song replacement/recommendation.
            var assets = LiveModelPlanTests.BaseAssets();
            const string body = "3d/chara/body/bdy0002_00/pfb_bdy0002_00_00_1_0_2";
            assets.Add(body, new UmaDatabaseEntry { Name = body, Type = UmaFileType._3d_cutt });
            foreach (string role in new[] { "diff", "base", "ctrl", "shad_c" })
            {
                string skin = role == "base" || role == "ctrl" ? "0" : "1";
                string key = "3d/chara/body/bdy0002_00/textures/tex_bdy0002_00_00_" + skin + "_2_" + role;
                assets.Add(key, new UmaDatabaseEntry { Name = key, Type = UmaFileType._3d_cutt });
            }
            for (int i = 2; i <= 4; i++)
            {
                string head = "3d/chara/head/chr100" + i + "_00/pfb_chr100" + i + "_00";
                assets.Add(head, new UmaDatabaseEntry { Name = head, Type = UmaFileType._3d_cutt });
            }
            return new LiveModelDataSource(new[] { LiveModelPlanTests.Dress(), LiveModelPlanTests.Dress(2, 2, 0, 0) },
                Enumerable.Range(1001, 4).Select(id => LiveModelPlanTests.Chara(id)).ToArray(), assets);
        }

        static CharaEntry[] OrdinaryCharacters() => Enumerable.Range(1001, 4)
            .Select(id => new CharaEntry { Id = id, Name = "fixture " + id }).ToArray();

        static LiveCharacterSelect BlankPrefabSelector(GameObject holder)
        {
            var selector = holder.AddComponent<LiveCharacterSelect>();
            selector.CharaEntry = new CharaEntry { Id = 0, Name = "", EnName = "", ThemeColor = "" };
            selector.CostumeId = ""; selector.HeadCostumeId = "";
            return selector;
        }

        [TestCase(18)]
        [TestCase(3)]
        public void AllUntouchedPrefabSlotsRandomizeWithoutARecommendationAndResolveExactNativeModels(int memberCount)
        {
            var go = new GameObject("OrdinaryBlankCast");
            try
            {
                var selectors = Enumerable.Range(0, memberCount).Select(i => BlankPrefabSelector(go)).ToArray();
                var candidates = OrdinaryCharacters(); var data = OrdinaryData(); int calls = 0;
                var result = LiveNativeRosterUi.BuildOrdinary(7331, memberCount, selectors, Array.Empty<DataRow>(),
                    candidates, data, candidates, (min, max) =>
                    {
                        Assert.That(min, Is.Zero); Assert.That(max, Is.EqualTo(candidates.Length / 2));
                        return calls++ % max;
                    });
                Assert.That(result.Success, Is.True, string.Join("; ", result.Errors));
                Assert.That(result.Request.Source, Is.EqualTo(LiveReferenceRosterSource.FreeChoice));
                Assert.That(result.Members.Count, Is.EqualTo(memberCount)); Assert.That(calls, Is.EqualTo(memberCount));
                Assert.That(result.Members.Select(member => member.Character.Id),
                    Is.EqualTo(Enumerable.Range(0, memberCount).Select(i => candidates[i % (candidates.Length / 2)].Id)));
                Assert.That(result.Members.All(member => member.CostumeId == "0002_00_00" && member.ActorPlan != null), Is.True);
                Assert.That(selectors.All(selector => selector.IsEmpty), Is.True, "Staging must not mutate the visible draft.");
                var adapters = result.Members.Select(member =>
                {
                    var selector = go.AddComponent<LiveCharacterSelect>(); selector.SetReference(member); return selector;
                }).ToArray();
                var loads = adapters.Select((selector, i) => LiveCharacterLoad.ResolveSelection(i, selector, data)).ToArray();
                var expanded = LiveCharacterLoad.Expand(LiveSettingsParser.Parse("id,type,param1,param2,param3\n"), loads, memberCount, data);
                Assert.That(expanded.Count, Is.EqualTo(memberCount));
                Assert.That(expanded.All(member => member.RequireExactModel && member.ActorPlan != null), Is.True,
                    "Random defaults must feed exact native expansion/model resources, not the legacy renderer.");
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void PartialOrdinaryCastKeepsBothExplicitOutfitsHeadsColorsAndVoice()
        {
            var go = new GameObject("PartialOrdinaryCast");
            try
            {
                var candidates = OrdinaryCharacters(); var data = OrdinaryData();
                var chosen = LiveReferenceRoster.BuildNativeRoster(LiveReferenceRosterRequest.CustomSnapshot(7331, 1,
                    "selected", new[] { Member(1077) }), Array.Empty<DataRow>(), Array.Empty<DataRow>(), candidates, data);
                Assert.That(chosen.Success, Is.True);
                var first = go.AddComponent<LiveCharacterSelect>(); first.SetReference(chosen.Members[0]);
                var blank = BlankPrefabSelector(go); var third = go.AddComponent<LiveCharacterSelect>();
                third.CharaEntry = candidates[2]; third.CostumeId = "0006_00_00"; third.HeadCostumeId = "00"; third.OriginalDressId = 7;
                var originalPlan = first.ActorPlan; int calls = 0;
                var result = LiveNativeRosterUi.BuildOrdinary(7331, 3, new[] { first, blank, third }, Array.Empty<DataRow>(),
                    candidates, data, candidates, (min, max) => { calls++; return max - 1; });
                Assert.That(result.Success, Is.True, string.Join("; ", result.Errors)); Assert.That(calls, Is.EqualTo(1));
                Assert.That(result.Members.Select(member => member.Character.Id), Is.EqualTo(new[] { 1001, 1002, 1003 }));
                var selected = result.Members[0].ActorPlan.Context.Selection;
                Assert.That(selected.DressIds, Is.EqualTo(new[] { 7, 7 })); Assert.That(selected.DressColors, Is.EqualTo(new[] { 2, 3 }));
                Assert.That(selected.HeadSubIds, Is.EqualTo(new[] { 0, 0 })); Assert.That(selected.ColorSetIds, Is.EqualTo(new[] { 34, 35 }));
                Assert.That(selected.VocalCharacterId, Is.EqualTo(1077));
                Assert.That(first.ActorPlan, Is.SameAs(originalPlan)); Assert.That(first.CostumeId, Is.EqualTo("0006_00_00"));
                Assert.That(blank.IsEmpty, Is.True); Assert.That(third.CharaEntry, Is.SameAs(candidates[2]));
                Assert.That(third.OriginalDressId, Is.EqualTo(7)); Assert.That(third.HeadCostumeId, Is.EqualTo("00"));
            }
            finally { Object.DestroyImmediate(go); }
        }

        [TestCase(0)]
        [TestCase(2)]
        public void MissingSelectorComponentsAreNotAnImplicitRecommendedOrRandomRoster(int actualCount)
        {
            var go = new GameObject("InvalidSlotCount");
            try
            {
                var selectors = Enumerable.Range(0, actualCount).Select(i => BlankPrefabSelector(go)).ToArray(); int calls = 0;
                Assert.Throws<InvalidOperationException>(() => LiveNativeRosterUi.BuildOrdinary(7331, 3, selectors,
                    Array.Empty<DataRow>(), OrdinaryCharacters(), OrdinaryData(), OrdinaryCharacters(), (min, max) => { calls++; return min; }));
                Assert.That(calls, Is.Zero); Assert.That(selectors.All(selector => selector.IsEmpty), Is.True);
            }
            finally { Object.DestroyImmediate(go); }
        }

        [TestCase("character-only")]
        [TestCase("costume-only")]
        [TestCase("head-only")]
        [TestCase("dress-only")]
        [TestCase("stale-plan")]
        [TestCase("unresolved-costume")]
        public void MalformedExplicitSelectionFailsBeforeRandomAndNeverChangesEarlierEmptySlot(string kind)
        {
            var go = new GameObject("MalformedOrdinaryCast");
            try
            {
                var blank = BlankPrefabSelector(go); var bad = BlankPrefabSelector(go); var candidates = OrdinaryCharacters(); var data = OrdinaryData();
                if (kind == "character-only") bad.CharaEntry = candidates[0];
                else if (kind == "costume-only") bad.CostumeId = "0002_00_00";
                else if (kind == "head-only") bad.HeadCostumeId = "00";
                else if (kind == "dress-only") bad.OriginalDressId = 2;
                else if (kind == "unresolved-costume") { bad.CharaEntry = candidates[0]; bad.CostumeId = "not a native outfit"; }
                else
                {
                    bad.SetNative(candidates[0], LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(), data));
                    bad.CostumeId = "stale";
                }
                int calls = 0;
                Assert.Throws<InvalidOperationException>(() => LiveNativeRosterUi.BuildOrdinary(7331, 2, new[] { blank, bad },
                    Array.Empty<DataRow>(), candidates, data, candidates, (min, max) => { calls++; return min; }));
                Assert.That(calls, Is.Zero); Assert.That(blank.IsEmpty, Is.True); Assert.That(bad.IsEmpty, Is.False);
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void UpstreamFillSupportsNullAndSerializedEmptyCharactersAndNeverTouchesExplicitPlans()
        {
            var go = new GameObject("SharedUpstreamFill");
            try
            {
                var nullCharacter = go.AddComponent<LiveCharacterSelect>(); var prefabCharacter = BlankPrefabSelector(go);
                var explicitCharacter = go.AddComponent<LiveCharacterSelect>(); var candidates = OrdinaryCharacters();
                var plan = LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(second: 7, vocal: 1077), Data());
                explicitCharacter.SetNative(candidates[0], plan); int calls = 0;
                UmaViewerBuilder.FillOrdinaryLiveSelection(new[] { nullCharacter, explicitCharacter, prefabCharacter }, candidates,
                    (min, max) => { Assert.That(max, Is.EqualTo(candidates.Length / 2)); calls++; return max - 1; });
                Assert.That(calls, Is.EqualTo(2)); Assert.That(explicitCharacter.ActorPlan, Is.SameAs(plan));
                Assert.That(nullCharacter.CharaEntry, Is.SameAs(candidates[1])); Assert.That(prefabCharacter.CharaEntry, Is.SameAs(candidates[1]));
                Assert.That(nullCharacter.CostumeId, Is.EqualTo("0002_00_00")); Assert.That(prefabCharacter.CostumeId, Is.EqualTo("0002_00_00"));
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void RandomCandidateFailureDoesNotPartlyChangeAnySelector()
        {
            var go = new GameObject("FailedRandomChoice");
            try
            {
                var selectors = new[] { BlankPrefabSelector(go), BlankPrefabSelector(go) }; int calls = 0;
                Assert.Throws<InvalidOperationException>(() => UmaViewerBuilder.FillOrdinaryLiveSelection(selectors, OrdinaryCharacters(),
                    (min, max) => ++calls == 1 ? min : max));
                Assert.That(selectors.All(selector => selector.IsEmpty), Is.True);
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void FixedAppendIsValidatedBeforeRandomAndRetainedInItsAuthoredOrder()
        {
            var go = new GameObject("OrdinaryWithFixedAppend");
            try
            {
                var data = OrdinaryData(); var candidates = OrdinaryCharacters();
                var fixedRows = new[] { LiveModelPlanTests.Row("id", 71, "music_id", 7331, "order", 99, "chara_id", 1001,
                    "dress_id1", 7, "dress_id2", -1, "dress_color1", 2, "dress_color2", -1) };
                var fixedRoster = LiveReferenceRoster.BuildNativeRoster(LiveReferenceRosterRequest.FreeChoice(7331, 1, "fixed preview",
                    Array.Empty<LiveReferenceRosterSnapshotMember>()), Array.Empty<DataRow>(), fixedRows, candidates, data);
                Assert.That(fixedRoster.Success, Is.True);
                var blank = BlankPrefabSelector(go); var fixedSelector = go.AddComponent<LiveCharacterSelect>(); fixedSelector.SetReference(fixedRoster.Members[0]);
                int calls = 0;
                var result = LiveNativeRosterUi.BuildOrdinary(7331, 2, new[] { blank, fixedSelector }, fixedRows, candidates, data, candidates,
                    (min, max) => { calls++; return min; });
                Assert.That(result.Success, Is.True, string.Join("; ", result.Errors)); Assert.That(calls, Is.EqualTo(1));
                Assert.That(result.Members[1].ActorPlan.Context.Selection.Source, Is.EqualTo(LiveActorSource.Fixed));
                Assert.That(result.Members[1].ActorPlan.Context.Selection.SourceRowId, Is.EqualTo(71));
                Assert.That(blank.IsEmpty, Is.True);
                fixedRows[0]["id"] = 72; calls = 0;
                Assert.Throws<InvalidOperationException>(() => LiveNativeRosterUi.BuildOrdinary(7331, 2, new[] { blank, fixedSelector },
                    fixedRows, candidates, data, candidates, (min, max) => { calls++; return min; }));
                Assert.That(calls, Is.Zero); Assert.That(blank.IsEmpty, Is.True);
            }
            finally { Object.DestroyImmediate(go); }
        }

        [TestCase(LiveReferenceRosterSource.Recommended)]
        [TestCase(LiveReferenceRosterSource.CustomSnapshot)]
        [TestCase(LiveReferenceRosterSource.Story)]
        public void ExplicitMissingReferenceNeverBecomesAnOrdinaryRandomCast(LiveReferenceRosterSource source)
        {
            var request = source == LiveReferenceRosterSource.Recommended ? LiveReferenceRosterRequest.Recommended(7331, 2)
                : source == LiveReferenceRosterSource.Story ? LiveReferenceRosterRequest.Story(7331, 2, 77)
                : LiveReferenceRosterRequest.CustomSnapshot(7331, 2, "explicit empty", Array.Empty<LiveReferenceRosterSnapshotMember>());
            var result = LiveReferenceRoster.BuildNativeRoster(request, Array.Empty<DataRow>(), Array.Empty<DataRow>(), OrdinaryCharacters(), OrdinaryData());
            Assert.That(result.Success, Is.False); Assert.That(result.Members, Is.Empty); Assert.That(result.Request, Is.SameAs(request));
        }

        [Test]
        public void StaleExplicitUiReferenceDoesNotLoadOrRandomizeAndKeepsStageChoice()
        {
            var go = new GameObject("StaleReferenceUi"); go.SetActive(false);
            var previousUi = UmaViewerUI.Instance; var random = UnityEngine.Random.state;
            try
            {
                var ui = go.AddComponent<UmaViewerUI>();
                var list = new GameObject("Cast", typeof(RectTransform), typeof(UnityEngine.UI.ScrollRect)); list.transform.SetParent(go.transform);
                ui.LiveSelectList = list.GetComponent<UnityEngine.UI.ScrollRect>(); ui.LiveSelectList.content = (RectTransform)list.transform;
                ui.LiveMode = 1; ui.isRequireStage = true;
                var selector = BlankPrefabSelector(list);
                var reference = LiveReferenceRoster.BuildNativeRoster(LiveReferenceRosterRequest.CustomSnapshot(7331, 1, "explicit", new[] { Member() }),
                    Array.Empty<DataRow>(), Array.Empty<DataRow>(), OrdinaryCharacters(), Data());
                typeof(UmaViewerUI).GetField("currentLive", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(ui, new LiveEntry("id,type,param1\n") { MusicId = 7331, MemberCount = 1 });
                typeof(UmaViewerUI).GetField("currentNativeReference", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(ui, reference);
                UnityEngine.TestTools.LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("\\[LiveReference\\].*", System.Text.RegularExpressions.RegexOptions.Singleline));
                ui.PlayLive();
                Assert.That(selector.IsEmpty, Is.True); Assert.That(ui.LiveTime, Is.False); Assert.That(ui.isRequireStage, Is.True);
                Assert.That(typeof(UmaViewerUI).GetField("currentNativeReference", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(ui), Is.SameAs(reference));
                Assert.That(UnityEngine.Random.state, Is.EqualTo(random));
            }
            finally { Object.DestroyImmediate(go); UmaViewerUI.Instance = previousUi; UnityEngine.Random.state = random; }
        }

        static IReadOnlyList<Tuple<System.Reflection.Emit.OpCode, object>> Instructions(MethodBase method)
        {
            var codes = typeof(System.Reflection.Emit.OpCodes).GetFields(BindingFlags.Static | BindingFlags.Public)
                .Where(field => field.FieldType == typeof(System.Reflection.Emit.OpCode))
                .Select(field => (System.Reflection.Emit.OpCode)field.GetValue(null)).ToDictionary(code => code.Value);
            var result = new List<Tuple<System.Reflection.Emit.OpCode, object>>();
            byte[] bytes = method.GetMethodBody().GetILAsByteArray(); int i = 0;
            while (i < bytes.Length)
            {
                short value = bytes[i++];
                if (value == 0xfe) value = (short)(0xfe00 | bytes[i++]);
                var code = codes[value]; object operand = null;
                switch (code.OperandType)
                {
                    case System.Reflection.Emit.OperandType.InlineNone: break;
                    case System.Reflection.Emit.OperandType.ShortInlineBrTarget:
                    case System.Reflection.Emit.OperandType.ShortInlineI:
                    case System.Reflection.Emit.OperandType.ShortInlineVar: i++; break;
                    case System.Reflection.Emit.OperandType.InlineVar: i += 2; break;
                    case System.Reflection.Emit.OperandType.InlineI8:
                    case System.Reflection.Emit.OperandType.InlineR: i += 8; break;
                    case System.Reflection.Emit.OperandType.InlineSwitch:
                        int count = BitConverter.ToInt32(bytes, i); i += 4 + count * 4; break;
                    case System.Reflection.Emit.OperandType.InlineMethod:
                    case System.Reflection.Emit.OperandType.InlineField:
                    case System.Reflection.Emit.OperandType.InlineType:
                    case System.Reflection.Emit.OperandType.InlineTok:
                        operand = method.Module.ResolveMember(BitConverter.ToInt32(bytes, i)); i += 4; break;
                    case System.Reflection.Emit.OperandType.InlineString:
                        operand = method.Module.ResolveString(BitConverter.ToInt32(bytes, i)); i += 4; break;
                    default: i += 4; break;
                }
                result.Add(Tuple.Create(code, operand));
            }
            return result;
        }

        static IEnumerable<MethodInfo> DescendantMethods(Type type)
        {
            foreach (var method in type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public
                | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)) yield return method;
            foreach (var nested in type.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
                foreach (var method in DescendantMethods(nested)) yield return method;
        }

        [Test]
        public void OrdinaryAndReducedUiSupplyViewerQualityWhileProgrammaticReferencesStayStrict()
        {
            var play = Instructions(typeof(UmaViewerUI).GetMethod("PlayLive"));
            var calls = play.Select(instruction => instruction.Item2).OfType<MethodBase>().ToArray();
            Assert.That(calls.Count(method => method.DeclaringType == typeof(LiveNativeViewerQuality)
                && method.Name == "Create"), Is.EqualTo(2), "Both ordinary full and reduced UI paths admit viewer quality.");
            Assert.That(calls.Count(method => method.DeclaringType == typeof(LiveNativeViewerQuality)
                && method.Name == "get_Context"), Is.EqualTo(2));
            Assert.That(calls.Count(method => method.DeclaringType == typeof(LiveNativeViewerQuality)
                && method.Name == "get_DisplayMode"), Is.EqualTo(2), "Display must also be explicit or Builder rereads SaveData.");
            Assert.That(calls.Any(method => method.DeclaringType == typeof(LiveNativeQualitySettingsReader)), Is.False);
            Assert.That(calls.Any(method => method.DeclaringType == typeof(LiveNativeQualityContext)
                && method.Name == "ReadInstalled"), Is.False);

            var startMethod = typeof(UmaViewerUI).GetMethod("StartNativeLive", BindingFlags.Instance | BindingFlags.NonPublic);
            var parameters = startMethod.GetParameters();
            Assert.That(parameters[4].Name, Is.EqualTo("nativeQuality"));
            Assert.That(parameters[4].ParameterType, Is.EqualTo(typeof(LiveNativeQualityContext)));
            Assert.That(parameters[4].IsOptional && parameters[4].DefaultValue == null, Is.True);
            Assert.That(parameters[5].Name, Is.EqualTo("nativeDisplayMode"));
            Assert.That(parameters[5].ParameterType, Is.EqualTo(typeof(LiveNativeFrameBufferPresentation.DisplayMode?)));
            Assert.That(parameters[5].IsOptional && parameters[5].DefaultValue == null, Is.True);
            var startCalls = Instructions(startMethod).Select(instruction => instruction.Item2).OfType<MethodBase>().ToArray();
            Assert.That(startCalls.Any(method => method.DeclaringType == typeof(UmaViewerBuilder) && method.Name == "LoadLive"), Is.True);
            Assert.That(startCalls.Any(method => method.DeclaringType == typeof(LiveNativeViewerQuality)
                || method.DeclaringType == typeof(LiveNativeQualitySettingsReader)), Is.False,
                "The bridge must forward supplied contexts, not replace or reacquire them.");

            var reference = Instructions(typeof(UmaViewerUI).GetMethod("PlayLiveReference"));
            var referenceCalls = reference.Select(instruction => instruction.Item2).OfType<MethodBase>().ToArray();
            Assert.That(referenceCalls.Any(method => method.Name == "StartNativeLive"), Is.True);
            Assert.That(referenceCalls.Any(method => method.DeclaringType == typeof(LiveNativeViewerQuality)), Is.False);
            var loadCalls = Instructions(typeof(UmaViewerBuilder).GetMethod("LoadLive"))
                .Select(instruction => instruction.Item2).OfType<MethodBase>().ToArray();
            Assert.That(loadCalls.Count(method => method.DeclaringType == typeof(LiveNativeQualitySettingsReader)
                && method.Name == "ReadInstalled"), Is.EqualTo(1), "Strict direct/reference fallback remains available.");
            Assert.That(loadCalls.Any(method => method.DeclaringType == typeof(LiveNativeViewerQuality)), Is.False);
        }

        [Test]
        public void ViewerQualityPolicyHasNoSaveDatabaseOrConfigDependencyAndHelpParagraphIsGone()
        {
            var visited = new HashSet<MethodBase>(); var pending = new Stack<MethodBase>();
            pending.Push(typeof(LiveNativeViewerQuality).GetMethod("Create"));
            while (pending.Count != 0)
            {
                var method = pending.Pop();
                if (!visited.Add(method) || method.GetMethodBody() == null) continue;
                foreach (var instruction in Instructions(method))
                {
                    if (instruction.Item2 is string text)
                        Assert.That(text.Contains("SaveData.db") || text.Contains("AppSetting"), Is.False);
                    if (instruction.Item2 is MemberInfo member)
                    {
                        var owner = member.DeclaringType;
                        Assert.That(owner == typeof(Config) || owner == typeof(UmaDatabaseController)
                            || owner == typeof(LiveNativeQualitySettingsReader)
                            || owner?.Namespace == "Mono.Data.Sqlite" || owner?.Namespace == "System.IO", Is.False,
                            "Ordinary policy unexpectedly touches storage: " + member);
                        if (member is MethodBase dependency && owner?.Assembly == typeof(LiveNativeViewerQuality).Assembly)
                            pending.Push(dependency);
                    }
                }
            }
            var panel = Instructions(typeof(UmaViewerUI).GetMethod("InitializeNativeRosterPanel", BindingFlags.Instance | BindingFlags.NonPublic));
            var strings = panel.Select(instruction => instruction.Item2).OfType<string>().ToArray();
            Assert.That(strings.Any(text => text.Contains("Empty slots are filled randomly on Play")), Is.False);
            Assert.That(strings, Does.Contain("Use recommended"));
            var display = Instructions(typeof(UmaViewerUI).GetMethod("ShowLiveSelectPanel", BindingFlags.Instance | BindingFlags.NonPublic))
                .Select(instruction => instruction.Item2).OfType<string>().ToArray();
            Assert.That(display.Any(text => text.Contains("Members Count:")), Is.True);
        }

        [Test]
        public void NativePropsBorrowTheLiveRenderResourceOwnerAndReleaseBeforeIt()
        {
            var initialize = Instructions(typeof(Director).GetMethod("InitializeTimeline"));
            Assert.That(initialize.Any(item => item.Item2 is MethodBase method
                && method.DeclaringType == typeof(LiveRenderSession) && method.Name == "ReadPropAssets"), Is.True);
            var provider = Instructions(typeof(LiveRenderSession).GetMethod("ReadPropAssets"));
            Assert.That(provider.Any(item => item.Item2 is MethodBase method
                && method.DeclaringType == typeof(LiveMovieAssetProvider) && method.Name == "ReadBundleAssets"), Is.True);
            var release = Instructions(typeof(Director).GetMethod("DisposeLiveRuntime", BindingFlags.Instance | BindingFlags.NonPublic));
            var methods = release.Select(item => item.Item2).OfType<MethodBase>().ToArray();
            int props = Array.FindIndex(methods, method => method.DeclaringType == typeof(PropsManager) && method.Name == "Dispose");
            Assert.That(props, Is.GreaterThanOrEqualTo(0));
        }

        [Test]
        public void CompiledOrdinaryUiRouteKeepsExactNativePreloadSceneAndStagePipeline()
        {
            var play = Instructions(typeof(UmaViewerUI).GetMethod("PlayLive"));
            var calls = play.Select(instruction => instruction.Item2).OfType<MethodBase>().ToArray();
            Assert.That(calls.Any(method => method.DeclaringType == typeof(LiveNativeRosterUi) && method.Name == "BuildOrdinary"), Is.True);
            Assert.That(calls.Any(method => method.DeclaringType == typeof(LiveReferenceRosterRequest) && method.Name == "Recommended"), Is.False);
            Assert.That(calls.Any(method => method.DeclaringType == typeof(UmaViewerUI) && method.Name == "StartNativeLive"), Is.True);
            var exact = Instructions(typeof(UmaViewerUI).GetMethod("StartNativeLive", BindingFlags.Instance | BindingFlags.NonPublic));
            Assert.That(exact.Any(instruction => instruction.Item2 is MethodBase method
                && method.DeclaringType == typeof(UmaViewerBuilder) && method.Name == "LoadLive"), Is.True);
            Assert.That(exact.Any(item => item.Item1 == System.Reflection.Emit.OpCodes.Ldftn
                && item.Item2 is MethodBase method && method.Name == "CommitLiveSelection"), Is.True);
            Assert.That(exact.Any(item => item.Item2 is FieldInfo field && field.Name == "LiveTime"
                || item.Item2 is MethodBase call && (call.Name == "SetActive" || call.Name == "SetPoseMode" || call.Name == "SetEyeTrackingEnable")), Is.False,
                "Starting a preload must not commit the UI before the success callback.");
            var load = Instructions(typeof(UmaViewerBuilder).GetMethod("LoadLive"));
            var loadCalls = load.Select(instruction => instruction.Item2).OfType<MethodBase>().ToArray();
            int models = Array.FindIndex(loadCalls, method => method.Name == "ReadLiveModelDataSource");
            int resources = Array.FindIndex(loadCalls, method => method.DeclaringType == typeof(LiveResourceResolver) && method.Name == "Resolve");
            int audio = Array.FindIndex(loadCalls, method => method.Name == "RequirePreloadReady");
            int preload = Array.FindIndex(loadCalls, method => method.DeclaringType == typeof(UmaAssetManager) && method.Name == "PreLoadAndRun");
            Assert.That(models >= 0 && resources > models && audio > resources && preload > audio, Is.True,
                "Model/resources/audio must validate before the existing asynchronous preload/scene transition.");
            var methods = DescendantMethods(typeof(UmaViewerBuilder)).Where(method => method.Name.Contains("LoadLive")
                && method.GetMethodBody() != null).Select(Instructions).ToArray();
            var pipeline = methods.SelectMany(method => method).ToArray();
            Assert.That(pipeline.Any(instruction => Equals(instruction.Item2, "LiveScene")), Is.True);
            var preloaded = methods.Single(body => body.Any(item => item.Item2 is MethodBase method
                && method.DeclaringType == typeof(UmaSceneController) && method.Name == "LoadScene"));
            var beforeScene = preloaded.Select(item => item.Item2).OfType<MethodBase>().TakeWhile(call => call.Name != "LoadScene");
            Assert.That(beforeScene.Any(call => call.DeclaringType == typeof(Action<LiveEntry>) && call.Name == "Invoke"), Is.True);
            Assert.That(pipeline.Any(instruction => instruction.Item2 is MethodBase method
                && method.DeclaringType == typeof(Director) && method.Name == "Play"), Is.True);
            var prepare = methods.Single(body => body.Any(instruction => instruction.Item2 is MethodBase method
                && method.DeclaringType == typeof(Director) && method.Name == "InitializeTimeline"));
            var prepareCalls = prepare.Select(instruction => instruction.Item2).OfType<MethodBase>().ToArray();
            int uiAt = Array.FindIndex(prepareCalls, method => method.DeclaringType == typeof(Director) && method.Name == "InitializeUI");
            int timelineAt = Array.FindIndex(prepareCalls, method => method.DeclaringType == typeof(Director) && method.Name == "InitializeTimeline");
            int musicAt = Array.FindIndex(prepareCalls, method => method.DeclaringType == typeof(Director) && method.Name == "InitializeMusic");
            Assert.That(uiAt >= 0 && timelineAt > uiAt && musicAt > timelineAt, Is.True);
            Assert.That(prepareCalls.Any(method => method.DeclaringType == typeof(UmaViewerBuilder) && method.Name == "LoadLiveUma"), Is.True,
                "Full preparation belongs to the incoming callback before outgoing unload.");
            Assert.That(prepareCalls.Any(method => method.DeclaringType == typeof(Director) && method.Name == "Play"), Is.False);
            var start = methods.Single(body => body.Any(instruction => instruction.Item2 is MethodBase method
                && method.DeclaringType == typeof(Director) && method.Name == "Play"));
            Assert.That(start.Any(instruction => instruction.Item2 is MethodBase method
                && ((method.DeclaringType == typeof(Director) && method.Name == "get_instance")
                    || (method.DeclaringType == typeof(UmaViewerBuilder) && method.Name == "get_UI"))), Is.False,
                "The committed callback must use the captured Director and mode, not an outgoing singleton.");
            Assert.That(methods.Any(method => method.Select((instruction, i) => new { instruction, i }).Any(item =>
                (item.instruction.Item1 == System.Reflection.Emit.OpCodes.Callvirt || item.instruction.Item1 == System.Reflection.Emit.OpCodes.Call)
                && item.instruction.Item2 is MethodBase setter && setter.Name == "set_NativeRenderingRequested"
                && item.i > 0 && method[item.i - 1].Item1 == System.Reflection.Emit.OpCodes.Ldc_I4_1)), Is.True);
            Assert.That(pipeline.Any(instruction => instruction.Item2 is FieldInfo field
                && field.DeclaringType == typeof(UmaViewerUI) && field.Name == "isRequireStage"), Is.True);
            Assert.That(pipeline.Any(instruction => instruction.Item2 is FieldInfo field
                && field.DeclaringType == typeof(Director) && field.Name == "RequireStage"), Is.True);
        }
    }
}
