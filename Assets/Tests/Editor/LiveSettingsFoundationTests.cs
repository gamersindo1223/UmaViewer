using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Gallop.Live;
using NUnit.Framework;

namespace UmaViewer.Fidelity.Tests
{
    // Pure BCL/NUnit tests; safe to run in standalone Mono without Unity or the game.
    public class LiveSettingsFoundationTests
    {
        const string Header = "id,type,param1,param2,param3,param4,param5\n";
        const string Core = "1,0,CustomTimeline\n2,1,777,4\n";
        static LiveSettingsData Parse(string rows) => LiveSettingsParser.Parse(Header + rows, "synthetic");
        static LiveResourcePlan Plan(string rows, LiveResourceContext context = null, params string[] keys) =>
            LiveResourceResolver.Resolve(Parse(rows), 9001, new LiveResourceIndex(keys), context ?? new LiveResourceContext(true));
        static LiveResourceRequest Request(LiveResourcePlan plan, string role) => plan.Resources.Single(r => r.Role == role);
        static string PathFor(LiveResourcePlan plan, string role) => Request(plan, role).Resolution.RequestedPath;
        static string Oke(int music, int variation, int live = 0) => "sound/l/" + music.ToString("D4") + "/snd_bgm_live_" + music.ToString("D4") +
            "_oke_" + variation.ToString("D2") + (live > 0 ? "_" + live.ToString("D2") : "") + ".acb";

        [Test]
        public void ScalarsAreSelectedByKindNotRowNumberOrIdSort()
        {
            var data = Parse("99,3,CameraB\n2,1,10154,1\n100,0,First\n3,2,0,1783,2685,2,2299,60\n1,0,Last\n");
            Assert.That(data.CuttName, Is.EqualTo("Last"));
            Assert.That(data.Background.Id, Is.EqualTo(10154));
            Assert.That(data.Background.Variation, Is.EqualTo(1));
            Assert.That(data.CameraName, Is.EqualTo("CameraB"));
            Assert.That(data.Timing.PlayEndFadeFrameCount, Is.EqualTo(60));
            Assert.That(data.Rows.Select(r => r.Id), Is.EqualTo(new int?[] { 99, 2, 100, 3, 1 }));
        }

        [Test]
        public void CsvPreservesQuotedCommaNewlineAndDoubledQuotesAtEof()
        {
            var data = LiveSettingsParser.Parse("\uFEFF\uFEFF\r\nid,type,param1\r\n\r\n 8 , 999 , \" a,b\r\n\"\"c\"\" \"  ,\r\n9,0,\"End\"\"Quote\"");
            Assert.That(data.Rows.Count, Is.EqualTo(2));
            Assert.That(data.Rows[0].LineNumber, Is.EqualTo(4));
            Assert.That(data.Rows[0].Parameters, Is.EqualTo(new[] { " a,b\r\n\"c\" ", "" }));
            Assert.That(data.CuttName, Is.EqualTo("End\"Quote"));
            Assert.That(data.Rows[0].Kind, Is.Null);
        }

        [Test]
        public void CsvOnlyTrimsUnquotedSpaceAndTabEdges()
        {
            var data = Parse("1,0,  A  B \t\r2,3,\"\t Camera \"\r3,999,,\r");
            Assert.That(data.CuttName, Is.EqualTo("A  B"));
            Assert.That(data.CameraName, Is.EqualTo("\t Camera "));
            Assert.That(data.Rows[2].Parameters, Is.EqualTo(new[] { "", "" }));
        }

        [TestCase("1,0,\"unterminated")]
        [TestCase("1,0,a\"b")]
        [TestCase("1,0,\"a\"b")]
        public void MalformedQuotesFailExplicitly(string rows) => Assert.Throws<FormatException>(() => Parse(rows));

        [TestCase("")]
        [TestCase("1,0,name\n")]
        [TestCase("position_id,chara_id,dress_data,variation_id\n1,1001,0,2\n")]
        public void HeaderIsRequiredAndAuxiliaryTablesCannotMasqueradeAsSettings(string text) =>
            Assert.Throws<FormatException>(() => LiveSettingsParser.Parse(text));

        [Test]
        public void UnknownAndInvalidKeysAreRetainedAndReported()
        {
            var plan = Plan(Core + "5,999,opaque,4\n6,-1,negative\nbad,1,2,0\n8,Cutt,text\n");
            Assert.That(plan.Settings.Rows.Count, Is.EqualTo(6));
            Assert.That(plan.Settings.Rows[2].Parameters[0], Is.EqualTo("opaque"));
            Assert.That(plan.Settings.Rows[2].NativeStrings, Is.Empty);
            Assert.That(plan.Issues.Count(i => i.Kind == LiveRoutingIssueKind.UnsupportedSetting), Is.EqualTo(2));
            Assert.That(plan.Issues.Count(i => i.Kind == LiveRoutingIssueKind.InvalidRow), Is.EqualTo(2));
            Assert.That(plan.IsFullyResolved, Is.False);
        }

