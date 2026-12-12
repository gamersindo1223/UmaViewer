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
    // Synthetic master rows, a bare canvas and a dictionary graph. No game database or bundle is read.
    public class StoryTests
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
        public void TimelineNamesMatchTheInstalledLayout()
        {
            Assert.That(StoryCatalog.TimelineAssetName(20001011), Is.EqualTo("story/data/02/0001/storytimeline_020001011"));
            Assert.That(StoryCatalog.TimelineAssetName(41001001), Is.EqualTo("story/data/04/1001/storytimeline_041001001"));
            Assert.That(StoryCatalog.TimelineAssetName(90001001), Is.EqualTo("story/data/09/0001/storytimeline_090001001"));
            Assert.That(StoryCatalog.TimelineAssetName(100000001), Is.EqualTo("story/data/10/0000/storytimeline_100000001"));
            Assert.That(StoryCatalog.TimelineAssetName(1), Is.EqualTo("story/data/00/0000/storytimeline_000000001"));
        }

        [Test]
        public void CatalogListsTimelinePartsAndJoinsTitles()
        {
            using var connection = Database();
            CreateTables(connection);
            Execute(connection, "INSERT INTO main_story_data VALUES (102, 1, 2, 2, 1, 20001011, 0, 0, 0, 0, 0, 0, 0, 0)");
            // One row can carry several type-1 parts; every part is its own episode.
            Execute(connection, "INSERT INTO main_story_data VALUES (108, 1, 8, 6, 1, 20001051, 0, 0, 1, 20001053, 0, 0, 0, 0)");
            // Type 3 is a movie; type 4 a race. Neither has a timeline to read.
            Execute(connection, "INSERT INTO main_story_data VALUES (101, 1, 1, 1, 3, 20000001, 0, 0, 0, 0, 0, 0, 0, 0)");
            Execute(connection, "INSERT INTO text_data VALUES (1, 94, 102, 'The inherited wish')");
            Execute(connection, "INSERT INTO text_data VALUES (2, 94, 108, 'The big stage')");

            Execute(connection, "INSERT INTO chara_story_data VALUES (1, 1001, 1, 41001001)");
            Execute(connection, "INSERT INTO text_data VALUES (3, 92, 41001001, 'A dream of being number one')");
            Execute(connection, "INSERT INTO text_data VALUES (4, 6, 1001, 'Special Week')");

            Execute(connection, "INSERT INTO story_event_story_data VALUES (1, 1001, 1, 1, 90001001, 0, 0, 0, 0, 0, 0, 0, 0)");
            Execute(connection, "INSERT INTO text_data VALUES (5, 191, 1, 'Nice to meet you')");
            Execute(connection, "INSERT INTO text_data VALUES (6, 189, 1001, 'Run toward your dream')");

            Execute(connection, "INSERT INTO story_extra_story_data VALUES (1, 1001, 1, 1, 100000001, 0, 0, 0, 0, 0, 0, 0, 0)");

            Assert.That(StoryCatalog.TryRead(connection, out var entries, out string error), Is.True, error);
            Assert.That(entries, Has.Count.EqualTo(6), "3 main parts, 1 character, 1 event, 1 extra");

            var main = entries.Where(entry => entry.Category == StoryCategory.Main).ToList();
            Assert.That(main.Select(entry => entry.StoryId), Is.EqualTo(new[] { 20001011, 20001051, 20001053 }));
            Assert.That(main[0].Title, Is.EqualTo("The inherited wish"));
            Assert.That(main[0].Subtitle, Is.EqualTo("Main story · Episode 2"));
            Assert.That(main[1].Title, Is.EqualTo("The big stage"));
            Assert.That(main[1].Subtitle, Is.EqualTo("Main story · Episode 8 · Part 1/2"));
            Assert.That(main[2].Subtitle, Is.EqualTo("Main story · Episode 8 · Part 2/2"));

            var character = entries.Single(entry => entry.Category == StoryCategory.Character);
            Assert.That(character.Title, Is.EqualTo("A dream of being number one"));
            Assert.That(character.Subtitle, Is.EqualTo("Special Week · Episode 1"));
            Assert.That(character.CharaId, Is.EqualTo(1001));

            var storyEvent = entries.Single(entry => entry.Category == StoryCategory.Event);
            Assert.That(storyEvent.Title, Is.EqualTo("Nice to meet you"));
            Assert.That(storyEvent.Subtitle, Is.EqualTo("Run toward your dream · Episode 1"));

            var extra = entries.Single(entry => entry.Category == StoryCategory.Extra);
            Assert.That(extra.Title, Is.Empty);
            Assert.That(extra.DisplayTitle, Is.EqualTo("Episode 100000001"), "Extra episodes have no title row.");
            Assert.That(extra.Subtitle, Is.EqualTo("Run toward your dream · Episode 1"));
        }

        [Test]
        public void CatalogReportsMissingTablesInsteadOfThrowing()
        {
            using var connection = Database();
            Assert.That(StoryCatalog.TryRead(connection, out var entries, out string error), Is.False);
            Assert.That(entries, Is.Empty);
            StringAssert.Contains("main_story_data", error);
        }

        [Test]
        public void CatalogRequiresAnOpenConnection()
        {
            using var connection = new SqliteConnection("Data Source=:memory:");
            Assert.That(StoryCatalog.TryRead(connection, out _, out string error), Is.False);
            StringAssert.Contains("already-open", error);
        }

        [Test]
        public void ParseBuildsAbsoluteFrameLinesAndSkipsEmptyText()
        {
            var first = Clip("駿川たづな", "ふふ……ぜひ、素敵な思い出作りに\r\nチャレンジしてくださいね♪", 9001, 10, 151, "000000001", 7);
            var empty = Clip("", "", 9002, 20, 30, "000000001", 8);
            var second = Clip("トレーナー", "Second block", 0, 5, 60, "000000002", 1);

            var root = Root(new List<object>
            {
                Block(46, true, new List<object> { Pptr(1), Pptr(2) }),
                Block(50, true, new List<object> { Pptr(3) })
            });
            var resolved = new Dictionary<int, Dictionary<string, object>> { { 1, first }, { 2, empty }, { 3, second } };

            var timeline = StoryTimelineReader.Parse(1, root, Follow(resolved));

            Assert.That(timeline.StoryId, Is.EqualTo(1));
            Assert.That(timeline.Title, Is.EqualTo("Short episode"));
            Assert.That(timeline.Length, Is.EqualTo(1868));
            Assert.That(timeline.Lines, Has.Count.EqualTo(2), "The empty clip is not a line.");
            Assert.That(timeline.Lines[0].StartFrame, Is.EqualTo(10));
            Assert.That(timeline.Lines[0].Speaker, Is.EqualTo("駿川たづな"));
            Assert.That(timeline.Lines[0].CharaId, Is.EqualTo(9001));
            Assert.That(timeline.Lines[0].VoiceSheetId, Is.EqualTo("000000001"));
            Assert.That(timeline.Lines[0].CueId, Is.EqualTo(7));
            Assert.That(timeline.Lines[1].StartFrame, Is.EqualTo(51), "Block length offsets the next block.");
            Assert.That(timeline.Lines[1].BlockIndex, Is.EqualTo(1));
        }

        [Test]
        public void ParseSkipsDisabledTracksAndDanglingClips()
        {
            var root = Root(new List<object>
            {
                Block(46, false, new List<object> { Pptr(1) }),
                Block(10, true, new List<object> { Pptr(2), Pptr(3), Pptr(4) })
            });
            var good = Clip("A", "Kept", 1, 0, 10, "000000001", 1);
            var resolved = new Dictionary<int, Dictionary<string, object>> { { 3, good } };

            var timeline = StoryTimelineReader.Parse(9, root, pptr =>
            {
                int id = Convert.ToInt32(pptr["m_PathID"]);
                if (id == 2) throw new InvalidOperationException("dangling");
                if (id == 4) return null;
                return resolved[id];
            });

            Assert.That(timeline.Lines, Has.Count.EqualTo(1), "A disabled track and dangling PPtrs are skipped.");
            Assert.That(timeline.Lines[0].Text, Is.EqualTo("Kept"));
            Assert.That(timeline.Lines[0].StartFrame, Is.EqualTo(46), "The disabled block still advances the frame offset.");
        }

        [Test]
        public void ParseWithoutBlocksYieldsAnEmptyTimeline()
        {
            var root = new Dictionary<string, object> { { "StoryId", "000000123" }, { "Length", 10 } };
            var timeline = StoryTimelineReader.Parse(7, root, _ => null);
            Assert.That(timeline.StoryId, Is.EqualTo(123));
            Assert.That(timeline.Lines, Is.Empty);
        }

        [Test]
        public void AttachBuildsTabPanelAndCategoryRows()
        {
            var ui = Fixture(out var canvas);
            JukeboxPanel.Attach(ui);
            var panel = StoryPanel.Attach(ui);
            Assert.That(panel, Is.Not.Null);
            Assert.That(ui.Story, Is.SameAs(panel));
            var root = canvas.transform.Find("UI/Panels/Story");
            Assert.That(root, Is.Not.Null);
            Assert.That(root.gameObject.activeSelf, Is.False, "The new tab starts hidden.");
            Assert.That(ui.TogglablePanels, Does.Contain(root.gameObject));

            var tabs = canvas.transform.Find("UI/TopBar/Scroll View/Viewport/Content");
            Assert.That(tabs.GetChild(3).name, Is.EqualTo("Story"), "Inserted directly after Jukebox.");
            Assert.That(tabs.GetChild(3).GetComponentInChildren<TextMeshProUGUI>(true).text, Is.EqualTo("Story"));

            panel.SetCatalog(new[]
            {
                Entry(StoryCategory.Main, 20001011, "Episode A", "Main story · Episode 1"),
                Entry(StoryCategory.Main, 20001021, "Episode B", "Main story · Episode 2"),
                Entry(StoryCategory.Character, 41001001, "Chara A", "Special Week · Episode 1")
            });
            var content = (RectTransform)Field(panel, "listContent");
            Assert.That(content.childCount, Is.EqualTo(2), "Only the selected category is listed.");
            Assert.That(Field(panel, "status").ToString(), Does.Contain("2 main episodes"));

            content.GetChild(0).GetComponent<Button>().onClick.Invoke();
            Assert.That(panel.Selected, Is.Not.Null);
            Assert.That(panel.Selected.StoryId, Is.EqualTo(20001011));
            Assert.That(((Text)Field(panel, "title")).text, Is.EqualTo("Episode A"));

            var search = (InputField)Field(panel, "search");
            search.text = "Episode B";
            Call(panel, "RefreshRows");
            Assert.That(content.childCount, Is.EqualTo(1));
            Assert.That(((Text)Field(panel, "status")).text, Does.Contain("1 of 2"));

            panel.SetCategory(StoryCategory.Character);
            Assert.That(content.childCount, Is.EqualTo(1));
            Assert.That(((Text)Field(panel, "status")).text, Does.Contain("1 character episode"));

            tabs.GetChild(3).GetComponent<Button>().onClick.Invoke();
            Assert.That(root.gameObject.activeSelf, Is.True, "The cloned tab targets the new panel.");
        }

        [Test]
        public void CatalogListsScenarioRowsWithTitlesAndLists()
        {
            using var connection = Database();
            CreateTables(connection);
            Execute(connection, "INSERT INTO single_mode_story_data (id, story_id, card_id, card_chara_id, gallery_list_id, gallery_sort, gallery_flag) VALUES (1, 501001513, 100101, 1001, 1, 0, 1)");
            Execute(connection, "INSERT INTO single_mode_story_data (id, story_id, card_id, card_chara_id, gallery_list_id, gallery_sort, gallery_flag) VALUES (2, 501002513, 100201, 1002, 1, 0, 1)");
            Execute(connection, "INSERT INTO single_mode_story_data (id, story_id, card_id, card_chara_id, gallery_list_id, gallery_sort, gallery_flag) VALUES (3, 501003513, 100301, 1003, 2, 0, 0)");
            Execute(connection, "INSERT INTO text_data VALUES (10, 181, 501001513, 'Pose')");
            Execute(connection, "INSERT INTO text_data VALUES (11, 181, 501002513, 'Landscape')");
            Execute(connection, "INSERT INTO text_data VALUES (12, 6, 1001, 'Special Week')");
            Execute(connection, "INSERT INTO text_data VALUES (13, 6, 1002, 'Silence Suzuka')");
            Execute(connection, "INSERT INTO text_data VALUES (14, 4, 100201, 'Silence Suzuka (Punk)')");

            Assert.That(StoryCatalog.TryRead(connection, out var entries, out string error), Is.True, error);
            var scenario = entries.Where(entry => entry.Category == StoryCategory.Scenario).ToList();
            Assert.That(scenario, Has.Count.EqualTo(2), "gallery_flag 0 rows are not listed");
            Assert.That(scenario[0].StoryId, Is.EqualTo(501001513));
            Assert.That(scenario[0].Title, Is.EqualTo("Pose"));
            Assert.That(scenario[0].Subtitle, Is.EqualTo("Scenario · List 1 · Special Week"));
            Assert.That(scenario[0].CharaId, Is.EqualTo(1001));
            Assert.That(scenario[0].GroupId, Is.EqualTo(1));
            Assert.That(scenario[0].TimelineKey,
                Is.EqualTo("story/data/50/1001/storytimeline_501001513"));
            Assert.That(scenario[1].Subtitle,
                Is.EqualTo("Scenario · List 1 · Silence Suzuka · Silence Suzuka (Punk)"));
            Assert.That(scenario[1].TimelineKey,
                Is.EqualTo("story/data/50/1002/storytimeline_501002513"));
        }

        [Test]
        public void ScenarioPagingShowsAHundredRowsAndResetsOnSearch()
        {
            var ui = Fixture(out _);
            JukeboxPanel.Attach(ui);
            var panel = StoryPanel.Attach(ui);
            var entries = new List<StoryEntry>();
            for (int i = 1; i <= 250; i++)
                entries.Add(Entry(StoryCategory.Scenario, 500000000 + i, "Scenario " + i, "Scenario · List 1"));
            panel.SetCatalog(entries);
            panel.SetCategory(StoryCategory.Scenario);

            var content = (RectTransform)Field(panel, "listContent");
            Assert.That(panel.Page, Is.EqualTo(0));
            Assert.That(content.childCount, Is.EqualTo(StoryPanel.PageSize));
            Assert.That(((Text)Field(panel, "status")).text, Does.Contain("250 scenario episodes"));
            Assert.That(((Text)Field(panel, "status")).text, Does.Contain("Page 1/3"));

            panel.SetPage(2);
            Assert.That(panel.Page, Is.EqualTo(2));
            Assert.That(content.childCount, Is.EqualTo(50));
            Assert.That(((Text)Field(panel, "status")).text, Does.Contain("Page 3/3"));

            panel.SetPage(99);
            Assert.That(panel.Page, Is.EqualTo(2), "An out-of-range page clamps to the last page.");

            var search = (InputField)Field(panel, "search");
            search.text = "Scenario 250";
            Call(panel, "RefreshRows");
            Assert.That(content.childCount, Is.EqualTo(1));
            Assert.That(((Text)Field(panel, "status")).text, Does.Contain("1 of 250"));
        }

        static StoryEntry Entry(StoryCategory category, int storyId, string title, string subtitle) => new StoryEntry
        {
            Category = category,
            RowId = storyId,
            StoryId = storyId,
            GroupId = storyId,
            Episode = 1,
            Title = title,
            Subtitle = subtitle
        };

        static Dictionary<string, object> Root(List<object> blocks) => new Dictionary<string, object>
        {
            { "StoryId", "000000001" },
            { "Title", "Short episode" },
            { "Length", 1868 },
            { "BlockList", blocks }
        };

        static Dictionary<string, object> Block(int length, bool enabled, List<object> clips) => new Dictionary<string, object>
        {
            { "BlockLength", length },
            { "TextTrack", new Dictionary<string, object> { { "Enable", enabled ? 1 : 0 }, { "ClipList", clips } } }
        };

        static Dictionary<string, object> Clip(string speaker, string text, int chara, int start, int length,
            string voiceSheet, int cue) => new Dictionary<string, object>
        {
            { "Name", speaker },
            { "Text", text },
            { "CharaId", chara },
            { "StartFrame", start },
            { "ClipLength", length },
            { "VoiceSheetId", voiceSheet },
            { "CueId", cue }
        };

        static Dictionary<string, object> Pptr(int id) => new Dictionary<string, object>
        {
            { "m_FileID", 0 },
            { "m_PathID", (long)id }
        };

        static Func<Dictionary<string, object>, Dictionary<string, object>> Follow(
            Dictionary<int, Dictionary<string, object>> resolved) => pptr => resolved[Convert.ToInt32(pptr["m_PathID"])];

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

        static void CreateTables(SqliteConnection connection)
        {
            Execute(connection, "CREATE TABLE main_story_data (id INTEGER, part_id INTEGER, episode_index INTEGER, story_number INTEGER, story_type_1 INTEGER, story_id_1 INTEGER, story_type_2 INTEGER, story_id_2 INTEGER, story_type_3 INTEGER, story_id_3 INTEGER, story_type_4 INTEGER, story_id_4 INTEGER, story_type_5 INTEGER, story_id_5 INTEGER)");
            Execute(connection, "CREATE TABLE chara_story_data (id INTEGER, chara_id INTEGER, episode_index INTEGER, story_id INTEGER)");
            Execute(connection, "CREATE TABLE story_event_story_data (id INTEGER, story_event_id INTEGER, episode_index_id INTEGER, story_type_1 INTEGER, story_id_1 INTEGER, story_type_2 INTEGER, story_id_2 INTEGER, story_type_3 INTEGER, story_id_3 INTEGER, story_type_4 INTEGER, story_id_4 INTEGER, story_type_5 INTEGER, story_id_5 INTEGER)");
            Execute(connection, "CREATE TABLE story_extra_story_data (id INTEGER, story_extra_id INTEGER, episode_index_id INTEGER, story_type_1 INTEGER, story_id_1 INTEGER, story_type_2 INTEGER, story_id_2 INTEGER, story_type_3 INTEGER, story_id_3 INTEGER, story_type_4 INTEGER, story_id_4 INTEGER, story_type_5 INTEGER, story_id_5 INTEGER)");
            Execute(connection, "CREATE TABLE single_mode_story_data (id INTEGER, story_id INTEGER, card_id INTEGER, card_chara_id INTEGER, gallery_list_id INTEGER, gallery_sort INTEGER, gallery_flag INTEGER)");
            Execute(connection, "CREATE TABLE text_data (id INTEGER, category INTEGER, \"index\" INTEGER, text TEXT)");
        }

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

    /// <summary>Page arithmetic is pure; these run without a canvas.</summary>
    public class StoryPagingTests
    {
        [Test]
        public void PageCountRoundsUpAndNeverDropsBelowOne()
        {
            Assert.That(StoryPaging.PageCount(0), Is.EqualTo(1));
            Assert.That(StoryPaging.PageCount(1), Is.EqualTo(1));
            Assert.That(StoryPaging.PageCount(100), Is.EqualTo(1));
            Assert.That(StoryPaging.PageCount(101), Is.EqualTo(2));
            Assert.That(StoryPaging.PageCount(250), Is.EqualTo(3));
        }

        [Test]
        public void ClampAndSliceHandleTheLastPage()
        {
            Assert.That(StoryPaging.ClampPage(-1, 250), Is.EqualTo(0));
            Assert.That(StoryPaging.ClampPage(0, 250), Is.EqualTo(0));
            Assert.That(StoryPaging.ClampPage(2, 250), Is.EqualTo(2));
            Assert.That(StoryPaging.ClampPage(99, 250), Is.EqualTo(2));
            Assert.That(StoryPaging.PageStart(2), Is.EqualTo(200));
            Assert.That(StoryPaging.CountOnPage(0, 250), Is.EqualTo(100));
            Assert.That(StoryPaging.CountOnPage(1, 250), Is.EqualTo(100));
            Assert.That(StoryPaging.CountOnPage(2, 250), Is.EqualTo(50));
            Assert.That(StoryPaging.CountOnPage(0, 0), Is.EqualTo(0));
        }
    }

    /// <summary>The scenario query runs against an in-memory master with only its two tables.</summary>
    public class StoryScenarioTests
    {
        [Test]
        public void CatalogListsGalleryFlaggedScenarioRowsWithTitlesAndLists()
        {
            using var connection = new SqliteConnection("Data Source=:memory:");
            connection.Open();
            Execute(connection, "CREATE TABLE single_mode_story_data (id INTEGER, story_id INTEGER, card_id INTEGER, card_chara_id INTEGER, gallery_list_id INTEGER, gallery_sort INTEGER, gallery_flag INTEGER)");
            Execute(connection, "CREATE TABLE text_data (id INTEGER, category INTEGER, \"index\" INTEGER, text TEXT)");
            Execute(connection, "INSERT INTO single_mode_story_data (id, story_id, card_id, card_chara_id, gallery_list_id, gallery_sort, gallery_flag) VALUES (1, 501001513, 100101, 1001, 1, 0, 1)");
            Execute(connection, "INSERT INTO single_mode_story_data (id, story_id, card_id, card_chara_id, gallery_list_id, gallery_sort, gallery_flag) VALUES (2, 501002513, 100201, 1002, 1, 0, 1)");
            Execute(connection, "INSERT INTO single_mode_story_data (id, story_id, card_id, card_chara_id, gallery_list_id, gallery_sort, gallery_flag) VALUES (3, 501003513, 100301, 1003, 2, 0, 0)");
            Execute(connection, "INSERT INTO text_data VALUES (10, 181, 501001513, 'Pose')");
            Execute(connection, "INSERT INTO text_data VALUES (11, 181, 501002513, 'Landscape')");
            Execute(connection, "INSERT INTO text_data VALUES (12, 6, 1001, 'Special Week')");
            Execute(connection, "INSERT INTO text_data VALUES (13, 6, 1002, 'Silence Suzuka')");
            Execute(connection, "INSERT INTO text_data VALUES (14, 4, 100201, 'Silence Suzuka (Punk)')");

            Assert.That(StoryCatalog.TryRead(connection, out var entries, out _), Is.True);
            var scenario = entries.Where(entry => entry.Category == StoryCategory.Scenario).ToList();
            Assert.That(scenario, Has.Count.EqualTo(2), "gallery_flag 0 rows are not listed");
            Assert.That(scenario[0].StoryId, Is.EqualTo(501001513));
            Assert.That(scenario[0].Title, Is.EqualTo("Pose"));
            Assert.That(scenario[0].Subtitle, Is.EqualTo("Scenario · List 1 · Special Week"));
            Assert.That(scenario[0].CharaId, Is.EqualTo(1001));
            Assert.That(scenario[0].GroupId, Is.EqualTo(1));
            Assert.That(scenario[0].TimelineKey,
                Is.EqualTo("story/data/50/1001/storytimeline_501001513"));
            Assert.That(scenario[1].Subtitle,
                Is.EqualTo("Scenario · List 1 · Silence Suzuka · Silence Suzuka (Punk)"));
            Assert.That(scenario[1].TimelineKey,
                Is.EqualTo("story/data/50/1002/storytimeline_501002513"));
        }

        [Test]
        public void CatalogIncludesScenarioProloguesWhenScenarioTableExists()
        {
            using var connection = new SqliteConnection("Data Source=:memory:");
            connection.Open();
            Execute(connection, "CREATE TABLE single_mode_story_data (id INTEGER, story_id INTEGER, card_id INTEGER, card_chara_id INTEGER, gallery_list_id INTEGER, gallery_sort INTEGER, gallery_flag INTEGER)");
            Execute(connection, "CREATE TABLE single_mode_scenario (id INTEGER, prologue_id INTEGER)");
            Execute(connection, "CREATE TABLE text_data (id INTEGER, category INTEGER, \"index\" INTEGER, text TEXT)");
            Execute(connection, "INSERT INTO single_mode_scenario VALUES (14, 80000014)");
            Execute(connection, "INSERT INTO text_data VALUES (1, 119, 14, 'らっしゃい！トレセン軒！\\n～恩返し、始めました～')");

            Assert.That(StoryCatalog.TryRead(connection, out var entries, out _), Is.True);
            var scenario = entries.Single(entry => entry.Category == StoryCategory.Scenario);
            Assert.That(scenario.StoryId, Is.EqualTo(80000014));
            Assert.That(scenario.TimelineKey, Is.EqualTo("story/data/08/0000/storytimeline_080000014"));
            Assert.That(scenario.Title, Is.EqualTo("らっしゃい！トレセン軒！ ～恩返し、始めました～"));
            Assert.That(scenario.Subtitle, Is.EqualTo("Scenario 14 · Prologue"));
        }

        static void Execute(SqliteConnection connection, string sql)
        {
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }
    }

    /// <summary>The still track is pure field mapping: synthetic blocks, no bundle.</summary>
    public class StoryStillTests
    {
        [Test]
        public void StillClipsUseAbsoluteFramesAndDeriveSetAndPage()
        {
            var root = Root(new List<object>
            {
                Block(40, new List<object> { Pptr(1) }, new List<object> { Pptr(4) }),
                Block(30, new List<object>(), new List<object> { Pptr(5), Pptr(6) })
            });
            var resolved = new Dictionary<int, Dictionary<string, object>>
            {
                { 4, Still(20001011, 200010110, true, 10, 30) },
                { 5, Still(-1, 200020111, true, 5, 20) },
                { 6, Still(20002011, 200020110, false, 8, 10) }
            };

            var timeline = StoryTimelineReader.Parse(1, root, Follow(resolved));

            Assert.That(timeline.Stills, Has.Count.EqualTo(3), "Every enabled still clip is kept.");
            var first = timeline.Stills[0];
            Assert.That(first.StartFrame, Is.EqualTo(10));
            Assert.That(first.EndFrame, Is.EqualTo(40));
            Assert.That(first.StillId, Is.EqualTo(20001011));
            Assert.That(first.PageId, Is.EqualTo(0));
            Assert.That(first.AssetName, Is.EqualTo("story/still/02/0001/020001011/still_020001011_00"));

            var second = timeline.Stills[1];
            Assert.That(second.StartFrame, Is.EqualTo(45), "The second block offsets its clips.");
            Assert.That(second.StillId, Is.EqualTo(20002011), "A -1 clip id is read from the group.");
            Assert.That(second.PageId, Is.EqualTo(1));
            Assert.That(second.AssetName, Is.EqualTo("story/still/02/0002/020002011/still_020002011_10"));

            Assert.That(timeline.Stills[2].Visible, Is.False);
            Assert.That(timeline.Stills[2].StartFrame, Is.EqualTo(48));
        }

        [Test]
        public void StillAtReturnsTheLastVisibleEventAndNullAfterAHide()
        {
            var root = Root(new List<object>
            {
                Block(0, new List<object>(), new List<object> { Pptr(4), Pptr(5), Pptr(6) })
            });
            var resolved = new Dictionary<int, Dictionary<string, object>>
            {
                { 4, Still(20001011, 200010110, true, 10, 30) },
                { 5, Still(20002011, 200020111, true, 45, 20) },
                { 6, Still(20002011, 200020110, false, 48, 10) }
            };

            var timeline = StoryTimelineReader.Parse(1, root, Follow(resolved));

            Assert.That(timeline.StillAt(9), Is.Null);
            Assert.That(timeline.StillAt(10).StillId, Is.EqualTo(20001011));
            Assert.That(timeline.StillAt(44).StillId, Is.EqualTo(20001011));
            Assert.That(timeline.StillAt(45).PageId, Is.EqualTo(1));
            Assert.That(timeline.StillAt(47).PageId, Is.EqualTo(1));
            Assert.That(timeline.StillAt(48), Is.Null, "IsVisible 0 is a hide event.");
            Assert.That(timeline.StillAt(200), Is.Null);
        }

        [Test]
        public void DisabledStillTracksAndClipsAreSkipped()
        {
            var root = Root(new List<object>
            {
                Block(20, new List<object>(), new List<object> { Pptr(4), Pptr(5) }),
                new Dictionary<string, object>
                {
                    { "BlockLength", 10 },
                    { "StillTrack", new Dictionary<string, object> { { "Enable", 0 }, { "ClipList", new List<object> { Pptr(6) } } } }
                }
            });
            var disabled = Still(20002011, 200020110, true, 1, 5);
            disabled["IsEnableClip"] = 0;
            var resolved = new Dictionary<int, Dictionary<string, object>>
            {
                { 4, Still(20001011, 200010110, true, 0, 5) },
                { 5, disabled },
                { 6, Still(20003011, 200030110, true, 0, 5) }
            };

            var timeline = StoryTimelineReader.Parse(1, root, Follow(resolved));

            Assert.That(timeline.Stills, Has.Count.EqualTo(1));
            Assert.That(timeline.Stills[0].StillId, Is.EqualTo(20001011));
        }

        [Test]
        public void StillAssetNamePacksPageAndOrder()
        {
            Assert.That(GalleryCatalog.StillAssetName(20001011, 0, 0),
                Is.EqualTo("story/still/02/0001/020001011/still_020001011_00"));
            Assert.That(GalleryCatalog.StillAssetName(20002011, 1, 0),
                Is.EqualTo("story/still/02/0002/020002011/still_020002011_10"));
            Assert.That(GalleryCatalog.StillAssetName(20002011, 1, 4),
                Is.EqualTo("story/still/02/0002/020002011/still_020002011_14"));
        }

        static Dictionary<string, object> Root(List<object> blocks) => new Dictionary<string, object>
        {
            { "StoryId", "000000001" },
            { "Title", "Synthetic" },
            { "Length", 100 },
            { "BlockList", blocks }
        };

        static Dictionary<string, object> Block(int length, List<object> textClips, List<object> stillClips)
            => new Dictionary<string, object>
            {
                { "BlockLength", length },
                { "TextTrack", new Dictionary<string, object> { { "Enable", 1 }, { "ClipList", textClips } } },
                { "StillTrack", new Dictionary<string, object> { { "Enable", 1 }, { "ClipList", stillClips } } }
            };

        static Dictionary<string, object> Still(int stillId, int groupId, bool visible, int start, int length)
            => new Dictionary<string, object>
            {
                { "StoryStillId", stillId },
                { "StoryStillGroupId", groupId },
                { "IsVisible", visible ? 1 : 0 },
                { "IsEnableClip", 1 },
                { "StartFrame", start },
                { "ClipLength", length }
            };

        static Dictionary<string, object> Pptr(int id) => new Dictionary<string, object>
        {
            { "m_FileID", 0 },
            { "m_PathID", (long)id }
        };

        static Func<Dictionary<string, object>, Dictionary<string, object>> Follow(
            Dictionary<int, Dictionary<string, object>> resolved)
            => pptr => resolved[Convert.ToInt32(pptr["m_PathID"])];
    }

    /// <summary>Voice bank names and eligibility are pure; no bank is opened.</summary>
    public class StoryVoiceCatalogTests
    {
        [Test]
        public void BankNameFormatsTheSheetAndFallsBackToTheStoryId()
        {
            Assert.That(StoryVoiceCatalog.BankName("020001011", 20001011),
                Is.EqualTo("sound/c/snd_voi_story_020001011.awb"));
            Assert.That(StoryVoiceCatalog.BankName("-1", 20001011),
                Is.EqualTo("sound/c/snd_voi_story_020001011.awb"),
                "The -1 marker falls back to the story id.");
            Assert.That(StoryVoiceCatalog.BankName(null, 20001011),
                Is.EqualTo("sound/c/snd_voi_story_020001011.awb"));
            Assert.That(StoryVoiceCatalog.BankName("", 0), Is.Null);
        }

        [Test]
        public void ParseSheetAcceptsDecimalStringsOnly()
        {
            Assert.That(StoryVoiceCatalog.ParseSheet("000000001"), Is.EqualTo(1));
            Assert.That(StoryVoiceCatalog.ParseSheet("020001011"), Is.EqualTo(20001011));
            Assert.That(StoryVoiceCatalog.ParseSheet("-1"), Is.EqualTo(-1));
            Assert.That(StoryVoiceCatalog.ParseSheet(""), Is.EqualTo(0));
            Assert.That(StoryVoiceCatalog.ParseSheet("voice"), Is.EqualTo(0));
            Assert.That(StoryVoiceCatalog.ParseSheet(null), Is.EqualTo(0));
        }

        [Test]
        public void HasVoiceRequiresASheetAndANonNegativeCue()
        {
            Assert.That(StoryVoiceCatalog.HasVoice(new StoryLine { VoiceSheetId = "020001011", CueId = 0 }), Is.True);
            Assert.That(StoryVoiceCatalog.HasVoice(new StoryLine { VoiceSheetId = "020001011", CueId = 24 }), Is.True);
            Assert.That(StoryVoiceCatalog.HasVoice(new StoryLine { VoiceSheetId = "020001011", CueId = -1 }), Is.False);
            Assert.That(StoryVoiceCatalog.HasVoice(new StoryLine { VoiceSheetId = "-1", CueId = 3 }), Is.False);
            Assert.That(StoryVoiceCatalog.HasVoice(new StoryLine { VoiceSheetId = "", CueId = 0 }), Is.False);
            Assert.That(StoryVoiceCatalog.HasVoice(null), Is.False);
        }

        [Test]
        public void LineEndFrameIsStartPlusLength()
        {
            var line = new StoryLine { StartFrame = 151, ClipLength = 90 };
            Assert.That(line.EndFrame, Is.EqualTo(241));
        }
    }
}
