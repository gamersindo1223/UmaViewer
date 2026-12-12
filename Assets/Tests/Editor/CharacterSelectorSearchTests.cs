using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Synthetic selector data only; no database, bundle loads, playback or persisted scene edits.
    public class CharacterSelectorSearchTests
    {
        readonly List<Object> objects = new List<Object>();
        UmaViewerUI previousUi;
        UmaViewerMain previousMain;

        [SetUp]
        public void SetUp()
        {
            previousUi = UmaViewerUI.Instance;
            previousMain = UmaViewerMain.Instance;
            UmaViewerMain.Instance = null; // Icon refresh must not consult a real loaded viewer.
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                for (int i = objects.Count - 1; i >= 0; i--)
                    if (objects[i])
                    {
                        // Panel teardown normally defers HUD destruction in Play. This fixture
                        // is synchronous EditMode, so release its test-owned HUD explicitly first.
                        if (objects[i] is GameObject go && go.TryGetComponent(out GachaReplayPanel panel))
                        {
                            var hud = (GachaReplayHud)Field(panel, "hud");
                            if (hud) Object.DestroyImmediate(hud.gameObject);
                            Set(panel, "hud", null);
                        }
                        Object.DestroyImmediate(objects[i]);
                    }
            }
            finally
            {
                objects.Clear();
                UmaViewerUI.Instance = previousUi;
                UmaViewerMain.Instance = previousMain;
            }
        }

        [TestCase("1089")]
        [TestCase(" [1089] ")]
        [TestCase(" [1089] SYNTHETIC ENGLISH ")]
        [TestCase("Synthetic master")]
        [TestCase("english")]
        [TestCase(" \t ")]
        [TestCase(null)]
        public void BothSelectorsMatchIdsFullLabelsAndAvailableNames(string query)
        {
            var character = Character();
            Assert.That(CharacterSelectionLabel.Format(character), Is.EqualTo("[1089] Synthetic English"));
            Assert.That(CharacterSelectionLabel.Matches(character, query), Is.True);
            Assert.That(GachaReplayPanel.Matches(Entry(108901, character, "Original"), query), Is.True);
            Assert.That(character.GetName(), Is.EqualTo("Synthetic English"), "Global naming is unchanged.");
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase(" ")]
        public void MissingEnglishNeverSynthesizesAnAlias(string english)
        {
            var character = Character();
            character.EnName = english;
            Assert.That(CharacterSelectionLabel.Format(character), Is.EqualTo("[1089] Synthetic master"));
            Assert.That(CharacterSelectionLabel.Matches(character, "Synthetic English"), Is.False);
            Assert.That(CharacterSelectionLabel.Matches(character, "1090"), Is.False);
            Assert.That(CharacterSelectionLabel.Matches(null, ""), Is.False);
        }

        [Test]
        public void UnresolvedCharacterStillHasSearchableCatalogIdentity()
        {
            Assert.That(CharacterSelectionLabel.Format(1089, null, "Catalog master name"), Is.EqualTo("[1089] Catalog master name"));
            Assert.That(CharacterSelectionLabel.Matches(1089, null, "Catalog master name", " [1089] CATALOG MASTER NAME "), Is.True);
            Assert.That(CharacterSelectionLabel.Format(1089, null), Is.EqualTo("[1089]"));
        }

        [TestCase("grand", 108901)]
        [TestCase("108902", 108902)]
        [TestCase("Card 108902", 108902)]
        public void DiscoveryPrefersMatchingCardButEmptyOutfitFilterRetainsEverySibling(string query, int expectedCard)
        {
            var character = Character();
            var original = Entry(108901, character, "Grand synthetic title");
            var alternate = Entry(108902, character, "Summer synthetic title");
            var entries = new[] { original, alternate };
            var before = GachaReplaySession.Active;
            var lineup = new GachaReplayLineup();
            var chosen = GachaReplayPanel.SelectForBrowsing(entries, query, "", original);
            Assert.That(chosen.CardId, Is.EqualTo(expectedCard));
            Assert.That(entries.Count(e => GachaReplayPanel.Matches(e, "")), Is.EqualTo(2));
            Assert.That(GachaReplayPanel.SelectForBrowsing(entries, query, "", alternate, false), Is.SameAs(alternate),
                "A later explicit outfit click is not undone by the discovery query.");
            Assert.That(lineup.FilledCount, Is.Zero);
            Assert.That(GachaReplaySession.Active, Is.SameAs(before));
        }

        [Test]
        public void ExplicitOutfitFilterOwnsSelectionIncludingUnavailableAndNoResults()
        {
            var character = Character();
            var original = Entry(108901, character, "Grand synthetic title");
            var alternate = Entry(108902, character, "Summer synthetic title", "Synthetic unavailable asset");
            var entries = new[] { original, alternate };
            Assert.That(GachaReplayPanel.SelectForBrowsing(entries, "grand", "summer", original), Is.SameAs(alternate));
            Assert.That(alternate.IsAvailable, Is.False);
            Assert.That(GachaReplayPanel.SelectForBrowsing(entries, "grand", "no outfit", original), Is.Null);
            Assert.That(GachaReplayPanel.SelectForBrowsing(entries, "grand", "", alternate, false), Is.SameAs(alternate));
        }

        [Test]
        public void NormalSelectorClonesOnlyInputAndKeepsExistingRowsCallbacksAndScroll()
        {
            var owner = NewObject("Inactive owner");
            owner.SetActive(false);
            var ui = owner.AddComponent<UmaViewerUI>();
            var host = NewObject("Character panel").transform;
            var scroll = NewObject("Character List", host, typeof(ScrollRect)).GetComponent<ScrollRect>();
            ui.CharactersList = scroll;
            var rect = (RectTransform)scroll.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.up;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = new Vector2(255, -90);
            scroll.content = (RectTransform)NewObject("Existing content", scroll.transform).transform;
            scroll.content.anchoredPosition = new Vector2(0, 137);
            var content = scroll.content;
            var position = content.anchoredPosition;
            var bottom = rect.offsetMin;
            var top = rect.offsetMax;
            var page = NewObject("Other existing page", null, typeof(PageManager)).GetComponent<PageManager>();
            ui.MobCharactersPageCtrl = page;
            var template = NewObject("Search", page.transform, typeof(Image), typeof(InputField)).GetComponent<InputField>();
            template.targetGraphic = template.GetComponent<Image>();
            template.textComponent = Label("Text", template.transform);
            template.placeholder = Label("Placeholder", template.transform);
            ((RectTransform)template.transform).sizeDelta = new Vector2(360, 40);
            template.SetTextWithoutNotify("untouched source query");
            template.interactable = false;
            page.SearchText = template;
            var rows = (Dictionary<UmaUIContainer, CharaEntry>)Field(ui, "characterRows");
            var first = Row(content);
            var second = Row(content);
            rows.Add(first, Character());
            rows.Add(second, new CharaEntry { Id = 1090, Name = "Other character" });
            int clicked = 0;
            first.Button.onClick.AddListener(() => clicked++);
            Call(ui, "InitializeCharacterSearch");
            var search = (InputField)Field(ui, "characterSearch");
            Assert.That(search, Is.Not.SameAs(template));
            Assert.That(search.GetComponent<PageManager>(), Is.Null);
            Assert.That(search.onValueChanged.GetPersistentEventCount(), Is.Zero);
            Assert.That(search.onEndEdit.GetPersistentEventCount(), Is.Zero);
            Assert.That(search.onSubmit.GetPersistentEventCount(), Is.Zero);
            Assert.That(search.targetGraphic.GetComponent<Image>().color, Is.EqualTo(template.GetComponent<Image>().color));
            Assert.That(search.textComponent.font, Is.SameAs(template.textComponent.font));
            Assert.That(rect.offsetMin, Is.EqualTo(bottom));
            Assert.That(rect.offsetMax, Is.EqualTo(top - new Vector2(0, 40)));
            Call(ui, "InitializeCharacterSearch");
            Assert.That(Field(ui, "characterSearch"), Is.SameAs(search), "Install is idempotent.");
            search.text = " [1089] synthetic english ";
            Assert.That(first.gameObject.activeSelf, Is.True);
            Assert.That(second.gameObject.activeSelf, Is.False);
            Assert.That(clicked, Is.Zero);
            search.text = "absent";
            Assert.That(first.gameObject.activeSelf || second.gameObject.activeSelf, Is.False);
            search.text = "";
            Assert.That(first.gameObject.activeSelf && second.gameObject.activeSelf, Is.True);
            Assert.That(scroll.content, Is.SameAs(content));
            Assert.That(content.childCount, Is.EqualTo(2));
            Assert.That(content.anchoredPosition, Is.EqualTo(position));
            first.Button.onClick.Invoke();
            Assert.That(clicked, Is.EqualTo(1), "Existing selection callback survives filtering.");
            Assert.That(template.text, Is.EqualTo("untouched source query"));
            Assert.That(template.interactable, Is.False);
        }

        [Test]
        public void SidebarSearchFiltersRowsWithoutRecreatingThemOrStartingPlayback()
        {
            // Keep panel inactive to avoid catalog population; fill its real sidebar with synthetic rows.
            var owner = NewObject("Inactive owner");
            owner.SetActive(false);
            var ui = owner.AddComponent<UmaViewerUI>();
            var canvas = NewObject("Canvas", null, typeof(Canvas), typeof(CanvasScaler));
            ui.canvasScaler = canvas.GetComponent<CanvasScaler>();
            var host = NewObject("Gacha List", canvas.transform, typeof(ScrollRect)).transform;
            var scroll = host.GetComponent<ScrollRect>();
            scroll.content = (RectTransform)NewObject("Content", host.transform).transform;
            var listRect = (RectTransform)host;
            listRect.anchorMin = Vector2.zero; listRect.anchorMax = Vector2.up;
            listRect.offsetMin = Vector2.zero; listRect.offsetMax = new Vector2(400, -90);
            ui.LiveSelectPannel = NewObject("Surface", null, typeof(Image)); // Selector surface template.
            ui.UmaContainerLivePrefab = Row(null).gameObject; // CloneTile source for the sidebar rows.
            host.gameObject.SetActive(false); // Keep Populate from waiting on live viewer data.
            var panel = host.gameObject.AddComponent<GachaReplayPanel>();
            panel.Initialize(ui);
            host.gameObject.SetActive(true);
            var character = Character();
            var entries = new[]
            {
                Entry(108901, character, "Grand synthetic title"),
                Entry(108902, character, "Summer synthetic title"),
                Entry(109001, new CharaEntry { Id = 1090, Name = "Another character" }, "Other title")
            };
            Set(panel, "catalog", entries);
            Set(panel, "groups", GachaReplayCatalog.GroupByCharacter(entries));
            Set(panel, "catalogPopulated", true);
            Set(panel, "catalogLoading", false);
            Set(panel, "selected", entries[0]);
            Call(panel, "BuildSidebarRows");
            var search = (InputField)Field(panel, "cardSearch");
            var pickerCharContent = (RectTransform)Field(panel, "pickerCharContent");
            search.text = "grand";
            var rows = pickerCharContent.GetComponentsInChildren<UmaUIContainer>(true).ToArray();
            Assert.That(rows.Count(t => t.gameObject.activeSelf), Is.EqualTo(1), "Only the matching character row stays visible.");
            Assert.That(((Text)Field(panel, "summary")).text, Does.Contain("1/2 characters"));
            Assert.That(((Button)Field(panel, "modalPlay")).interactable, Is.True, "Picker filtering never clears the modal selection.");
            search.SetTextWithoutNotify("absent");
            Call(panel, "ApplySearch");
            Assert.That(rows.Any(t => t.gameObject.activeSelf), Is.False);
            Assert.That(Field(panel, "selected"), Is.SameAs(entries[0]), "Filtering is browsing, not selection.");
            Assert.That(GachaReplaySession.Active, Is.Null);
            search.SetTextWithoutNotify("");
            Call(panel, "ApplySearch");
            Assert.That(rows.Count(t => t.gameObject.activeSelf), Is.EqualTo(2), "One row per character group.");
            search.SetTextWithoutNotify("108902");
            Call(panel, "ApplySearch");
            Assert.That(rows.Count(t => t.gameObject.activeSelf), Is.EqualTo(1));
            Assert.That(Field(panel, "selected"), Is.SameAs(entries[0]), "Picker filtering never edits the modal selection.");
        }

        static CharaEntry Character() => new CharaEntry { Id = 1089, Name = "Synthetic master", EnName = "Synthetic English" };
        static GachaReplayEntry Entry(int card, CharaEntry character, string title, params string[] errors)
            => (GachaReplayEntry)Activator.CreateInstance(typeof(GachaReplayEntry), BindingFlags.Instance | BindingFlags.NonPublic,
                null, new object[] { card, character.Id, 3, card, character, null, "Synthetic card", null, null, null,
                    Array.Empty<UmaDatabaseEntry>(), errors, title }, null);
        UmaUIContainer Row(Transform parent)
        {
            var row = NewObject("Synthetic row", parent, typeof(Image), typeof(Button), typeof(UmaUIContainer)).GetComponent<UmaUIContainer>();
            row.Image = row.GetComponent<Image>();
            row.Button = row.GetComponent<Button>();
            row.Text = Label("Label", row.transform);
            return row;
        }
        Text Label(string name, Transform parent)
        {
            var text = NewObject(name, parent, typeof(Text)).GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return text;
        }
        GameObject NewObject(string name, Transform parent = null, params Type[] components)
        {
            var go = new GameObject(name, new[] { typeof(RectTransform) }.Concat(components).ToArray());
            objects.Add(go);
            if (parent) go.transform.SetParent(parent, false);
            return go;
        }
        static object Field(object target, string name)
            => target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);
        static void Set(object target, string name, object value)
            => target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        static void Call(object target, string name)
            => target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)?.Invoke(target, null);
    }
}