        [Test]
        public void AllTwentyFiveKindsUseDecodedProjectionCounts()
        {
            int[] counts = { 1,2,6,1,3,1,20,20,3,3,1,3,20,3,1,3,5,20,20,4,20,20,20,3,1 };
            var data = Parse(string.Join("\n", Enumerable.Range(0, 25).Select(i => i + "," + i + ",7")));
            Assert.That(data.Rows.Select(r => (int)r.Kind.Value), Is.EqualTo(Enumerable.Range(0,25)));
            for (int i = 0; i < counts.Length; i++)
            {
                var row = data.Rows[i];
                Assert.That(row.NativeReadParameterCount, Is.EqualTo(counts[i]), "kind=" + i);
                Assert.That(row.NativeIntegers.Count, Is.EqualTo(20));
                Assert.That(row.Integer(0), Is.EqualTo(7));
                if (counts[i] < 20) Assert.That(row.NativeStrings[counts[i]], Is.Null);
            }
        }

        [Test]
        public void MissingMiniCharaParametersDifferFromExplicitBlankAndInvalid()
        {
            var data = Parse("1,21,1\n2,21,1,,bogus\n");
            Assert.That(data.Rows[0].NativeIntegers.Take(5), Is.EqualTo(new[] { 1,-1,-1,-1,-1 }));
            Assert.That(data.Rows[1].NativeIntegers.Take(5), Is.EqualTo(new[] { 1,0,0,-1,-1 }));
            Assert.That(data.Rows[0].NativeParamCount, Is.EqualTo(3));
        }

        [Test]
        public void AllExposedCollectionsRejectMutationAndCopyTheirInputs()
        {
            var data = Parse(Core + "3,15,99,2,4\n4,17,3,1,1,1001\n");
            Assert.Throws<NotSupportedException>(() => ((IList<LiveSettingRow>)data.Rows).Clear());
            Assert.Throws<NotSupportedException>(() => ((IList<string>)data.Header)[0] = "changed");
            Assert.Throws<NotSupportedException>(() => ((IList<int>)data.Rows[0].NativeIntegers)[0] = 2);
            Assert.Throws<NotSupportedException>(() => ((IList<string>)data.Rows[0].Parameters)[0] = "changed");
            Assert.Throws<NotSupportedException>(() => ((IList<int>)data.OkeSwaps[0].CharacterConditions).Clear());
            var dresses = new List<int> { 3 };
            var people = new List<LivePerformer> { new LivePerformer(1001, dresses) };
            var context = new LiveResourceContext(true, people);
            dresses[0] = 7; people.Clear();
            Assert.That(context.Performers[0].DressIds[0], Is.EqualTo(3));
            var keys = new List<string> { "Cutt/X/X" };
            var index = new LiveResourceIndex(keys); keys.Clear();
            var result = index.Resolve("cutt/x/x");
            Assert.That(result.Status, Is.EqualTo(LiveResourceStatus.Found));
            Assert.Throws<NotSupportedException>(() => ((IList<LiveResourceLocation>)result.Candidates).Clear());
        }

        [Test]
        public void PathsUseAuthoredNamesIdsAndVariantsNotMusicTemplates()
        {
            var plan = Plan("9,3,Flyby\n2,1,10154,1\n1,0,SharedCut\n", null,
                "cutt/sharedcut/sharedcut", "3d/env/live/live10154/pfb_env_live10154_controller001",
                "live/camera/flyby/ac_camera_flyby", "live/musicscores/m9001/m9001_part",
                Oke(9001,1), Oke(9001,1).Replace(".acb", ".awb"));
            Assert.That(plan.IsFullyResolved, Is.True, string.Join("; ", plan.Issues));
            Assert.That(PathFor(plan,"Cutt"), Is.EqualTo("Cutt/SharedCut/SharedCut"));
            Assert.That(Request(plan,"Cutt").Resolution.Location.CatalogKey, Is.EqualTo("cutt/sharedcut/sharedcut"));
            Assert.That(PathFor(plan,"Background"), Does.EndWith("controller001"));
            Assert.That(PathFor(plan,"Camera"), Is.EqualTo("Live/Camera/Flyby/ac_camera_Flyby"));
        }

        [Test]
        public void IndexNeverFallsBackToBasenameOrStripsExtension()
        {
            var index = new LiveResourceIndex(new[] { "wrong/folder/SharedCut", "cutt/sharedcut/sharedcut.prefab", "sound/l/0001/x.awb" });
            Assert.That(index.Resolve("Cutt/SharedCut/SharedCut").Status, Is.EqualTo(LiveResourceStatus.Missing));
            Assert.That(index.Resolve("sound/l/0001/x.acb").Status, Is.EqualTo(LiveResourceStatus.Missing));
            Assert.That(index.Resolve("../SharedCut").Status, Is.EqualTo(LiveResourceStatus.InvalidPath));
        }

        [Test]
        public void IndexRejectsCaseCollisionEvenIfAnExactSpellingExists()
        {
            var index = new LiveResourceIndex(new[] { "cutt/x/x", "Cutt/X/X", "cutt/x/x" });
            var result = index.Resolve("cutt/x/x");
            Assert.That(result.Status, Is.EqualTo(LiveResourceStatus.Ambiguous));
            Assert.That(result.Candidates.Count, Is.EqualTo(2));
            Assert.That(result.Location, Is.Null);
        }

