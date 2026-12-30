using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using Gallop.Live;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace UmaViewer.Fidelity.Tests
{
    public class UmaAssetPreloadTests
    {
        const string Hash = "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA";
        Config previous;
        UmaAssetManager manager;
        string folder, configPath, genericUrl;
        readonly List<int> progress = new List<int>();
        int calls;

        [SetUp]
        public void SetUp()
        {
            previous = Config.Instance;
            manager = UmaAssetManager.instance;
            configPath = Config.configPath;
            genericUrl = UmaViewerDownload.GENERIC_BASE_URL;
            var owner = new GameObject("Preload test");
            owner.SetActive(false);
            UmaAssetManager.instance = owner.AddComponent<UmaAssetManager>();
            folder = Path.GetFullPath("Library/Preload-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(folder, "Viewer"));
            Directory.CreateDirectory(Path.Combine(folder, "dat", "AA"));
            Config.configPath = Path.Combine(folder, "Viewer", "Config.json");
            Config.Instance = (Config)FormatterServices.GetUninitializedObject(typeof(Config));
            Config.Instance.MainPath = folder;
            UmaViewerDownload.GENERIC_BASE_URL = new Uri(Path.Combine(folder, "source")).AbsoluteUri;
            calls = 0;
            progress.Clear();
            UmaAssetManager.OnLoadProgressChange += Record;
        }

        void Record(int current, int total, string message) => progress.Add(current);

        [TearDown]
        public void TearDown()
        {
            UmaAssetManager.OnLoadProgressChange -= Record;
            Config.Instance = previous;
            Config.configPath = configPath;
            UmaViewerDownload.GENERIC_BASE_URL = genericUrl;
            UnityEngine.Object.DestroyImmediate(UmaAssetManager.instance.gameObject);
            UmaAssetManager.instance = manager;
            Directory.Delete(folder, true);
        }

        IEnumerator Load(int count)
        {
            var files = new List<UmaDatabaseEntry>();
            for (int i = 0; i < count; ++i)
                files.Add(new UmaDatabaseEntry { Name = i + ".bin", Url = Hash, Size = 1 });
            return (IEnumerator)typeof(UmaAssetManager).GetMethod("PreLoadAsset", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(UmaAssetManager.instance, new object[] { files, (Action)(() => calls++) });
        }

        [TestCase(397)]
        [TestCase(1)]
        public void ReportsCompletedFilesBeforeHiding(int count)
        {
            File.WriteAllBytes(Path.Combine(folder, "dat", "AA", Hash), new byte[] { 1 });
            var routine = Load(count);
            while (routine.MoveNext()) Assert.That(calls, Is.Zero);
            Assert.That(calls, Is.EqualTo(1));
            Assert.That(progress[0], Is.Zero);
            Assert.That(progress[progress.Count - 2], Is.EqualTo(count));
            Assert.That(progress[progress.Count - 1], Is.EqualTo(-1));
        }

        [TestCase("01", "02", "3d/chara/body/bdy1001_01/pfb_bdy1001_01", "3d/chara/head/chr1001_02/pfb_chr1001_02")]
        [TestCase("0002_00_00", "", "3d/chara/body/bdy0002_00/pfb_bdy0002_00_00_1_0_2", "3d/chara/head/chr1001_00/pfb_chr1001_00")]
        [TestCase("01", "02", "3d/chara/mini/body/mbdy1001_01/pfb_mbdy1001_01", "3d/chara/mini/head/mchr1001_00/pfb_mchr1001_00_hair")]
        public void PreviewUsesSelectedBodyAndActualHeadOnly(string costume, string head, string bodyKey, string headKey)
        {
            var main = UmaAssetManager.instance.gameObject.AddComponent<UmaViewerMain>();
            bool mini = bodyKey.Contains("/mini/");
            const string locator = "3d/animator/drivenkeylocator";
            const string face = "3d/chara/mini/head/mchr0001_00/pfb_mchr0001_00_face0";
            foreach (string key in new[] { bodyKey, headKey, locator, face,
                "3d/chara/body/bdy1001_90/pfb_bdy1001_90", "3d/chara/head/chr1001_90/pfb_chr1001_90",
                "3d/chara/body/bdy0002_00/pfb_bdy0002_00_00_1_0_3", "3d/chara/body/bdy1001_90/textures/unrelated" })
            {
                var entry = new UmaDatabaseEntry { Name = key };
                main.AbList.Add(key, entry);
                main.AbChara.Add(entry);
            }
            var entries = UmaViewerBuilder.PreviewAssets(main, new CharaEntry { Id = 1001 },
                LiveModelPlanTests.Chara(), costume, mini, head, null, false);
            Assert.That(entries.ConvertAll(entry => entry.Name), Is.EquivalentTo(new[] { bodyKey, headKey, mini ? face : locator }));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void CutInPreflightIncludesLooseActorTexturesAndDependencies(bool mob)
        {
            var main = UmaAssetManager.instance.gameObject.AddComponent<UmaViewerMain>();
            var actor = new CharaEntry { Id = mob ? 8019 : 9001, IsMob = mob };
            var data = mob ? LiveModelPlanTests.Row("chara_bust_size", 0, "chara_skin_color", 1, "socks", 7,
                "chara_face_model", 6, "chara_hair_model", 6) : LiveModelPlanTests.Chara(actor.Id);
            string body = mob ? "3d/chara/body/bdy0001_00/textures/offline/tex_bdy0001_00_00_1_0_07_diff"
                : "3d/chara/body/bdy9001_00/textures/tex_bdy9001_00_ctrl_wet";
            string face = mob ? "3d/chara/head/chr0001_00/textures/face/tex_chr0001_00_face006_1_diff_wet"
                : "3d/chara/head/chr9001_00/textures/tex_chr9001_00_face_dirt";
            const string cloth = "3d/chara/body/bdy9001_00/clothes/pfb_bdy9001_00_cloth00";
            const string skirt = "3d/chara/body/bdy9001_00/clothes/ast_bdy9001_00_skirt00";
            const string tail = "3d/chara/tail/tail0001_00/textures/tex_tail0001_00_0001_diff_wet";
            foreach (string key in new[] { "3d/chara/body/bdy9001_00/pfb_bdy9001_00", "3d/chara/head/chr9001_00/pfb_chr9001_00",
                cloth, skirt,
                "3d/chara/body/bdy0001_00/pfb_bdy0001_00_00_1_0_0", "3d/chara/head/chr0001_00/pfb_chr0001_00_face006",
                "3d/chara/head/chr0001_00/pfb_chr0001_00_hair006", "3d/chara/tail/tail0001_00/pfb_tail0001_00",
                "3d/animator/drivenkeylocator", "3d/chara/head/chr0001_00/textures/face/tex_chr0001_00_face007_1_diff",
                "3d/chara/body/bdy9001_01/textures/tex_bdy9001_01_ctrl_wet", body, face, tail, "dep" })
            {
                var entry = new UmaDatabaseEntry { Name = key, Prerequisites = key == body ? "dep" : null };
                main.AbList.Add(key, entry);
                main.AbChara.Add(entry);
            }
            var roots = UmaViewerBuilder.PreviewAssets(main, actor, data, mob ? "0001_00_00" : "00", false, "00", null, true, !mob);
            var missing = GachaReplaySession.CollectMissingBundleClosure(roots.ConvertAll(a => a.Name), main.AbList,
                entry => entry.Name != "dep" && entry.Name != skirt && !entry.Name.Contains("/textures/"));
            Assert.That(missing.ConvertAll(a => a.Name), Is.EquivalentTo(mob ? new[] { body, face, tail, "dep" } : new[] { body, face, skirt, "dep" }));
        }

        [UnityTest]
        public IEnumerator FullGachaCachesNameplateFontWithoutFetchingAudioOrChangingGameData()
        {
            var font = new UmaDatabaseEntry { Name = "font/dynamic01.otf", Url = Hash, Size = 1 };
            var bank = new UmaDatabaseEntry { Name = "sound/b/snd_bgm_gm025.acb", Url = Hash.Substring(0, 31) + "B" };
            var index = new Dictionary<string, UmaDatabaseEntry> { [font.Name] = font, [bank.Name] = bank };
            var card = new GachaReplayEntry(100101, 1001, 3, 100101, null, null, "fixture", null, null, null,
                new[] { bank }, Array.Empty<string>());
            var cuts = Array.Empty<GachaPreviewCut>();
            Assert.That(GachaReplaySession.CollectMissingGachaAssets(GachaPreviewRequest.SingleCutIn(card), cuts, index), Is.Empty);
            var request = GachaPreviewRequest.Single(card);
            var missing = GachaReplaySession.CollectMissingGachaAssets(request, cuts, index);
            Assert.That(missing, Is.EqualTo(new[] { font }));
            Directory.CreateDirectory(Path.Combine(folder, "source", "AA"));
            File.WriteAllBytes(Path.Combine(folder, "source", "AA", Hash), new byte[] { 7 });
            Config.Instance.DownloadMissingResources = true;
            yield return UmaViewerDownload.DownloadAssets(missing, null);
            Assert.That(File.ReadAllBytes(font.Path), Is.EqualTo(new byte[] { 7 }));
            Assert.That(File.Exists(Path.Combine(folder, "dat", "AA", Hash)), Is.False);
            Assert.That(GachaReplaySession.CollectMissingGachaAssets(request, cuts, index), Is.Empty);
        }

        [UnityTest]
        public IEnumerator PlayQueuesSongPartAndItsDependencyBeforeOpeningBundles()
        {
            string original = UmaViewerDownload.ASSET_BASE_URL;
            const string part = "live/musicscores/m1195/m1195_part";
            const string cutt = "cutt/fixture/fixture";
            var catalog = new Dictionary<string, UmaDatabaseEntry>();
            foreach (string key in new[] { cutt, part, "dependency" })
                catalog.Add(key, new UmaDatabaseEntry { Name = key, Url = Hash.Substring(0, 31) + catalog.Count, Size = 1 });
            catalog[part].Prerequisites = "dependency";
            var index = new LiveResourceIndex(catalog.Keys);
            var plan = LiveResourceResolver.Resolve(LiveSettingsParser.Parse("id,type,param1\n1,0,fixture\n"), 1195, index, new LiveResourceContext(false));
            var cache = new LiveSoundCache();
            var ready = typeof(LiveSoundCache).Assembly.GetType("Gallop.Live.LiveBundlePreflight").GetMethod("Ready", BindingFlags.Static | BindingFlags.NonPublic);
            var args = new object[] { plan, 1195, false, null, null, index, null, catalog, cache };
            Config.Instance.Region = Region.Jp;
            File.WriteAllBytes(catalog[cutt].Path, new byte[] { 1 });
            Assert.That(Assert.Throws<TargetInvocationException>(() => ready.Invoke(null, args)).InnerException, Is.TypeOf<FileNotFoundException>());
            try
            {
                Config.Instance.DownloadMissingResources = true;
                UmaViewerDownload.ASSET_BASE_URL = new Uri(Path.Combine(folder, "source")).AbsoluteUri;
                Directory.CreateDirectory(Path.Combine(folder, "source", "AA"));
                foreach (var key in new[] { part, "dependency" })
                    File.WriteAllBytes(Path.Combine(folder, "source", "AA", catalog[key].Url), new byte[] { 5 });
                Assert.That(ready.Invoke(null, args), Is.False);
                yield return (IEnumerator)typeof(LiveSoundCache).GetMethod("Fetch", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(cache, new object[] { true });
                foreach (var key in new[] { part, "dependency" })
                {
                    Assert.That(File.ReadAllBytes(catalog[key].Path), Is.EqualTo(new byte[] { 5 }));
                    Assert.That(File.Exists(Path.Combine(folder, "dat", "AA", catalog[key].Url)), Is.False);
                }
            }
            finally { UmaViewerDownload.ASSET_BASE_URL = original; }
        }

        [UnityTest]
        public IEnumerator MissingFileReleasesLoaderAndRetryUsesViewerCache()
        {
            Config.Instance.DownloadMissingResources = true;
            yield return Load(1);
            Assert.That(calls, Is.Zero);
            Assert.That(progress[progress.Count - 1], Is.EqualTo(-1));
            Assert.That(UmaAssetManager.LoadCoroutine, Is.Null);
            Directory.CreateDirectory(Path.Combine(folder, "source", "AA"));
            File.WriteAllBytes(Path.Combine(folder, "source", "AA", Hash), new byte[] { 7 });
            yield return Load(1);
            Assert.That(calls, Is.EqualTo(1));
            Assert.That(File.Exists(Path.Combine(folder, "dat", "AA", Hash)), Is.False);
            Assert.That(File.ReadAllBytes(Path.Combine(folder, "AssetCache", "AA", Hash)), Is.EqualTo(new byte[] { 7 }));
        }

        [UnityTest]
        public IEnumerator StagePreflightQueuesProjectorTexturesBeforeOpeningScene()
        {
            string original = UmaViewerDownload.ASSET_BASE_URL;
            const string cutt = "cutt/fixture/fixture";
            const string part = "live/musicscores/m1156/m1156_part";
            const string bg = "3d/env/live/live10144/pfb_env_live10144_controller000";
            const string proj = "3d/env/live/common/projector/tex_env_live_cmn_projector001";
            var catalog = new Dictionary<string, UmaDatabaseEntry>();
            foreach (string key in new[] { cutt, part, bg, proj })
                catalog.Add(key, new UmaDatabaseEntry { Name = key, Url = Hash.Substring(0, 31) + catalog.Count, Size = 1 });
            var index = new LiveResourceIndex(catalog.Keys);
            string csv = "id,type,param1,param2,param3\n1,0,fixture,,\n2,1,10144,,\n3,11,tex_env_live_cmn_projector001,1,0\n";
            var plan = LiveResourceResolver.Resolve(LiveSettingsParser.Parse(csv), 1156, index, new LiveResourceContext(true));
            var cache = new LiveSoundCache();
            var ready = typeof(LiveSoundCache).Assembly.GetType("Gallop.Live.LiveBundlePreflight").GetMethod("Ready", BindingFlags.Static | BindingFlags.NonPublic);
            var args = new object[] { plan, 1156, true, null, null, index, null, catalog, cache };
            Config.Instance.Region = Region.Jp;
            foreach (string key in new[] { cutt, part, bg })
                File.WriteAllBytes(catalog[key].Path, new byte[] { 1 });
            // Without downloads, missing projector fails cleanly in preflight before scene transfer.
            Assert.That(Assert.Throws<TargetInvocationException>(() => ready.Invoke(null, args)).InnerException, Is.TypeOf<FileNotFoundException>());
            try
            {
                Config.Instance.DownloadMissingResources = true;
                UmaViewerDownload.ASSET_BASE_URL = new Uri(Path.Combine(folder, "source")).AbsoluteUri;
                Directory.CreateDirectory(Path.Combine(folder, "source", "AA"));
                File.WriteAllBytes(Path.Combine(folder, "source", "AA", catalog[proj].Url), new byte[] { 9 });
                Assert.That(ready.Invoke(null, args), Is.False);
                yield return (IEnumerator)typeof(LiveSoundCache).GetMethod("Fetch", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(cache, new object[] { true });
                Assert.That(File.ReadAllBytes(catalog[proj].Path), Is.EqualTo(new byte[] { 9 }));
            }
            finally { UmaViewerDownload.ASSET_BASE_URL = original; }
        }

        sealed class StubAssetProvider : ILiveMovieAssetProvider
        {
            public readonly Dictionary<string, UnityEngine.Object> Assets = new Dictionary<string, UnityEngine.Object>(StringComparer.OrdinalIgnoreCase);
            public LiveMovieAssetLease Acquire(string path, Type assetType)
                => new LiveMovieAssetLease(Assets[path]);
        }

        [Test]
        public void CrowdPreflightRequiresIndexedScoreFallbackAndPatternTexturesWithOverrides()
        {
            const string score1176 = "live/musicscores/m1176/m1176_cyalume";
            const string score1176Op = "live/musicscores/m1176/m1176_cyalume_op";
            const string score1001 = "live/musicscores/m1001/m1001_cyalume";
            const string tex0 = "live/cyalume/m1176/tex_live_cyalume_m1176_005";
            const string tex1 = "live/cyalume/m1176/tex_live_cyalume_m1176_001";
            var catalog = new Dictionary<string, UmaDatabaseEntry>();
            foreach (string key in new[] { score1176, score1176Op, score1001, tex0, tex1 })
                catalog.Add(key, new UmaDatabaseEntry { Name = key, Url = Hash.Substring(0, 31) + catalog.Count, Size = 1 });
            var index = new LiveResourceIndex(catalog.Keys);
            string csv = "id,type,param1,param2,param3,param4,param5\n"
                + "1,0,fixture,,,,\n2,6,op,,,,\n3,8,cyalume,,,,\n4,16,0,5,1,1001,\n";
            var settings = LiveSettingsParser.Parse(csv);
            var mainSheet = ScriptableObject.CreateInstance<Gallop.Live.Cutt.LiveTimelineWorkSheet>();
            mainSheet.SheetType = Gallop.Live.Cutt.LiveTimelineDefine.SheetIndex.MainLive;
            TextAsset scoreAsset = null;
            try
            {
                var sheets = new Gallop.Live.Cutt.LiveTimelineSheetSelection(new[] { mainSheet }, 0);
                var performers = new[] { new LivePerformer(1001, new[] { 100101 }) };
                var required = new List<string>();
                var (effectiveId, mainPath, context) = LiveBundlePreflight.RequireCrowdScores(
                    settings, sheets, performers, 1176, index, catalog, true, required.Add);
                Assert.That(effectiveId, Is.EqualTo(1176));
                Assert.That(mainPath, Is.EqualTo("Live/MusicScores/m1176/m1176_cyalume"));
                Assert.That(required, Is.EqualTo(new[] { score1176, score1176Op }));

                var provider = new StubAssetProvider();
                scoreAsset = new TextAsset(
                    "time,movetype,bpm,colorpattern,color1,color2,color3,color4,color5,width1,width2,width3,width4,width5\n"
                    + "0,Oioi,180,All1,Pink01,,,,,0,0,0,0,0\n"
                    + "100,Oioi,180,All1,Blue01,,,,,0,0,0,0,0\n");
                provider.Assets[mainPath] = scoreAsset;
                var textures = new List<string>();
                LiveBundlePreflight.RequireCrowdTextures(mainPath, effectiveId, context, index, provider, textures.Add);
                Assert.That(textures, Is.EqualTo(new[] { tex0, tex1 }));

                // Missing song score falls back to 1001 when downloads are enabled, and skips when offline & absent.
                var fallbackRequired = new List<string>();
                var fbOn = LiveBundlePreflight.RequireCrowdScores(settings, sheets, performers, 9999, index, catalog, true, fallbackRequired.Add);
                Assert.That(fbOn.MusicId, Is.EqualTo(1001));
                Assert.That(fallbackRequired, Is.EqualTo(new[] { score1001 }));
                var offlineRequired = new List<string>();
                var fbOff = LiveBundlePreflight.RequireCrowdScores(settings, sheets, performers, 9999, index, catalog, false, offlineRequired.Add);
                Assert.That(fbOff.MainScorePath, Is.Null);
                Assert.That(offlineRequired, Is.Empty);
            }
            finally
            {
                if (scoreAsset) UnityEngine.Object.DestroyImmediate(scoreAsset);
                UnityEngine.Object.DestroyImmediate(mainSheet);
            }
        }
    }
}
