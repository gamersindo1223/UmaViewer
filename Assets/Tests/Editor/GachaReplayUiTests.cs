using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Synthetic UI/data only. PlayerLoop cases explicitly enter Play to exercise real UGUI activation;
    // no databases, asset bundles or persisted scene/prefab changes are required.
    public class GachaReplayUiTests
    {
        readonly List<Object> objects = new List<Object>();
        GachaReplaySession previousSession;
        UmaViewerUI previousUi;

        [SetUp]
        public void SetUp()
        {
            previousSession = GachaReplaySession.Active;
            previousUi = UmaViewerUI.Instance;
            SetActive(null);
        }
        [TearDown]
        public void TearDown()
        {
            try
            {
                for (int i = objects.Count - 1; i >= 0; i--)
                    if (objects[i]) Object.DestroyImmediate(objects[i]);
            }
            finally { objects.Clear(); SetActive(previousSession); UmaViewerUI.Instance = previousUi; }
        }

        [TestCase("108902")]
        [TestCase("Card 108902")]
        [TestCase(" Alternate title ")]
        public void BrowsingQueryNeverRetainsHiddenCardOrStartsPlayback(string query)
        {
            var hidden = Entry(108901, 108901, "Original title");
            var match = Entry(108902, 108930, "Alternate title");
            var lineup = new GachaReplayLineup();
            var selected = GachaReplayPanel.SelectVisible(new[] { hidden, match }, query, hidden);
            Assert.That(selected, Is.SameAs(match));
            Assert.That(GachaReplayPanel.Matches(hidden, query), Is.False);
            Assert.That(GachaReplayPanel.Matches(selected, query), Is.True);
            Assert.That(GachaReplaySession.Active, Is.Null, "Browsing is not Play.");
            Assert.That(lineup.FilledCount, Is.Zero, "Browsing does not populate the explicit lineup.");
        }

        [Test]
        public void UnmatchedQueryClearsSelectionAndVisibleUnavailableCardRemainsBrowsable()
        {
            var hidden = Entry(108901, 108901, "Original");
            var unavailable = Entry(108902, 108930, "Alternate", "Synthetic absent asset");
            Assert.That(GachaReplayPanel.SelectVisible(new[] { hidden, unavailable }, "no such card", hidden), Is.Null);
            Assert.That(GachaReplayPanel.SelectVisible(new[] { hidden, unavailable }, "108902", hidden), Is.SameAs(unavailable));
            Assert.That(unavailable.IsAvailable, Is.False);
            Assert.That(GachaReplayPanel.SelectVisible(new[] { hidden, unavailable }, "", unavailable), Is.SameAs(unavailable));
        }

        [TestCase("108901_0_00", 108901, true)]
        [TestCase("108930_0_00", 108930, true)]
        [TestCase("108930_0_00", 108901, false)]
        [TestCase("108901_0_00", 1089, false)]
        [TestCase("1108901_0_00", 108901, false)]
        [TestCase("0108901_0_00", 108901, true)]
        [TestCase("108901", 108901, true)]
        [TestCase("dress_108901_0_00", 108901, false)]
        [TestCase(" 108901_0_00", 108901, false)]
        [TestCase("+108901_0_00", 108901, false)]
        [TestCase("108901x_0_00", 108901, false)]
        [TestCase("_108901", 108901, false)]
        [TestCase("999999999999999_0_00", 108901, false)]
        [TestCase(null, 108901, false)]
        public void CostumeIdentityUsesExactNumericDressPrefix(string id, int dressId, bool expected)
            => Assert.That(GachaReplayPanel.CostumeMatchesDress(id, dressId), Is.EqualTo(expected));

        [Test]
        public void CachedIconsRebindWhenDataArrivesUsingDressNotCardIdentity()
        {
            var entry = Entry(108902, 108930, "Alternate");
            var costumes = new List<CostumeEntry>();
            var fallback = Sprite();
            var wrongCardIcon = Sprite();
            var outfitIcon = Sprite();
            Assert.That(GachaReplayPanel.ResolveOutfitIcon(entry, null, fallback), Is.SameAs(fallback));
            Assert.That(GachaReplayPanel.ResolveOutfitIcon(entry, costumes, fallback), Is.SameAs(fallback));
            costumes.Add(new CostumeEntry { Id = "108902_0_00", Icon = wrongCardIcon });
            var costume = new CostumeEntry { Id = "108930_0_00" };
            costumes.Add(costume);
            Assert.That(GachaReplayPanel.ResolveOutfitIcon(entry, costumes, fallback), Is.SameAs(fallback));
            costume.Icon = outfitIcon;
            Assert.That(GachaReplayPanel.ResolveOutfitIcon(entry, costumes, fallback), Is.SameAs(outfitIcon));
        }

        [TestCase(true, true)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(false, false)]
        public void VisibilityLeaseRestoresExactPriorStatesAndNeverTouchesOtherRoots(bool uiActive, bool toggleActive)
        {
            var canvas = NewObject("Canvas");
            var root = NewObject("UI", canvas.transform);
            var toggle = NewObject("Hide UI α", canvas.transform);
            var panel = NewObject("Inactive panel", root.transform);
            panel.SetActive(false);
            var hud = NewObject("Independent HUD", canvas.transform);
            var overlay = NewObject("Native nameplate", canvas.transform);
            var events = NewObject("EventSystem").AddComponent<EventSystem>();
            var group = root.AddComponent<CanvasGroup>();
            group.alpha = 0.37f; group.interactable = false; group.blocksRaycasts = true;
            root.SetActive(uiActive); toggle.SetActive(toggleActive);
            var lease = new GachaUiVisibilityLease(canvas.transform);
            Assert.That(root.activeSelf, Is.False);
            Assert.That(toggle.activeSelf, Is.False);
            Assert.That(canvas.activeSelf && hud.activeInHierarchy && overlay.activeInHierarchy && events.enabled, Is.True);
            Assert.That(lease.IsHeld, Is.True);
            lease.Dispose(); lease.Dispose();
            Assert.That(lease.IsHeld, Is.False);
            Assert.That(root.activeSelf, Is.EqualTo(uiActive));
            Assert.That(toggle.activeSelf, Is.EqualTo(toggleActive));
            Assert.That(panel.activeSelf, Is.False);
            Assert.That(group.alpha, Is.EqualTo(0.37f));
            Assert.That(group.interactable, Is.False);
            Assert.That(group.blocksRaycasts, Is.True);
        }

        [Test]
        public void VisibilityReturnRestoresSelectedControlAndScrollWithoutRebuildingContent()
        {
            var canvas = NewObject("Canvas");
            var root = NewObject("UI", canvas.transform);
            var control = NewObject("Selected outfit button", root.transform, typeof(Image), typeof(Button));
            var scroll = NewObject("Outfits", root.transform, typeof(ScrollRect)).GetComponent<ScrollRect>();
            scroll.content = (RectTransform)NewObject("Existing content", scroll.transform).transform;
            var content = scroll.content;
            content.anchoredPosition = new Vector2(0, 148);
            var previousEvents = EventSystem.current;
            var events = NewObject("Synthetic focus EventSystem").AddComponent<EventSystem>();
            var enable = typeof(EventSystem).GetMethod("OnEnable", BindingFlags.Instance | BindingFlags.NonPublic);
            var disable = typeof(EventSystem).GetMethod("OnDisable", BindingFlags.Instance | BindingFlags.NonPublic);
            try
            {
                // EventSystem is not ExecuteAlways: this synchronous EditMode fixture must run
                // its real registration lifecycle before assigning current. UGUI's current setter
                // only reorders registered systems; it neither registers an instance nor accepts
                // null. Normalize first so an already-enabled fixture cannot register twice.
                disable.Invoke(events, null);
                enable.Invoke(events, null);
                EventSystem.current = events;
                Assert.That(EventSystem.current, Is.SameAs(events), "The lease must capture this registered fixture.");
                events.SetSelectedGameObject(control);
                Assert.That(events.currentSelectedGameObject, Is.SameAs(control), "Establish real selection before hiding UI.");
                var lease = new GachaUiVisibilityLease(canvas.transform);
                events.SetSelectedGameObject(null);
                content.anchoredPosition = Vector2.zero;
                lease.Dispose();
                Assert.That(events.currentSelectedGameObject, Is.SameAs(control));
                Assert.That(scroll.content, Is.SameAs(content));
                Assert.That(content.anchoredPosition, Is.EqualTo(new Vector2(0, 148)));
                Assert.That(events.enabled, Is.True);
            }
            finally
            {
                events.SetSelectedGameObject(null);
                disable.Invoke(events, null);
                // Unregistering restores a null current naturally when there was no predecessor.
                if (previousEvents) EventSystem.current = previousEvents;
            }
        }

        [Test]
        public void IndependentHudSeekAndSpeedRemainUsableWhileViewerIsHidden()
        {
            var ui = HudOwner(out _, out var root, out _);
            var hud = Own(GachaReplayHud.Create(ui, (_, stop) => { }).gameObject).GetComponent<GachaReplayHud>();
            var session = NewObject("Panel transport session").AddComponent<GachaReplaySession>();
            typeof(GachaReplaySession).GetProperty(nameof(GachaReplaySession.Duration)).GetSetMethod(true).Invoke(session, new object[] { 12f });
            SetActive(session);
            Assert.That(hud.TryBind(session), Is.True);
            var seek = hud.GetComponentsInChildren<Slider>().Single(s => s.name == "Seek");
            var speed = hud.GetComponentsInChildren<Slider>().Single(s => s.name == "Playback speed");
            Assert.That(root.activeSelf, Is.False);
            Assert.That(seek.interactable && speed.interactable, Is.True);
            Assert.That(seek.maxValue, Is.EqualTo(session.Duration));
            seek.value = 4.5f;
            Assert.That(session.TimeSeconds, Is.EqualTo(4.5f));
            Assert.That(session.IsPaused, Is.True);
            speed.value = 1.5f;
            Assert.That(session.Speed, Is.EqualTo(1.5f));
            typeof(GachaReplayHud).GetMethod("Refresh", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(hud, null);
            Assert.That(session.TimeSeconds, Is.EqualTo(4.5f), "Slider readback must not seek again.");
            Assert.That(session.Speed, Is.EqualTo(1.5f));
            hud.ReturnToViewer(false);
            Assert.That(root.activeSelf, Is.True);
        }

        [Test]
        public void HudBindsOnlyCommittedSessionAndFailedReplacementKeepsLease()
        {
            var ui = HudOwner(out var canvas, out var root, out var toggle);
            GachaReplaySession returned = null;
            var hud = Own(GachaReplayHud.Create(ui, (session, stop) => returned = session).gameObject).GetComponent<GachaReplayHud>();
            var rejected = NewObject("Uncommitted candidate").AddComponent<GachaReplaySession>();
            Assert.That(hud.TryBind(rejected), Is.False);
            Assert.That(root.activeSelf && toggle.activeSelf, Is.True);
            var committed = NewObject("Panel session").AddComponent<GachaReplaySession>();
            SetActive(committed);
            Assert.That(hud.TryBind(committed), Is.True);
            Assert.That(hud.transform.parent, Is.SameAs(canvas.transform));
            Assert.That(hud.gameObject.activeInHierarchy, Is.True, "Update lives outside hidden UI.");
            Assert.That(root.activeSelf || toggle.activeSelf, Is.False);
            hud.SetReplacementPending(true);
            Assert.That(hud.TryBind(rejected), Is.False);
            hud.SetReplacementPending(false);
            Assert.That(hud.Session, Is.SameAs(committed));
            Assert.That(root.activeSelf || toggle.activeSelf, Is.False);
            hud.ReturnToViewer(false);
            Assert.That(returned, Is.SameAs(committed));
            Assert.That(root.activeSelf && toggle.activeSelf, Is.True);
            hud.ReturnToViewer(false);
            Assert.That(root.activeSelf && toggle.activeSelf, Is.True, "Restoration is idempotent.");
        }

        [Test]
        public void IdleHudDoesNotAdoptRecorderAndSuccessfulReplacementKeepsOriginalSnapshot()
        {
            var ui = HudOwner(out _, out var root, out var toggle);
            toggle.SetActive(false);
            var hud = Own(GachaReplayHud.Create(ui, (_, stop) => { }).gameObject).GetComponent<GachaReplayHud>();
            var recorder = NewObject("Recorder session").AddComponent<GachaReplaySession>();
            SetActive(recorder);
            typeof(GachaReplayHud).GetMethod("Update", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(hud, null);
            Assert.That(hud.Session, Is.Null);
            Assert.That(root.activeSelf, Is.True);
            Assert.That(recorder.IsReleased, Is.False);
            var first = NewObject("First panel session").AddComponent<GachaReplaySession>();
            SetActive(first);
            Assert.That(hud.TryBind(first), Is.True);
            hud.SetReplacementPending(true);
            first.Stop();
            var second = NewObject("Replacement panel session").AddComponent<GachaReplaySession>();
            SetActive(second);
            Assert.That(hud.TryBind(second), Is.True);
            hud.ReturnToViewer(false);
            Assert.That(root.activeSelf, Is.True, "Replacement must not capture the already-hidden UI as its baseline.");
            Assert.That(toggle.activeSelf, Is.False);
            Assert.That(recorder.IsReleased, Is.False, "A HUD must not stop a recorder it never owned.");
        }

        [Test]
        public void ExternalReleaseClearsHudInsteadOfKeepingStaleTransport()
        {
            var ui = HudOwner(out _, out var root, out var toggle);
            bool returned = false;
            var hud = Own(GachaReplayHud.Create(ui, (_, stop) => returned = true).gameObject).GetComponent<GachaReplayHud>();
            var session = NewObject("Panel session").AddComponent<GachaReplaySession>();
            SetActive(session);
            Assert.That(hud.TryBind(session), Is.True);
            session.Stop();
            Assert.That(session.IsReleased, Is.True);
            Assert.That(GachaReplayHud.CanBind(session), Is.False);
            typeof(GachaReplayHud).GetMethod("Update", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(hud, null);
            Assert.That(returned, Is.True);
            Assert.That(hud.Session, Is.Null);
            Assert.That(root.activeSelf && toggle.activeSelf, Is.True);
        }

        [TestCase(false, false, false)]
        [TestCase(false, true, false)]
        [TestCase(true, true, false)]
        [TestCase(true, false, true)]
        public void CompletionWaitsForPendingAudio(bool complete, bool pending, bool expected)
            => Assert.That(GachaReplayHud.ShouldReturn(complete, pending), Is.EqualTo(expected));

        [Test]
        public void CompletionCutShowsEveryResultInDrawOrderUntilContinue()
        {
            GachaReplaySession returned = null;
            var ui = HudOwner(out _, out var root, out _);
            var hud = Own(GachaReplayHud.Create(ui, (session, stop) => returned = session).gameObject).GetComponent<GachaReplayHud>();
            var entries = Enumerable.Range(0, 10).Select(i => Entry(200001 + i, 108901, "Result title " + i)).ToArray();
            var session = NewObject("Ten-result completion").AddComponent<GachaReplaySession>();
            SetProperty(session, nameof(GachaReplaySession.Request), GachaPreviewRequest.Ten(entries, false));
            SetProperty(session, nameof(GachaReplaySession.CurrentCutName),
                "cutt/cutin/skill/gac_chr_result_001/gac_chr_result_001");
            SetActive(session);
            Assert.That(hud.TryBind(session), Is.True);
            Invoke(hud, "Update");
            var results = (GachaResultOverlay)Field(hud, "results");
            Assert.That(results.IsVisible, Is.True);
            Assert.That(results.ResultCount, Is.EqualTo(10));
            Assert.That(results.TileLabels[0], Does.Contain("1. "));
            Assert.That(results.TileLabels[0], Does.Contain("Result title 0"));
            Assert.That(results.TileLabels[0], Does.Contain("Card 200001"));
            Assert.That(results.TileLabels[9], Does.Contain("10. "));
            Assert.That(results.TileLabels[9], Does.Contain("Result title 9"));
            Assert.That(returned, Is.Null, "The native result panel must precede selector return.");
            Assert.That(root.activeSelf, Is.False);
            results.ContinueButton.onClick.Invoke();
            Assert.That(returned, Is.SameAs(session));
            Assert.That(results.IsVisible, Is.False);
            Assert.That(root.activeSelf, Is.True);
        }

        [Test]
        public void TerminalCompletionWithResultsWaitsForContinueButWithoutResultsStillReturns()
        {
            GachaReplaySession returned = null;
            var ui = HudOwner(out _, out var root, out _);
            var hud = Own(GachaReplayHud.Create(ui, (session, stop) => returned = session).gameObject).GetComponent<GachaReplayHud>();
            var session = NewObject("Single terminal result").AddComponent<GachaReplaySession>();
            SetProperty(session, nameof(GachaReplaySession.Request), GachaPreviewRequest.Single(Entry(200011, 108901, "Single title"), false));
            SetProperty(session, nameof(GachaReplaySession.IsComplete), true);
            SetActive(session);
            Assert.That(hud.TryBind(session), Is.True);
            Invoke(hud, "Update");
            var results = (GachaResultOverlay)Field(hud, "results");
            Assert.That(results.IsVisible, Is.True);
            Assert.That(results.ResultCount, Is.EqualTo(1));
            Assert.That(results.TileLabels.Single(), Does.Contain("Single title"));
            Assert.That(returned, Is.Null);
            hud.ReturnToViewer(false);

            var noResults = NewObject("Completion without result request").AddComponent<GachaReplaySession>();
            SetProperty(noResults, nameof(GachaReplaySession.IsComplete), true);
            SetActive(noResults);
            Assert.That(hud.TryBind(noResults), Is.True);
            Invoke(hud, "Update");
            Assert.That(results.IsVisible, Is.False);
            Assert.That(returned, Is.SameAs(noResults));
            Assert.That(root.activeSelf, Is.True);
        }

        [TestCase(1920, 10, 5)]
        [TestCase(540, 10, 2)]
        [TestCase(1920, 1, 1)]
        [TestCase(540, 1, 1)]
        public void ResultGridUsesSingleAndResponsiveMultiColumns(float width, int count, int expected)
            => Assert.That(GachaResultOverlay.ColumnsForWidth(width, count), Is.EqualTo(expected));

        [UnityTest]
        public IEnumerator ReleasedPlaybackErrorSurvivesHudReturnAndPanelRefresh()
        {
            // The real panel return uses deferred Destroy; exercise it in Play, not an Edit-only mock.
            yield return new EnterPlayMode();
            var ui = HudOwner(out _, out var root, out _);
            var panelObject = NewObject("Gacha List", root.transform);
            panelObject.SetActive(false); // Do not start catalog population.
            var panel = panelObject.AddComponent<GachaReplayPanel>();
            panel.Initialize(ui);
            var hud = (GachaReplayHud)Field(panel, "hud");
            var session = NewObject("Failing owned replay").AddComponent<GachaReplaySession>();
            SetField(panel, "ownedSession", session);
            SetActive(session);
            Assert.That(hud.TryBind(session), Is.True);
            typeof(GachaReplaySession).GetProperty(nameof(GachaReplaySession.Error)).GetSetMethod(true)
                .Invoke(session, new object[] { "Synthetic playback failure" });
            session.Stop();
            Invoke(hud, "Update");
            Assert.That(hud.Session, Is.Null);
            Assert.That(Field(panel, "ownedSession"), Is.Null);
            Invoke(panel, "RefreshSession");
            var status = (Text)Field(panel, "summary");
            Assert.That(status.text, Is.EqualTo("Replay error: Synthetic playback failure"));
            Assert.That(root.activeSelf, Is.True);
            Invoke(panel, "RefreshSession");
            Assert.That(status.text, Is.EqualTo("Replay error: Synthetic playback failure"));
        }

        [Test]
        public void TerminalPendingAudioKeepsResumeUsableAndReportsPaused()
        {
            var ui = HudOwner(out _, out _, out _);
            var hud = Own(GachaReplayHud.Create(ui, (_, stop) => { }).gameObject).GetComponent<GachaReplayHud>();
            var session = NewObject("Terminal paused replay").AddComponent<GachaReplaySession>();
            using var audio = new GachaAudioTrack(session.transform, new Dictionary<string, UmaDatabaseEntry>(), _ => { });
            var active = (IList)Field(audio, "active");
            // UI-only pending handle: no evaluation/PCM/files are needed to test the HUD gate.
            active.Add(Activator.CreateInstance(typeof(GachaAudioTrack).GetNestedType("Playback", BindingFlags.NonPublic), true));
            SetField(session, "_audio", audio);
            SetField(session, "_paused", true);
            typeof(GachaReplaySession).GetProperty(nameof(GachaReplaySession.IsComplete)).GetSetMethod(true)
                .Invoke(session, new object[] { true });
            SetActive(session);
            Assert.That(hud.TryBind(session), Is.True);
            var pause = hud.transform.Find("Transport/Buttons/Pause").GetComponent<Button>();
            Assert.That(pause.interactable, Is.True);
            Assert.That(pause.GetComponentInChildren<Text>().text, Is.EqualTo("Resume"));
            Assert.That(hud.transform.Find("Transport/Status").GetComponent<Text>().text, Is.EqualTo("Paused"));
            hud.ReturnToViewer(false);
            SetField(session, "_audio", null);
            active.Clear();
        }

        [TestCase(1920, 1080, false)]
        [TestCase(960, 540, false)]
        [TestCase(540, 960, true)]
        [TestCase(1280, 800, false)]
        public void HudPortraitLayoutIsLocalAndLandscapeGeometryIsPreserved(float width, float height, bool portrait)
        {
            var ui = HudOwner(out _, out _, out _);
            var hud = Own(GachaReplayHud.Create(ui, (_, stop) => { }).gameObject).GetComponent<GachaReplayHud>();
            var rect = (RectTransform)hud.transform;
            rect.anchorMin = rect.anchorMax = Vector2.zero;
            var scaler = ui.canvasScaler;
            var reference = scaler.referenceResolution;
            var mode = scaler.uiScaleMode;
            float match = scaler.matchWidthOrHeight;
            rect.sizeDelta = new Vector2(width, height);
            Invoke(hud, "UpdateLayout");
            var bar = (RectTransform)hud.transform.Find("Transport");
            var buttons = (RectTransform)bar.Find("Buttons");
            Assert.That(bar.rect.width * bar.localScale.x, Is.EqualTo(width).Within(0.001f));
            Assert.That(bar.rect.height, Is.EqualTo(portrait ? 172 : 100));
            Assert.That(buttons.anchorMax.x, Is.EqualTo(portrait ? 1 : 0.56f));
            if (portrait)
            {
                Assert.That(bar.rect.width, Is.EqualTo(540).Within(0.001f));
                // Actual width-fit logical portrait canvas must produce the same HUD design.
                rect.sizeDelta = new Vector2(1920, 1920 * height / width);
                Invoke(hud, "UpdateLayout");
                Assert.That(bar.rect.width, Is.EqualTo(540).Within(0.001f));
                Assert.That(bar.localScale.x, Is.EqualTo(1920f / 540).Within(0.001f));
            }
            rect.sizeDelta = new Vector2(1920, 1080);
            Invoke(hud, "UpdateLayout");
            Assert.That(bar.localScale, Is.EqualTo(Vector3.one));
            Assert.That(bar.sizeDelta, Is.EqualTo(new Vector2(0, 100)));
            Assert.That(buttons.offsetMin, Is.EqualTo(new Vector2(12, 4)));
            Assert.That(buttons.offsetMax, Is.EqualTo(new Vector2(-4, -8)));
            Assert.That(scaler.referenceResolution, Is.EqualTo(reference));
            Assert.That(scaler.uiScaleMode, Is.EqualTo(mode));
            Assert.That(scaler.matchWidthOrHeight, Is.EqualTo(match));
        }

        [Test]
        public void SidebarShowsOneAndTenPullModesAndOpensLiveSelectStyleModalWithSlotBySlotPicker()
        {
            var ui = HudOwner(out var canvas, out _, out _);
            var host = NewObject("Gacha List", canvas.transform, typeof(ScrollRect)).transform;
            var scroll = host.GetComponent<ScrollRect>();
            scroll.content = (RectTransform)NewObject("Content", host.transform).transform;
            var listRect = (RectTransform)host;
            listRect.anchorMin = Vector2.zero; listRect.anchorMax = Vector2.up;
            listRect.offsetMin = Vector2.zero; listRect.offsetMax = new Vector2(400, -90);
            var panel = host.gameObject.AddComponent<GachaReplayPanel>();
            panel.Initialize(ui);
            Assert.That(scroll.content, Is.SameAs(scroll.content), "The scene scroll is adopted, not rebuilt.");
            var search = (InputField)Field(panel, "cardSearch");
            Assert.That(search, Is.Not.Null);
            Assert.That(((RectTransform)host).offsetMax.y, Is.EqualTo(-116).Within(0.001f),
                "Status row (26) docks above Gacha List and shrinks it.");

            // Sidebar shows exactly two mode entries: 1-Pull Summon and 10-Pull Summon.
            var modeRows = scroll.content.GetComponentsInChildren<UmaUIContainer>(true).ToArray();
            Assert.That(modeRows.Length, Is.EqualTo(2));
            Assert.That(modeRows[0].Name, Does.Contain("1-Pull"));
            Assert.That(modeRows[1].Name, Does.Contain("10-Pull"));

            var entries = new[] { Entry(108901, 108901, "First"), Entry(108902, 108930, "Second") };
            SetField(panel, "catalog", entries);
            SetField(panel, "groups", GachaReplayCatalog.GroupByCharacter(entries));
            SetField(panel, "catalogPopulated", true);
            Call(panel, "BuildSidebarRows");

            // Clicking 10-Pull opens the modal with 10 visible slots and the left-docked character/card picker.
            modeRows[1].Button.onClick.Invoke();
            var modal = canvas.transform.Find("Gacha select");
            var picker = canvas.transform.Find("Gacha character picker");
            Assert.That(modal, Is.Not.Null);
            Assert.That(picker, Is.Not.Null);
            Assert.That(modal.gameObject.activeSelf, Is.True);
            Assert.That(picker.gameObject.activeSelf, Is.True);
            Assert.That(Field(panel, "tenMode"), Is.True);
            var slotsHost = modal.Find("Slots");
            int activeTenSlots = 0;
            for (int i = 0; i < slotsHost.childCount; i++)
                if (slotsHost.GetChild(i).gameObject.activeSelf) activeTenSlots++;
            Assert.That(activeTenSlots, Is.EqualTo(10));

            // Picking cards 1-by-1 in the picker fills slot 0 then advances activeSlot to 1.
            var outfitContent = (RectTransform)Field(panel, "pickerOutfitContent");
            var outfitButtons = outfitContent.GetComponentsInChildren<UmaUIContainer>(true);
            Assert.That(outfitButtons.Length, Is.EqualTo(2));
            Assert.That(Field(panel, "activeSlot"), Is.EqualTo(0));
            outfitButtons[0].Button.onClick.Invoke();
            Assert.That(Field(panel, "activeSlot"), Is.EqualTo(1));

            // Switching to 1-Pull shows only 1 active slot.
            modeRows[0].Button.onClick.Invoke();
            Assert.That(Field(panel, "tenMode"), Is.False);
            int activeSingleSlots = 0;
            for (int i = 0; i < slotsHost.childCount; i++)
                if (slotsHost.GetChild(i).gameObject.activeSelf) activeSingleSlots++;
            Assert.That(activeSingleSlots, Is.EqualTo(1));

            modal.Find("Close").GetComponent<Button>().onClick.Invoke();
            Assert.That(modal.gameObject.activeSelf, Is.False);
            Assert.That(picker.gameObject.activeSelf, Is.False);
        }

        [UnityTest]
        public IEnumerator PlayerLoopRestoresCaretAfterActivationAndCancelsInterruptedRestore()
        {
            yield return new EnterPlayMode();
            // The standard test runner owns scene isolation; never load the viewer scene here.
            // Its EventSystem may already be active. Suspend it before adding our focus owner,
            // then restore the exact enabled/selection/current snapshots even if an assertion fails.
            var eventsBefore = EventSystem.current;
            var eventSystemsBefore = Object.FindObjectsOfType<EventSystem>(true)
                .Where(system => system.isActiveAndEnabled)
                .Select(system => (system, enabled: system.enabled, selected: system.currentSelectedGameObject)).ToArray();
            GameObject canvas = null;
            EventSystem events = null;
            GachaUiVisibilityLease lease = null;
            try
            {
                foreach (var saved in eventSystemsBefore) saved.system.enabled = false;
                canvas = NewObject("Focus fixture canvas", null, typeof(Canvas));
                var root = NewObject("UI", canvas.transform);
                var input = NewObject("Search", root.transform, typeof(Image), typeof(InputField)).GetComponent<InputField>();
                var label = NewObject("Text", input.transform, typeof(Text)).GetComponent<Text>();
                label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                input.textComponent = label;
                input.text = "Synthetic search selection";
                events = NewObject("Focus fixture EventSystem").AddComponent<EventSystem>();
                EventSystem.current = events;
                var other = NewObject("Other control", root.transform, typeof(Button));
                Assert.That(Object.FindObjectsOfType<EventSystem>(true).Count(system => system.isActiveAndEnabled), Is.EqualTo(1));
                Assert.That(EventSystem.current, Is.SameAs(events));
                events.SetSelectedGameObject(input.gameObject);
                input.ActivateInputField();
                foreach (var wait in PlayerFrames(2)) yield return wait;
                Assert.That(input.isFocused, Is.True);
                input.selectionAnchorPosition = 3; input.selectionFocusPosition = 9;
                lease = new GachaUiVisibilityLease(canvas.transform);
                Assert.That(input.isFocused, Is.False);
                lease.Dispose();
                foreach (var wait in PlayerFrames(2)) yield return wait;
                Assert.That(input.isFocused, Is.True);
                Assert.That(input.selectionAnchorPosition, Is.EqualTo(3));
                Assert.That(input.selectionFocusPosition, Is.EqualTo(9));
                var restore = input.GetComponent<GachaUiFocusRestore>();
                Assert.That(restore, Is.Not.Null);
                Assert.That(restore.enabled, Is.False, "One-shot restoration must retire after activation.");
                input.selectionAnchorPosition = input.selectionFocusPosition = 5;
                foreach (var wait in PlayerFrames(2)) yield return wait;
                Assert.That(input.selectionAnchorPosition, Is.EqualTo(5), "No lingering callback may overwrite later edits.");
                lease = new GachaUiVisibilityLease(canvas.transform);
                lease.Dispose();
                input.gameObject.SetActive(false);
                events.SetSelectedGameObject(other);
                foreach (var wait in PlayerFrames(2)) yield return wait;
                Assert.That(restore.enabled, Is.False);
                Assert.That(events.currentSelectedGameObject, Is.SameAs(other));
            }
            finally
            {
                try { lease?.Dispose(); }
                finally
                {
                    try
                    {
                        if (events) { events.SetSelectedGameObject(null); events.enabled = false; }
                        if (canvas) Object.DestroyImmediate(canvas);
                        if (events) Object.DestroyImmediate(events.gameObject);
                    }
                    finally
                    {
                        foreach (var saved in eventSystemsBefore)
                            if (saved.system)
                            {
                                saved.system.enabled = saved.enabled;
                                saved.system.SetSelectedGameObject(saved.selected && saved.selected.activeInHierarchy ? saved.selected : null);
                            }
                        if (eventsBefore) EventSystem.current = eventsBefore;
                    }
                }
            }
            // Observe cleanup in actual player frames before UnityTearDown exits Play.
            foreach (var wait in PlayerFrames(2)) yield return wait;
            Assert.That(canvas == null && events == null, Is.True);
            Assert.That(EventSystem.current, Is.SameAs(eventsBefore));
            foreach (var saved in eventSystemsBefore)
                if (saved.system) Assert.That(saved.system.enabled, Is.EqualTo(saved.enabled));
        }

        static IEnumerable<object> PlayerFrames(int count)
        {
            int before = Time.frameCount;
            double deadline = UnityEditor.EditorApplication.timeSinceStartup + 10;
            while (Time.frameCount - before < count)
            {
                Assert.That(Application.isPlaying && !UnityEditor.EditorApplication.isPaused, Is.True);
                Assert.That(UnityEditor.EditorApplication.timeSinceStartup, Is.LessThan(deadline), "PlayerLoop failed to advance.");
                yield return null;
            }
        }

        [UnityTearDown]
        public IEnumerator LeavePlayMode()
        {
            if (Application.isPlaying) yield return new ExitPlayMode();
        }

        static object Field(object target, string name)
            => target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);
        static void SetField(object target, string name, object value)
            => target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        static void SetProperty(object target, string name, object value)
            => target.GetType().GetProperty(name).GetSetMethod(true).Invoke(target, new[] { value });
        static void Invoke(object target, string name)
            => target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)?.Invoke(target, null);
        static void Call(object target, string name)
            => target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                ?.Invoke(target, null);

        UmaViewerUI HudOwner(out GameObject canvas, out GameObject root, out GameObject toggle)
        {
            var owner = NewObject("Synthetic owner");
            owner.SetActive(false); // Do not run UmaViewerUI.Start or initialize a real viewer.
            var ui = owner.AddComponent<UmaViewerUI>();
            canvas = NewObject("Canvas", null, typeof(Canvas), typeof(CanvasScaler));
            ui.canvasScaler = canvas.GetComponent<CanvasScaler>();
            root = NewObject("UI", canvas.transform);
            toggle = NewObject("Hide UI α", canvas.transform);
            ui.LiveSelectPannel = NewObject("Selector surface", null, typeof(Image));
            ui.LiveSelectPannel.GetComponent<Image>().type = Image.Type.Sliced;
            var prefab = NewObject("Synthetic live card", null, typeof(Image), typeof(Button), typeof(UmaUIContainer));
            ui.UmaContainerLivePrefab = prefab;
            var card = prefab.GetComponent<UmaUIContainer>();
            card.Image = prefab.GetComponent<Image>();
            card.Button = prefab.GetComponent<Button>();
            card.Text = NewObject("Label", prefab.transform, typeof(Text)).GetComponent<Text>();
            card.Text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return ui;
        }
        static GachaReplayEntry Entry(int card, int dress, string title, params string[] errors)
            => (GachaReplayEntry)Activator.CreateInstance(typeof(GachaReplayEntry), BindingFlags.Instance | BindingFlags.NonPublic,
                null, new object[] { card, 1089, 3, dress, new CharaEntry { Id = 1089, Name = "Synthetic character" },
                    null, "Synthetic card", null, null, null, Array.Empty<UmaDatabaseEntry>(), errors, title }, null);
        Sprite Sprite()
        {
            var texture = Own(new Texture2D(2, 2));
            return Own(UnityEngine.Sprite.Create(texture, new Rect(0, 0, 2, 2), Vector2.zero));
        }
        GameObject NewObject(string name, Transform parent = null, params Type[] components)
        {
            var go = Own(new GameObject(name, new[] { typeof(RectTransform) }.Concat(components).ToArray()));
            if (parent) go.transform.SetParent(parent, false);
            return go;
        }
        T Own<T>(T value) where T : Object { objects.Add(value); return value; }
        static void SetActive(GachaReplaySession session)
            => typeof(GachaReplaySession).GetProperty(nameof(GachaReplaySession.Active)).GetSetMethod(true).Invoke(null, new object[] { session });
    }
}