        [Test]
        public void BundleBindingsRequireExactContainerPathsAndPreserveAmbiguities()
        {
            var bindings = new[] {
                new LiveResourceBinding("Live/Settings/9001","livesettings","assets/resources/live/settings/9001.csv"),
                new LiveResourceBinding("Live/Settings/9001","second","assets/other/live/settings/9001.csv") };
            var first = new LiveResourceIndex(new[] { "livesettings" }, bindings.Take(1));
            Assert.That(first.Resolve(LiveResourceResolver.SettingsPath(9001)).Location.AssetPath, Does.EndWith("9001.csv"));
            Assert.That(first.Resolve("Live/Settings/0001").Status, Is.EqualTo(LiveResourceStatus.Missing));
            var ambiguous = new LiveResourceIndex(new[] { "livesettings", "second" }, bindings);
            Assert.That(ambiguous.Resolve("Live/Settings/9001").Status, Is.EqualTo(LiveResourceStatus.Ambiguous));
            Assert.Throws<ArgumentException>(() => new LiveResourceIndex(new[] { "livesettings" }, bindings));
        }

        [Test]
        public void MalformedKnownValuesDoNotRouteUsingTheirNativeZeroFallback()
        {
            var plan = Plan("1,0,Good\n2,1,broken,0\n3,15,overflow2147483648,0,0\n");
            Assert.That(plan.Resources.Any(r => r.Role == "Background" || r.Role == "OkeAcb"), Is.False);
            Assert.That(plan.Issues.Count(i => i.Kind == LiveRoutingIssueKind.InvalidRow), Is.EqualTo(2));
            Assert.That(plan.Settings.Background.Id, Is.Zero, "Retain native projection separately from safe routing.");
        }

        [Test]
        public void UndecodedTailIsPreservedButBlocksAffectedRoute()
        {
            var plan = Plan("1,0,Good,FutureSemantics\n2,1,777,4\n");
            Assert.That(plan.Resources.Any(r => r.Role == "Cutt"), Is.False);
            Assert.That(plan.Settings.Rows[0].Parameters[1], Is.EqualTo("FutureSemantics"));
            Assert.That(plan.Issues.Any(i => i.Kind == LiveRoutingIssueKind.UnsupportedParameters), Is.True);
        }

        [Test]
        public void MusicOverrideUsesFirstMatchingConditionAndDoesNotInterpretVoiceAsSongId()
        {
            string rows = Core + "3,15,7777,2,3\n4,15,3155,0,1\n5,15,1234,1,0\n";
            var plan = Plan(rows, new LiveResourceContext(true, sheetVariationId:1));
            Assert.That(plan.MusicResourceId, Is.EqualTo(3155));
            Assert.That(plan.VoiceResourceMode, Is.Zero);
            Assert.That(PathFor(plan,"OkeAcb"), Is.EqualTo(Oke(3155,1)));
            Assert.That(plan.Resources.Any(r => r.Role == "VoiceAcb"), Is.False);
            var defaults = Plan(Core + "3,15,0,1,0\n4,15,2,2,0\n");
            Assert.That(defaults.MusicResourceId, Is.EqualTo(9001));
            Assert.That(defaults.VoiceResourceMode, Is.EqualTo(1));
            Assert.That(PathFor(defaults,"VoiceAcb"), Is.EqualTo("sound/l/9001/snd_bgm_live_9001_vo.acb"));
        }

        [Test]
        public void SheetRulesUseOneBasedPositionsAndLastMatchBeforeMusicOverride()
        {
            string rows = Core + "3,23,1,1001,1\n4,23,2,1002,3\n5,15,7777,0,3\n";
            var plan = Plan(rows, new LiveResourceContext(true, new[] { new LivePerformer(1001), new LivePerformer(1002) }));
            Assert.That(plan.SheetVariationId, Is.EqualTo(3));
            Assert.That(plan.MusicResourceId, Is.EqualTo(7777));
            var unknown = Plan(rows);
            Assert.That(unknown.SheetVariationId, Is.Null);
            Assert.That(unknown.MusicResourceId, Is.Null);
            Assert.That(unknown.Resources.Any(r => r.Role=="OkeAcb"), Is.False);
        }

        [Test]
        public void OkeSwapDirectionIsTargetToVariationAndConditionsAreOrderedNotMembership()
        {
            // Actual installed 1126 row, livesettings bundle LDGVNKXCWBKBVHR4C64KGQPVOS74OM5K.
            const string row = "15,17,3,1,1,1094,1005,\n";
            var plan = Plan(Core + row, new LiveResourceContext(true, new[] { new LivePerformer(1094), new LivePerformer(1005), new LivePerformer(9999) }));
            Assert.That(plan.OkeVariation, Is.EqualTo(3));
            Assert.That(PathFor(plan,"OkeAcb"), Is.EqualTo(Oke(9001,3)));
            Assert.That(plan.Settings.OkeSwaps[0].CharacterConditions, Is.EqualTo(new[] {1094,1005,0,0,0,0,0,0}));
            var reversed = Plan(Core + row, new LiveResourceContext(true, new[] { new LivePerformer(1005), new LivePerformer(1094) }));
            Assert.That(reversed.OkeVariation, Is.EqualTo(1));
            var off = Plan(Core + row, new LiveResourceContext(false));
            Assert.That(off.OkeVariation, Is.EqualTo(2));
        }

