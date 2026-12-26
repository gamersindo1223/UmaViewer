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
            var method = typeof(UmaViewerBuilder).GetMethod("PreviewAssets", BindingFlags.Static | BindingFlags.NonPublic);
            var entries = (List<UmaDatabaseEntry>)method.Invoke(null, new object[] { main, new CharaEntry { Id = 1001 },
                LiveModelPlanTests.Chara(), costume, mini, head, null, false });
            Assert.That(entries.ConvertAll(entry => entry.Name), Is.EquivalentTo(new[] { bodyKey, headKey, mini ? face : locator }));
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
    }
}
