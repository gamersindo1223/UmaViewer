using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace UmaViewer.Fidelity.Tests
{
    // The scene filter is pure string work, so these tests only need metadata rows.
    public class SceneTests
    {
        static UmaDatabaseEntry Entry(string name) => new UmaDatabaseEntry { Name = name };

        [Test]
        public void OnlyEnvironmentPrefabsAndSelfNamedCutscenePrefabsAreScenes()
        {
            Assert.That(SceneCatalog.IsSceneKey("3d/env/home/pfb_env_home_0001"), Is.True);
            Assert.That(SceneCatalog.IsSceneKey("3d/env/race/pfb_env_race_10001"), Is.True);
            Assert.That(SceneCatalog.IsSceneKey("cutt/cutt_son1001/cutt_son1001"), Is.True);

            // Environment parameters and dependency assets share the 3d/env prefix but are
            // not loadable scenes on their own.
            Assert.That(SceneCatalog.IsSceneKey("3d/envparam/training/ast_prm_training"), Is.False);
            Assert.That(SceneCatalog.IsSceneKey("3d/env/home/ast_home_0001"), Is.False);
            Assert.That(SceneCatalog.IsSceneKey("3d/env/home/pfb_env_home_0001/extra"), Is.False);

            // A cutscene folder also holds camera and timeline assets; only the prefab whose
            // name repeats the folder is the scene.
            Assert.That(SceneCatalog.IsSceneKey("cutt/cutt_son1001/cutt_son1001_camera"), Is.False);
            Assert.That(SceneCatalog.IsSceneKey("cutt/cutt_son1001"), Is.False);
            Assert.That(SceneCatalog.IsSceneKey("cutt/other/cutt_son1001"), Is.False);

            Assert.That(SceneCatalog.IsSceneKey(null), Is.False);
            Assert.That(SceneCatalog.IsSceneKey(string.Empty), Is.False);
        }

        [Test]
        public void CategoriesFollowTheAuthoredFolders()
        {
            Assert.That(SceneCatalog.CategoryOf("3d/env/home/pfb_env_home_0001"), Is.EqualTo(SceneCategory.Home));
            Assert.That(SceneCatalog.CategoryOf("3d/env/race/pfb_env_race_10001"), Is.EqualTo(SceneCategory.Race));
            Assert.That(SceneCatalog.CategoryOf("3d/env/set/pfb_env_set_0001"), Is.EqualTo(SceneCategory.Set));
            Assert.That(SceneCatalog.CategoryOf("3d/env/live/pfb_env_live_0001"), Is.EqualTo(SceneCategory.Live));
            Assert.That(SceneCatalog.CategoryOf("3d/env/mini/pfb_env_mini_0001"), Is.EqualTo(SceneCategory.Mini));
            Assert.That(SceneCatalog.CategoryOf("3d/env/gacha/pfb_env_gacha_0001"), Is.EqualTo(SceneCategory.Gacha));
            Assert.That(SceneCatalog.CategoryOf("3d/env/cutin/pfb_env_cutin_0001"), Is.EqualTo(SceneCategory.Cutin));
            Assert.That(SceneCatalog.CategoryOf("cutt/cutt_son1001/cutt_son1001"), Is.EqualTo(SceneCategory.Cutscene));

            Assert.That(SceneCatalog.CategoryName(SceneCategory.Home), Is.EqualTo("home"));
            Assert.That(SceneCatalog.CategoryName(SceneCategory.Cutin), Is.EqualTo("cut-in"));
            Assert.That(SceneCatalog.CategoryName(SceneCategory.Cutscene), Is.EqualTo("cutscene"));
        }

        [Test]
        public void DisplayNameDropsTheSharedPrefabPrefix()
        {
            var scene = new SceneEntry { Name = "pfb_env_home_0001", Key = "3d/env/home/pfb_env_home_0001" };
            Assert.That(scene.DisplayName, Is.EqualTo("home_0001"));

            var cutscene = new SceneEntry { Name = "cutt_son1001", Key = "cutt/cutt_son1001/cutt_son1001" };
            Assert.That(cutscene.DisplayName, Is.EqualTo("cutt_son1001"));
        }

        [Test]
        public void BuildKeepsOnlyScenesAndGroupsThemByCategory()
        {
            var assets = new List<UmaDatabaseEntry>
            {
                Entry("3d/envparam/training/ast_prm_training"),
                Entry("3d/env/set/pfb_env_set_0002"),
                Entry("cutt/cutt_son1001/cutt_son1001"),
                Entry("3d/env/home/pfb_env_home_0002"),
                Entry("3d/env/home/pfb_env_home_0001"),
                Entry("3d/env/race/pfb_env_race_10001"),
                Entry("3d/env/home/ast_home_0001"),
                null
            };

            Assert.That(SceneCatalog.TryBuild(assets, out var scenes, out string error), Is.True);
            Assert.That(error, Is.Null);
            Assert.That(scenes.Select(scene => scene.Key), Is.EqualTo(new[]
            {
                "3d/env/home/pfb_env_home_0001",
                "3d/env/home/pfb_env_home_0002",
                "3d/env/race/pfb_env_race_10001",
                "3d/env/set/pfb_env_set_0002",
                "cutt/cutt_son1001/cutt_son1001"
            }));
            Assert.That(scenes.Select(scene => scene.Category), Is.EqualTo(new[]
            {
                SceneCategory.Home,
                SceneCategory.Home,
                SceneCategory.Race,
                SceneCategory.Set,
                SceneCategory.Cutscene
            }));
            Assert.That(scenes[0].Folder, Is.EqualTo("3d/env/home"));
        }

        [Test]
        public void BuildReportsMissingOrEmptyCatalogs()
        {
            Assert.That(SceneCatalog.TryBuild(null, out var scenes, out string error), Is.False);
            Assert.That(scenes, Is.Empty);
            Assert.That(error, Is.Not.Null.And.Not.Empty);

            Assert.That(SceneCatalog.TryBuild(new List<UmaDatabaseEntry>(), out scenes, out error), Is.True);
            Assert.That(scenes, Is.Empty);
            Assert.That(error, Is.EqualTo("No scene bundles are installed."));
        }
    }
}