        [Test]
        public void OkeSwapFirstEligibleWinsAndDoesNotChain()
        {
            string rows = Core + "3,17,3,1,1,1001\n4,17,5,1,1,1001\n5,17,9,3,1,1001\n";
            var context = new LiveResourceContext(true,new[] { new LivePerformer(1001) });
            Assert.That(Plan(rows,context).OkeVariation, Is.EqualTo(3));
            Assert.That(Plan(rows,new LiveResourceContext(true,okeVariation:7)).OkeVariation, Is.EqualTo(7));
            Assert.That(Plan(rows,new LiveResourceContext(false,okeVariation:7)).OkeVariation, Is.EqualTo(2));
            Assert.That(Plan(Core+"3,17,3,1,0\n").OkeVariation, Is.EqualTo(1), "Condition None is native no-op, not unconditional swap.");
        }

        [Test]
        public void UnknownSwapConditionsAndNativeArrayOverflowAreNotSilentlyApplied()
        {
            var unknown = Plan(Core+"3,17,9,1,99\n");
            Assert.That(unknown.OkeVariation, Is.Null);
            Assert.That(unknown.Issues.Any(i => i.Kind == LiveRoutingIssueKind.UnsupportedSetting), Is.True);
            var overflow = Plan(Core+"3,17,3,1,1,"+string.Join(",",Enumerable.Repeat("0",14))+"\n");
            Assert.That(overflow.Settings.OkeSwaps[0].FitsNativeArray, Is.False);
            Assert.That(overflow.Issues.Any(i => i.Kind == LiveRoutingIssueKind.InvalidRow), Is.True);
        }

        [TestCase(0,true,false)] [TestCase(0,false,false)]
        [TestCase(1,true,true)] [TestCase(1,false,false)]
        [TestCase(2,true,false)] [TestCase(2,false,true)]
        [TestCase(3,true,true)] [TestCase(3,false,true)]
        public void AllOkeLiveVariationPoliciesMatchNativeCallMode(int pattern,bool call,bool suffix)
        {
            var plan = Plan(Core+"3,20,1,1,5,0,"+pattern+"\n",new LiveResourceContext(call,liveVariationId:4));
            Assert.That(PathFor(plan,"OkeAcb"), Is.EqualTo(Oke(9001,call?1:2,suffix?4:0)));
        }

        [Test]
        public void RandomVariationsRequireExplicitDrawFromInclusiveNormalizedRange()
        {
            string rows = Core+"3,20,1,5,1,0,1\n";
            var missing = Plan(rows);
            Assert.That(missing.LiveVariationsResolved, Is.False);
            Assert.That(missing.Resources.Any(r=>r.Role=="OkeAcb"), Is.False);
            Assert.That(Plan(rows,new LiveResourceContext(true,randomVariationId:5)).LiveVariationIds, Is.EqualTo(new[]{5}));
            Assert.That(Plan(rows,new LiveResourceContext(true,randomVariationId:6)).LiveVariationsResolved, Is.False);
            Assert.That(Plan(Core+"3,20,1,-1,-4,0,1\n").LiveVariationIds, Is.EqualTo(new[]{0}));
            Assert.That(Plan(rows,new LiveResourceContext(true,liveVariationId:0)).LiveVariationIds, Is.EqualTo(new[]{0}));
        }

        [Test]
        public void CharacterVariationTableUsesPositionCharaDressAndFirstUnusedMatch()
        {
            var table = LiveSettingsParser.ParseCharacterVariations("position_id,chara_id,dress_data,variation_id\n"+
                "0,0,7,4\n0,0,0,2\n2,1002,0,3\n");
            string rows = Core+"3,20,1,0,5,1,1\n";
            var people = new[]{new LivePerformer(1001,new[]{7}),new LivePerformer(1002,new[]{8}),new LivePerformer(1003,new[]{8})};
            var plan = Plan(rows,new LiveResourceContext(true,people,characterVariations:table));
            Assert.That(plan.LiveVariationIds, Is.EqualTo(new[]{4,2}));
            Assert.That(PathFor(plan,"OkeAcb"), Is.EqualTo(Oke(9001,1,4)));
            var wildcardDress = Plan(rows,new LiveResourceContext(true,new[]{new LivePerformer(1001)},characterVariations:table));
            Assert.That(wildcardDress.LiveVariationIds, Is.EqualTo(new[]{4}));
            Assert.That(Plan(rows,new LiveResourceContext(true,people)).LiveVariationsResolved, Is.False);
        }

        [Test]
        public void AuxiliaryCsvSchemasRemainSeparateAndVoicePermissionsFilterMusic()
        {
            var permissions = LiveSettingsParser.ParseVoicePermissions("\uFEFFmusic_id,chara_id\n1151,0\n1151,1006\n1181,1001\n",1151);
            Assert.That(permissions, Is.EqualTo(new[]{0,1006}));
            Assert.Throws<NotSupportedException>(()=>((IList<int>)permissions).Add(999));
            Assert.Throws<FormatException>(()=>LiveSettingsParser.ParseCharacterVariations("position_id,chara_id,dress_data,variation_id\n1,1001,0,bad\n"));
        }

