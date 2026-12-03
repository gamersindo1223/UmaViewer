using Mono.Data.Sqlite;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Synthetic master rows and a bare canvas only. No game database, sound bank or scene is read.
    public class JukeboxTests
    {
        readonly List<Object> objects = new List<Object>();
        UmaViewerUI previousUi;

        [SetUp]
        public void SetUp()
        {
            previousUi = UmaViewerUI.Instance;
            UmaViewerUI.Instance = null;
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                for (int i = objects.Count - 1; i >= 0; i--)
                    if (objects[i]) Object.DestroyImmediate(objects[i]);
            }
            finally
            {
                objects.Clear();
                UmaViewerUI.Instance = previousUi;
            }
        }

        [Test]
        public void CatalogReadsTitlesCuesAndSkipsDuplicateTextRows()
        {
            using var connection = Database();
            Execute(connection, "CREATE TABLE jukebox_music_data (music_id INTEGER, sort INTEGER, is_hidden INTEGER, song_type INTEGER, short_length INTEGER, bgm_cue_name_short TEXT, bgm_cuesheet_name_short TEXT, bgm_cue_name_gamesize TEXT, bgm_cuesheet_name_gamesize TEXT)");
            Execute(connection, "CREATE TABLE text_data (id INTEGER, category INTEGER, \"index\" INTEGER, text TEXT)");
            Execute(connection, "INSERT INTO jukebox_music_data VALUES (1001, 9, 0, 5, 28000, 'snd_bgm_CS1001_Short', 'snd_bgm_CS1001_Short', 'snd_bgm_CS1001_GameSize', 'snd_bgm_CS1001_GameSize')");
            Execute(connection, "INSERT INTO jukebox_music_data VALUES (1002, 2, 1, 1, 15000, 'snd_bgm_CS1002_Short', 'snd_bgm_CS1002_Short', 'snd_bgm_CS1002_GameSize', 'snd_bgm_CS1002_GameSize')");
            Execute(connection, "INSERT INTO text_data VALUES (16, 16, 1001, 'Song A')");
            Execute(connection, "INSERT INTO text_data VALUES (999, 16, 1001, 'Song A duplicate')");
            Execute(connection, "INSERT INTO text_data VALUES (16, 16, 1002, 'Song B')");

            Assert.That(JukeboxCatalog.TryRead(connection, out var music, out string error), Is.True, error);
            Assert.That(music.Select(song => song.MusicId), Is.EqualTo(new[] { 1002, 1001 }), "sort, then music_id");
            Assert.That(music[1].Title, Is.EqualTo("Song A"));
            Assert.That(music[1].ShortLengthMilliseconds, Is.EqualTo(28000));
            Assert.That(music[1].CueSheet(gameSize: true), Is.EqualTo("snd_bgm_CS1001_GameSize"));
            Assert.That(music[1].CueName(gameSize: false), Is.EqualTo("snd_bgm_CS1001_Short"));
            Assert.That(music[0].IsHidden, Is.True);
        }

        [Test]
        public void CatalogKeepsSongWhenTextTitleIsMissing()
        {
            using var connection = Database();
            Execute(connection, "CREATE TABLE jukebox_music_data (music_id INTEGER, sort INTEGER, is_hidden INTEGER, song_type INTEGER, short_length INTEGER, bgm_cue_name_short TEXT, bgm_cuesheet_name_short TEXT, bgm_cue_name_gamesize TEXT, bgm_cuesheet_name_gamesize TEXT)");
            Execute(connection, "CREATE TABLE text_data (id INTEGER, category INTEGER, \"index\" INTEGER, text TEXT)");
            Execute(connection, "INSERT INTO jukebox_music_data VALUES (1003, 1, 0, 1, 0, '', '', '', '')");

            Assert.That(JukeboxCatalog.TryRead(connection, out var music, out string error), Is.True, error);
            Assert.That(music, Has.Count.EqualTo(1));
            Assert.That(music[0].Title, Is.Empty);
            Assert.That(music[0].DisplayTitle, Is.EqualTo("Music 1003"));
        }

        [Test]
        public void CatalogReportsMissingTableInsteadOfThrowing()
        {
            using var connection = Database();
            Assert.That(JukeboxCatalog.TryRead(connection, out var music, out string error), Is.False);
            Assert.That(music, Is.Empty);
            StringAssert.Contains("jukebox_music_data", error);
        }

        [Test]
        public void CatalogRequiresAnOpenConnection()
        {
            using var connection = new SqliteConnection("Data Source=:memory:");
            Assert.That(JukeboxCatalog.TryRead(connection, out _, out string error), Is.False);
            StringAssert.Contains("already-open", error);
        }

        [Test]
        public void BankLookupPrefersExactCueSheetAndRejectsNonAudioAssets()
        {
            var banks = new List<UmaDatabaseEntry>
            {
                new UmaDatabaseEntry { Name = "snd_bgm_CS1001_Short.awb" },
                new UmaDatabaseEntry { Name = "snd_bgm_CS1001_GameSize.awb" },
                new UmaDatabaseEntry { Name = "snd_bgm_CS1001_GameSize.acb" },
                new UmaDatabaseEntry { Name = "snd_bgm_CS1001_GameSize.prefab" }
            };
            Assert.That(JukeboxPlayer.FindBank(banks, "snd_bgm_CS1001_GameSize"), Is.SameAs(banks[1]));
            Assert.That(JukeboxPlayer.FindBank(banks, "SND_BGM_CS1001_GAMESIZE"), Is.SameAs(banks[1]));
            Assert.That(JukeboxPlayer.FindBank(banks, null), Is.Null);
            Assert.That(JukeboxPlayer.FindBank(null, "snd_bgm_CS1001_GameSize"), Is.Null);
        }

        [Test]
        public void MissingBankFailsWithAReadableErrorAndNoClip()
        {
            var go = NewObject("Jukebox player");
            var player = go.AddComponent<JukeboxPlayer>();
            Assert.That(player.IsLoaded, Is.False);
            player.Seek(2f);
            player.Stop();
            Assert.That(player.Open("Z:/synthetic/does-not-exist.awb", "cue", "title", false, 1f), Is.False);
            StringAssert.Contains("Sound bank not found", player.LastError);
            Assert.That(player.IsLoaded, Is.False);
            Assert.That(player.Duration, Is.Zero);
        }

        [Test]
        public void AttachBuildsTabPanelAndCatalogRows()
        {
            var ui = Fixture(out var canvas);
            var panel = JukeboxPanel.Attach(ui);
            Assert.That(panel, Is.Not.Null);
            Assert.That(ui.Jukebox, Is.SameAs(panel));
            var root = canvas.transform.Find("UI/Panels/Jukebox");
            Assert.That(root, Is.Not.Null);
            Assert.That(root.gameObject.activeSelf, Is.False, "The new tab starts hidden.");
            Assert.That(ui.TogglablePanels, Does.Contain(root.gameObject));

            var tabs = canvas.transform.Find("UI/TopBar/Scroll View/Viewport/Content");
            Assert.That(tabs.GetChild(2).name, Is.EqualTo("Jukebox"), "Inserted directly after Shows.");
            Assert.That(tabs.GetChild(2).GetComponentInChildren<TextMeshProUGUI>(true).text, Is.EqualTo("Jukebox"));

            panel.SetCatalog(new[] { Song(1001, "Song A"), Song(1002, "Song B") });
            var content = (RectTransform)Field(panel, "listContent");
            Assert.That(content.childCount, Is.EqualTo(2));
            Assert.That(Field(panel, "status").ToString(), Does.Contain("2 songs"));

            content.GetChild(0).GetComponent<Button>().onClick.Invoke();
            Assert.That(panel.Selected, Is.Not.Null);
            Assert.That(panel.Selected.MusicId, Is.EqualTo(1001));
            Assert.That(((Text)Field(panel, "title")).text, Is.EqualTo("Song A"));

            var search = (InputField)Field(panel, "search");
            search.text = "Song B";
            Call(panel, "RefreshRows");
            Assert.That(content.childCount, Is.EqualTo(1));
            Assert.That(((Text)Field(panel, "status")).text, Does.Contain("1 of 2"));

            tabs.GetChild(2).GetComponent<Button>().onClick.Invoke();
            Assert.That(root.gameObject.activeSelf, Is.True, "The cloned tab targets the new panel.");
        }

        UmaViewerUI Fixture(out GameObject canvas)
        {
            var owner = NewObject("Synthetic owner");
            owner.SetActive(false);
            var ui = owner.AddComponent<UmaViewerUI>();
            canvas = NewObject("Canvas", null, typeof(Canvas), typeof(CanvasScaler));
            ui.canvasScaler = canvas.GetComponent<CanvasScaler>();
            var uiRoot = NewObject("UI", canvas.transform);
            NewObject("Panels", uiRoot.transform);
            var topBar = NewObject("TopBar", uiRoot.transform);
            var scrollView = NewObject("Scroll View", topBar.transform);
            var viewport = NewObject("Viewport", scrollView.transform);
            var content = NewObject("Content", viewport.transform);
            Tab("Characters", content.transform);
            Tab("Shows", content.transform);
            Tab("Sounds", content.transform);

            var prefab = NewObject("Synthetic live card", null, typeof(UmaUIContainer));
            var card = prefab.GetComponent<UmaUIContainer>();
            card.Text = NewObject("Label", prefab.transform, typeof(Text)).GetComponent<Text>();
            card.Text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            ui.UmaContainerLivePrefab = prefab;
            return ui;
        }

        void Tab(string name, Transform parent)
        {
            var go = NewObject(name, parent, typeof(Image), typeof(Button));
            var label = NewObject("Text (TMP)", go.transform, typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            label.text = name;
        }

        static JukeboxMusic Song(int id, string title) => new JukeboxMusic
        {
            MusicId = id,
            Title = title,
            Sort = id,
            ShortLengthMilliseconds = 1000,
            CueNameShort = "snd_bgm_" + id + "_Short",
            CueSheetShort = "snd_bgm_" + id + "_Short",
            CueNameGameSize = "snd_bgm_" + id + "_GameSize",
            CueSheetGameSize = "snd_bgm_" + id + "_GameSize"
        };

        static SqliteConnection Database()
        {
            var connection = new SqliteConnection("Data Source=:memory:;Version=3;New=True;");
            connection.Open();
            return connection;
        }

        static void Execute(SqliteConnection connection, string sql)
        {
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }

        static object Field(object target, string name)
            => target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);
        static void Call(object target, string name)
            => target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                ?.Invoke(target, null);

        GameObject NewObject(string name, Transform parent = null, params Type[] components)
        {
            var go = Own(new GameObject(name, new[] { typeof(RectTransform) }.Concat(components).ToArray()));
            if (parent) go.transform.SetParent(parent, false);
            return go;
        }

        T Own<T>(T value) where T : Object { objects.Add(value); return value; }
    }
}