        [Test]
        public void CommentaryRequiresVariantAndPermissionAndFallsBackToCharacterZeroOnly()
        {
            string rows = Core+"3,15,0,2,0\n";
            var missing = Plan(rows);
            Assert.That(missing.Resources.Any(r=>r.Role=="VoiceAcb"),Is.False);
            var context = new LiveResourceContext(true,new[]{new LivePerformer(1001)},voicePermissions:new[]{1001},commentaryVariationId:4);
            Assert.That(PathFor(Plan(rows,context),"VoiceAcb"),Is.EqualTo("sound/l/9001/snd_bgm_live_9001_vo_1001_04.acb"));
            var denied = new LiveResourceContext(true,new[]{new LivePerformer(1001)},voicePermissions:new int[0],commentaryVariationId:2);
            Assert.That(PathFor(Plan(rows,denied),"VoiceAcb"),Is.EqualTo("sound/l/9001/snd_bgm_live_9001_vo_0000_02.acb"));
        }

        [Test]
        public void ProjectorSlotsUseThirdParameterAndLastValuePerSlot()
        {
            var plan=Plan(Core+"3,11,normal,0,0\n4,11,oldMirror,0,1\n5,11,newMirror,0,1\n");
            var paths=plan.Resources.Where(r=>r.Role=="ProjectorTexture").Select(r=>r.Resolution.RequestedPath);
            Assert.That(paths,Is.EqualTo(new[]{"3d/Env/Live/Common/Projector/normal","3d/Env/Live/Common/ProjectorMirrorBall/newMirror"}));
        }

        [Test]
        public void MirrorsChooseNumericListOverNamesAndUvConditionsRemainVisible()
        {
            var plan=Plan(Core+"3,5,named\n4,5,2\n5,4,movie,1,1\n");
            Assert.That(plan.Resources.Count(r=>r.Role=="MirrorScanLightTexture"),Is.EqualTo(1));
            Assert.That(PathFor(plan,"MirrorScanLightTexture"),Does.EndWith("mslight002"));
            Assert.That(PathFor(plan,"UVMovie"),Is.EqualTo("Live/UVMovie/movie/movie"));
            Assert.That(plan.Issues.Any(i=>i.Kind==LiveRoutingIssueKind.RequiresContext&&i.Row.Kind==LiveSettingKind.UVMovie),Is.True);
            Assert.That(PathFor(Plan(Core+"3,5,named\n"),"MirrorScanLightTexture"),Does.EndWith("mslight_named"));
        }

        [TestCase(1,"ChampionsText")] [TestCase(2,"LegendCatchcopy")]
        [TestCase(3,"PioneerNotice")] [TestCase(4,"OnsenYukoma")] [TestCase(5,"RamenRetsuden")]
        public void ExtraResourceIsDecodedSelectorNotAnAssetId(int selector,string role)
        {
            var context=new LiveResourceContext(true,new[]{new LivePerformer(1001)},voicePermissions:new[]{1001},championsResourceId:13,championsYear:2026);
            var plan=Plan(Core+"3,14,"+selector+"\n",context);
            Assert.That(plan.Resources.Any(r=>r.Role==role),Is.True);
            if(selector==5) Assert.That(plan.Resources.Count(r=>r.Role=="RamenFontMask"),Is.EqualTo(7));
            if(selector==2) Assert.That(PathFor(plan,"LegendCatchcopyImage"),Does.EndWith("catchcopy1001"));
            if(selector==1) Assert.That(PathFor(plan,"ChampionsYear"),Does.EndWith("year_04"));
        }

        [Test]
        public void UnknownExtrasAndUnresolvedChampionsContextAreExplicit()
        {
            Assert.That(Plan(Core+"3,14,99\n").Issues.Any(i=>i.Kind==LiveRoutingIssueKind.UnsupportedSetting),Is.True);
            Assert.That(Plan(Core+"3,14,1\n").Issues.Count(i=>i.Kind==LiveRoutingIssueKind.RequiresContext),Is.EqualTo(2));
        }

        [Test]
        public void PrePlayNamesSettingsDependencyButDoesNotPretendToImportAnotherLive()
        {
            var plan=Plan(Core+"3,24,3193\n");
            Assert.That(plan.Settings.PrePlayMusicId,Is.EqualTo(3193));
            Assert.That(PathFor(plan,"PrePlaySettings"),Is.EqualTo("Live/Settings/3193"));
            Assert.That(plan.Issues.Any(i=>i.Kind==LiveRoutingIssueKind.RequiresContext&&i.Row.Kind==LiveSettingKind.PrePlayLive),Is.True);
        }

        // Exact UTF-8 TextAsset samples from the locally installed livesettings catalog bundle
        // LDGVNKXCWBKBVHR4C64KGQPVOS74OM5K, read offline 2026-11-06 via UnityPy.
        // Containers: assets/_gallopresources/bundle/resources/live/settings/{name}.csv.
        // Samples intentionally keep padding, row widths and the quoted TAB in 1151.
        // 1083 UTF8 SHA256 321c54965152dca7e64df04699a69591050e8d5bc5163da21af94bf748221a50
        const string Sample1083 = "id,type,param1,param2,param3,param4,param5\n1,0,Cutt_son1083,,,,\n2,1,10129,0,,,\n3,2,0,,,,\n";
        // 3180 UTF8 SHA256 af18c843039f56f57ba2b3a8cae7df97ee89754f359acdb8ca775d3a1e524c40
        const string Sample3180 = "id,type,param1,param2,param3,param4,param5,param6\n1,0,Cutt_son1180,,,,\n2,1,10150,0,,,\n3,2,0,1783,2685,2,2299,60\n4,11,tex_env_live_cmn_projector000,,,,\n";
        // 3193 UTF8 SHA256 036d0a3ca62ff19bdee7ff418f0e8ceb1a431478f1c4047b435af6b898f84b16
        const string Sample3193 = "id,type,param1,param2,param3,param4,param5\n1,0,Cutt_son3193,,,,\n2,1,10154,1,,,\n3,2,0,,,,\n4,13,0,6,,,\n5,13,0,[CharaID]01,,,\n6,13,0,2,,,\n";
        // 1151 UTF8 SHA256 6e0f687095e9418495fe44f14c8ec58d3c3a5b22e5eee1c9cb979daa4ba9ef6b
        const string Sample1151 = "id,type,param1,param2,param3,param4,param5\n1,0,Cutt_son1151,,,,\n2,1,10141,0,,,\n3,2,0,,,,\n4,4,gal_UVmovie_1151_002,0,0,,\n5,4,gal_UVmovie_1151_001,0,0,,\n6,4,gal_UVmovie_1151_003,0,0,,\n7,10,anm_env_live_cmn_audience000_r_common_000,,,,\n8,10,\"\tanm_env_live_cmn_audience002_r_unique_000\",,,,\n9,11,tex_env_live_cmn_projector000,1,,,\n10,14,2,,,,\n11,15,0,2,,,\n12,20,1,1,5,1,1,\n";
        // 1155 UTF8 SHA256 25ae513e89d035f556cd1718101d30c88b5ab945c2d10e106f0b8a3826c9d907
        const string Sample1155 = "id,type,param1,param2,param3,param4,param5\n1,0,Cutt_son1155,,,,\n2,1,20007,0,,,\n3,2,0,,,,\n4,4,gal_UVmovie_1155_001,0,0,,\n5,4,gal_UVmovie_1155_002,0,0,,\n6,4,gal_UVmovie_1155_003,0,0,,\n7,10,anm_env_live_cmn_audience000_r_common_005,,,,\n8,10,anm_env_live_cmn_audience105_lr_toon_common_000,,,,\n9,10,anm_env_live_cmn_audience105_lr_toon_common_001,,,,\n10,10,anm_env_live_cmn_audience105_lr_toon_common_002,,,,\n11,10,anm_env_live_cmn_audience000_r_unique_000,,,,\n12,11,tex_env_live_cmn_projector022,1,,,\n13,11,tex_env_live_cmn_projector023,2,,,\n14,11,tex_env_live_cmn_projector004,3,,,\n15,15,3155,0,1,,\n";
        // 1126 UTF8 SHA256 3d718c382b3b0bb926c997db062140e0be492df05e745460649b6a95078115a7
        const string Sample1126 = "id,type,param1,param2,param3,param4,param5\n1,0,Cutt_son1126,,,,\n2,1,10134,0,,,\n3,2,0,,,,\n4,4,gal_UVmovie_1126_002,,,,\n5,4,gal_UVmovie_1126_003,,,,\n6,4,gal_UVmovie_1126_001,,,,\n7,5,1,,,,\n8,5,2,,,,\n9,5,3,,,,\n10,5,0,,,,\n11,11,tex_env_live_cmn_projector015,1,,,\n12,11,tex_env_live_cmn_projector001,2,,,\n13,11,tex_env_live_cmn_projector002,3,,,\n14,11,tex_env_live_cmn_projector000,4,,,\n15,17,3,1,1,1094,1005,\n";
        // 1181 UTF8 SHA256 832997739ce1f52c0069d7032e7e8962795d3fadc2b1397541fa642801a2a274
        const string Sample1181 = "id,type,param1,param2,param3,param4,param5\n1,0,Cutt_son1181,,,,\n2,1,10151,0,,,\n3,2,0,,,,\n4,4,gal_UVmovie_1181_001,,,,\n5,4,gal_UVmovie_1181_002,,,,\n6,13,0,6,,,\n7,13,1,56,,,\n8,14,5,,,,\n9,11,tex_env_live_cmn_projector000,,,,\n10,15,0,2,,,\n11,18,1,,,,\n12,20,1,0,2,,\n";
        // 1157 UTF8 SHA256 eeb2ad1b70f14a8b4c883ab19ef24195ad4a359a34f66e7b443a52ff971e603f
        const string Sample1157 = "id,type,param1,param2,param3,param4,param5\n1,0,Cutt_son1157,,,,\n2,1,10146,0,,,\n3,2,0,,,,\n4,5,0,,,,\n5,11,tex_env_live_cmn_projector_mirrorball000,0,1,,\n6,13,0,90[CharaID],7:00,,\n7,13,1,90[CharaID],7:00,,\n8,14,4,,,,\n9,23,1,1099,1,,\n10,23,1,1044,2,,\n11,23,1,1031,2,,\n12,23,1,1003,2,,\n13,23,1,1069,2,,\n14,23,1,1024,3,,\n15,23,1,1028,3,,\n16,23,1,1026,4,,\n17,23,1,1006,4,,\n18,23,1,1033,4,,\n19,23,1,1075,5,,\n20,23,1,1100,5,,\n21,23,1,1015,6,,\n22,23,1,1096,6,,\n23,23,1,1080,8,,\n24,23,1,1022,9,,\n25,23,1,1106,10,,\n26,18,1,,,,\n27,15,0,2,,,\n";

        [TestCase(1083,10129,0,"Cutt_son1083")]
        [TestCase(3180,10150,0,"Cutt_son1180")]
        [TestCase(3193,10154,1,"Cutt_son3193")]
        public void ActualSamplesBreakNaiveMusicAndControllerTemplates(int id,int bg,int variant,string cutt)
        {
            string text=id==1083?Sample1083:id==3180?Sample3180:Sample3193;
            var data=LiveSettingsParser.Parse(text);
            Assert.That(data.CuttName,Is.EqualTo(cutt));
            Assert.That(data.Background.Id,Is.EqualTo(bg));
            Assert.That(data.Background.Variation,Is.EqualTo(variant));
            if(id==3180)
            {
                Assert.That(data.Timing.PlayStartFrame,Is.EqualTo(1783));
                Assert.That(data.Timing.PlayEndFrame,Is.EqualTo(2685));
                Assert.That(data.Timing.PlayEndFadeStartFrame,Is.EqualTo(2299));
            }
        }

        [Test]
        public void ActualExtendedSamplesPreserveDistinctRowSemantics()
        {
            var legend=LiveSettingsParser.Parse(Sample1151);
            Assert.That(legend.ExtraResourceId,Is.EqualTo(2));
            Assert.That(legend.MusicResources[0].VoiceResourceMode,Is.EqualTo(2));
            Assert.That(legend.Variation.RangeMax,Is.EqualTo(5));
            Assert.That(legend.Variation.UseCharacterTable,Is.True);
            Assert.That(legend.OfKind(LiveSettingKind.AudienceAnimation).Last().String(0)[0],Is.EqualTo((char)9));
            var shared=LiveSettingsParser.Parse(Sample1155);
            Assert.That(shared.MusicResources[0].MusicResourceId,Is.EqualTo(3155));
            Assert.That(shared.MusicResources[0].TargetSheetVariationId,Is.EqualTo(1));
            var swap=LiveSettingsParser.Parse(Sample1126).OkeSwaps.Single();
            Assert.That(swap.TargetVariation,Is.EqualTo(1));
            Assert.That(swap.Variation,Is.EqualTo(3));
            var ramen=LiveSettingsParser.Parse(Sample1181);
            Assert.That(ramen.ExtraResourceId,Is.EqualTo(5));
            Assert.That(ramen.Variation.RangeMin,Is.Zero);
            Assert.That(ramen.Variation.RangeMax,Is.EqualTo(2));
            var onsen=LiveSettingsParser.Parse(Sample1157);
            Assert.That(onsen.SheetVariations.Count,Is.EqualTo(17));
            Assert.That(onsen.UseLipSyncPattern,Is.True);
        }

        [Test]
        public void ActualQuotedAudienceWhitespaceIsNotSilentlyRepairedByPathResolution()
        {
            var plan=LiveResourceResolver.Resolve(LiveSettingsParser.Parse(Sample1151),1151,
                new LiveResourceIndex(new[]{"3d/env/live/common/cyalume_audience/motions/anm_env_live_cmn_audience002_r_unique_000"}),
                new LiveResourceContext(true,liveVariationId:1));
            var authored=plan.Resources.Single(r=>r.Role=="AudienceAnimation"&&r.Row.Id==8);
            Assert.That(authored.Resolution.Status,Is.EqualTo(LiveResourceStatus.InvalidPath));
            Assert.That(authored.Resolution.RequestedPath.Contains(((char)9).ToString()),Is.True);
        }

        [Test]
        public void ExplicitBackgroundVariantAndNegativeNativeStageSentinelAreDistinct()
        {
            var plan=Plan(Core,new LiveResourceContext(true,backgroundVariation:0));
            Assert.That(PathFor(plan,"Background"),Does.EndWith("controller000"));
            var disabled=Plan("1,0,CustomTimeline"+(char)10+"2,1,-1,0"+(char)10);
            Assert.That(disabled.Resources.Any(r=>r.Role=="Background"),Is.False);
        }

        [Test]
        public void IndexRetainsTwoDifferentContainerAssetsInsteadOfChoosingFirst()
        {
            var index=new LiveResourceIndex(new[]{"pack"},new[]{
                new LiveResourceBinding("Cutt/X/X","pack","assets/a/x.prefab"),
                new LiveResourceBinding("Cutt/X/X","pack","assets/b/x.prefab")});
            var result=index.Resolve("cutt/x/x");
            Assert.That(result.Status,Is.EqualTo(LiveResourceStatus.Ambiguous));
            Assert.That(result.Candidates.Count,Is.EqualTo(2));
        }

        [Test]
        public void AcbOnlyCatalogDoesNotInventMissingAwbDependency()
        {
            // Installed 3193 has an embedded AwbFile; bank selection requires ACB metadata.
            var plan=Plan(Core,null,"cutt/customtimeline/customtimeline",
                "3d/env/live/live777/pfb_env_live777_controller004","live/musicscores/m9001/m9001_part",Oke(9001,1));
            Assert.That(plan.IsFullyResolved,Is.True,string.Join("; ",plan.Issues));
            Assert.That(plan.Resources.Any(r=>r.Resolution.RequestedPath.EndsWith(".awb")),Is.False);
        }

        [Test]
        public void FormattingAndNumberParsingDoNotDependOnCurrentCulture()
        {
            var old=CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo("ar-SA");
                Assert.That(LiveResourceResolver.SettingsPath(7),Is.EqualTo("Live/Settings/0007"));
                Assert.That(LiveResourceResolver.SongPartPath(7,3),Is.EqualTo("Live/MusicScores/m0007/m0007_part_03"));
                Assert.That(PathFor(Plan(Core),"Background"),Does.EndWith("controller004"));
                Assert.That(Parse("1,1,+777,4\n").Background.Id,Is.EqualTo(777));
            }
            finally { CultureInfo.CurrentCulture=old; }
        }

        [TestCase(7, 0, "Live/MusicScores/m0007/m0007_part")]
        [TestCase(7, 3, "Live/MusicScores/m0007/m0007_part_03")]
        [TestCase(10042, 103, "Live/MusicScores/m10042/m10042_part_103")]
        [TestCase(7, -3, "Live/MusicScores/m0007/m0007_part_-03")]
        public void SongPartPathUsesNativeZeroOrSignedNonzeroFormatting(int music, int variation, string expected)
        {
            // ResourcePath.GetPartPath 0x33A2640; literals11744/11745.
            Assert.That(LiveResourceResolver.SongPartPath(music, variation), Is.EqualTo(expected));
        }

        [Test]
        public void OrdinarySongPartContextDefaultsToNativeZero()
        {
            var context = new LiveResourceContext(true);
            var plan = Plan(Core, context);
            Assert.That(context.SongPartVariationId, Is.Zero);
            Assert.That(plan.SongPartVariationId, Is.Zero);
            Assert.That(PathFor(plan, "SongPart"), Is.EqualTo("Live/MusicScores/m9001/m9001_part"));
            Assert.That(Request(plan, "SongPart").Row, Is.Null, "Caller context, not a settings CSV kind.");
        }

        [Test]
        public void SongPartContextIsIndependentOfSheetLiveOkePatternAndMusicResource()
        {
            string rows = Core + "3,15,7777,0,8\n4,20,0,0,0,0,3\n5,18,1\n";
            var ordinary = Plan(rows, new LiveResourceContext(true, sheetVariationId: 8,
                liveVariationId: 4, okeVariation: 3));
            var variant = Plan(rows, new LiveResourceContext(true, sheetVariationId: 8,
                liveVariationId: 4, okeVariation: 3, songPartVariationId: 2));
            Assert.That(variant.SongPartVariationId, Is.EqualTo(2));
            Assert.That(ordinary.SongPartVariationId, Is.Zero);
            Assert.That(variant.SheetVariationId, Is.EqualTo(8));
            Assert.That(variant.LiveVariationIds, Is.EqualTo(new[] { 4 }));
            Assert.That(variant.OkeVariation, Is.EqualTo(3));
            Assert.That(variant.Settings.UseLipSyncPattern, Is.True);
            Assert.That(variant.MusicResourceId, Is.EqualTo(7777));
            Assert.That(PathFor(variant, "OkeAcb"), Is.EqualTo(Oke(7777, 3, 4)));
            Assert.That(PathFor(ordinary, "OkeAcb"), Is.EqualTo(PathFor(variant, "OkeAcb")));
            Assert.That(PathFor(variant, "SongPart"), Is.EqualTo("Live/MusicScores/m9001/m9001_part_02"));
            Assert.That(PathFor(ordinary, "SongPart"), Is.EqualTo("Live/MusicScores/m9001/m9001_part"));
        }

        [Test]
        public void SongPartVariantRequiresItsExactIndexedPathWithoutFallback()
        {
            var context = new LiveResourceContext(true, songPartVariationId: 2);
            string[] unrelated = { "live/musicscores/m9001/m9001_part", "live/musicscores/m9001/m9001_part_01",
                "other/m9001_part_02", "live/musicscores/m9001/m9001_part_02.csv" };
            var missing = Plan(Core, context, unrelated);
            Assert.That(Request(missing, "SongPart").Resolution.Status, Is.EqualTo(LiveResourceStatus.Missing));
            Assert.That(missing.Issues.Any(i => i.Kind == LiveRoutingIssueKind.MissingResource
                && i.Message == "SongPart: Live/MusicScores/m9001/m9001_part_02"), Is.True);
            const string exact = "live/musicscores/m9001/m9001_part_02";
            var found = Plan(Core, context, unrelated.Concat(new[] { exact }).ToArray());
            Assert.That(Request(found, "SongPart").Resolution.Location.CatalogKey, Is.EqualTo(exact));
            var collision = Plan(Core, context, exact, exact.ToUpperInvariant());
            Assert.That(Request(collision, "SongPart").Resolution.Status, Is.EqualTo(LiveResourceStatus.Ambiguous));
            Assert.That(Request(collision, "SongPart").Resolution.Location, Is.Null);
        }
    }
}
