using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using UnityEngine.U2D;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public class UmaSceneControllerTests
    {
        static readonly BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.NonPublic;
        static readonly FieldInfo ProgressEvent = typeof(UmaAssetManager).GetField("OnLoadProgressChange", BindingFlags.Static | BindingFlags.NonPublic);
        readonly List<GameObject> objects = new List<GameObject>();
        UmaSceneController previous;
        object previousProgress;

        [SetUp]
        public void SetUp()
        {
            previous = UmaSceneController.instance;
            previousProgress = ProgressEvent.GetValue(null);
            UmaSceneController.instance = null;
            ProgressEvent.SetValue(null, null);
        }

        [TearDown]
        public void TearDown()
        {
            try { foreach (var go in objects) if (go) Object.DestroyImmediate(go); }
            finally
            {
                objects.Clear();
                UmaSceneController.instance = previous;
                ProgressEvent.SetValue(null, previousProgress);
            }
        }

        UmaSceneController Controller(string name)
        {
            var root = new GameObject(name); root.SetActive(false); objects.Add(root);
            var controller = root.AddComponent<UmaSceneController>();
            var panel = new GameObject("Bound progress", typeof(RectTransform)); panel.transform.SetParent(root.transform, false);
            var slider = new GameObject("Bound slider", typeof(RectTransform)); slider.transform.SetParent(panel.transform, false);
            var text = new GameObject("Bound text", typeof(RectTransform)); text.transform.SetParent(panel.transform, false);
            controller.LoadingProgressPanel = panel;
            controller.LoadingProgressSlider = slider.AddComponent<Slider>();
            var textField = typeof(UmaSceneController).GetField(nameof(UmaSceneController.LoadingProgressText));
            textField.SetValue(controller, text.AddComponent(textField.FieldType));
            return controller;
        }

        static void Invoke(UmaSceneController owner, string method)
            => typeof(UmaSceneController).GetMethod(method, InstanceFlags).Invoke(owner, null);
        static void Notify(int current, int total)
            => ((Action<int, int, string>)ProgressEvent.GetValue(null))?.Invoke(current, total, "Fixture");
        static Delegate[] Listeners() => ((Delegate)ProgressEvent.GetValue(null))?.GetInvocationList() ?? Array.Empty<Delegate>();

        [Test]
        public void RepeatedEnableRegistersOnceAndDisableReleasesOnlyItsOwnProgressListener()
        {
            var owner = Controller("Owner"); UmaSceneController.instance = owner;
            int otherCalls = 0;
            Action<int, int, string> other = (_, __, ___) => otherCalls++;
            UmaAssetManager.OnLoadProgressChange += other;
            Invoke(owner, "OnEnable"); Invoke(owner, "OnEnable");
            Assert.That(Listeners().Count(d => ReferenceEquals(d.Target, owner)), Is.EqualTo(1));
            Invoke(owner, "OnDisable");
            Assert.That(Listeners().Count(d => ReferenceEquals(d.Target, owner)), Is.Zero);
            Notify(1, 2); Assert.That(otherCalls, Is.EqualTo(1));
        }

        [Test]
        public void DestroyedProgressOwnerDoesNotSurviveInTheStaticDelegate()
        {
            var owner = Controller("Destroyed progress owner"); UmaSceneController.instance = owner;
            Invoke(owner, "OnEnable");
            // EditMode does not run MonoBehaviour lifecycle for an inactive test fixture.
            Invoke(owner, "OnDestroy");
            Object.DestroyImmediate(owner.gameObject);
            Assert.That(ReferenceEquals(UmaSceneController.instance, null), Is.True);
            Assert.That(Listeners(), Is.Empty);
            Assert.DoesNotThrow(() => Notify(1, 2));
        }

        [Test]
        public void RestoredHistoricalDeadDelegateRetiresItselfWithoutBlockingCurrentProgress()
        {
            var dead = Controller("Historical owner"); UmaSceneController.instance = dead;
            Action<int, int, string> saved = dead.LoadingProgressChange;
            Object.DestroyImmediate(dead.gameObject);
            var current = Controller("Current progress owner"); UmaSceneController.instance = current;
            current.gameObject.SetActive(true);
            // Reproduce the external no-domain-reload guard restoring an old multicast snapshot.
            ProgressEvent.SetValue(null, saved);
            Invoke(current, "OnEnable");
            Assert.DoesNotThrow(() => Notify(1, 4));
            Assert.That(current.LoadingProgressPanel.activeSelf, Is.True);
            Assert.That(current.LoadingProgressSlider.value, Is.EqualTo(.25f));
            var text = typeof(UmaSceneController).GetField(nameof(UmaSceneController.LoadingProgressText)).GetValue(current);
            Assert.That(text.GetType().GetProperty("text").GetValue(text), Is.EqualTo("Fixture(1/4)"));
            Assert.That(Listeners().Any(d => ReferenceEquals(d.Target, dead)), Is.False);
            Assert.That(Listeners().Count(d => ReferenceEquals(d.Target, current)), Is.EqualTo(1));
        }

        [Test]
        public void DestroyingDuplicateCannotClearTheRealOwnerOrItsListener()
        {
            var owner = Controller("Real owner"); UmaSceneController.instance = owner;
            Invoke(owner, "OnEnable");
            var duplicate = Controller("Duplicate");
            Invoke(duplicate, "OnEnable"); Invoke(duplicate, "OnDestroy");
            Assert.That(UmaSceneController.instance, Is.SameAs(owner));
            Assert.That(Listeners().Length, Is.EqualTo(1));
            Assert.That(Listeners()[0].Target, Is.SameAs(owner));
        }

        [Test]
        public void MissingUiOnTheLiveOwnerRemainsAnExplicitFailure()
        {
            var owner = Controller("Broken active owner"); UmaSceneController.instance = owner;
            owner.gameObject.SetActive(true);
            Object.DestroyImmediate(owner.LoadingProgressPanel);
            Assert.Throws<InvalidOperationException>(() => owner.LoadingProgressChange(1, 2));
        }
    }

    public class UmaResourceAtlasRequestTests
    {
        static SpriteAtlas Common()
        {
            var atlas = Resources.Load<SpriteAtlas>("UI/Common/Common_Atlas");
            Assert.That(atlas, Is.Not.Null);
            Assert.That(atlas.tag, Is.EqualTo("Common_Atlas"));
            return atlas;
        }

        [Test]
        public void KnownRequestRegistersActualResourcesAtlasAndForeignTagRemainsUnowned()
        {
            var atlas = Common();
            Action<string, Action<SpriteAtlas>> handlers = null;
            int reads = 0, registrations = 0;
            using (var owner = new UmaResourceAtlasRequests(() => { reads++; return new[] { atlas }; },
                handler => handlers += handler, handler => handlers -= handler))
            {
                Assert.That(owner.TryRegister("foreign-atlas", _ => registrations++), Is.False);
                Assert.That(registrations, Is.Zero);
                handlers(atlas.tag, value => { Assert.That(value, Is.SameAs(atlas)); registrations++; });
                Assert.That(owner.TryRegister(atlas.tag, value => Assert.That(value, Is.SameAs(atlas))), Is.True);
                Assert.That(reads, Is.EqualTo(1)); Assert.That(registrations, Is.EqualTo(1));
            }
            Assert.That(handlers, Is.Null);
            Assert.That(atlas != null, Is.True, "Disposal cannot destroy a borrowed Resources atlas.");
        }

        [Test]
        public void DisposalAndRepeatedLifetimesRemoveOnlyOwnedRequestHandler()
        {
            var atlas = Common();
            Action<string, Action<SpriteAtlas>> handlers = null;
            int foreignCalls = 0;
            Action<string, Action<SpriteAtlas>> foreign = (_, __) => foreignCalls++;
            handlers += foreign;
            for (int i = 0; i < 2; i++)
            {
                var owner = new UmaResourceAtlasRequests(() => new[] { atlas },
                    handler => handlers += handler, handler => handlers -= handler);
                Assert.That(handlers.GetInvocationList().Length, Is.EqualTo(2));
                owner.Dispose(); owner.Dispose();
                Assert.That(handlers.GetInvocationList(), Is.EqualTo(new Delegate[] { foreign }));
                Assert.Throws<ObjectDisposedException>(() => owner.TryRegister(atlas.tag, _ => { }));
            }
            handlers("foreign-atlas", _ => Assert.Fail("Foreign requests cannot be fabricated."));
            Assert.That(foreignCalls, Is.EqualTo(1));
        }

        [Test]
        public void RecursiveAtlasInventoryFailsExplicitlyAndCanRetryAfterLoaderRecovers()
        {
            var atlas = Common();
            Action<string, Action<SpriteAtlas>> handlers = null;
            bool recursive = true;
            UmaResourceAtlasRequests owner = null;
            using (owner = new UmaResourceAtlasRequests(() =>
            {
                if (recursive) owner.TryRegister(atlas.tag, _ => Assert.Fail("Recursive registration."));
                return new[] { atlas };
            }, handler => handlers += handler, handler => handlers -= handler))
            {
                Assert.Throws<InvalidOperationException>(() => owner.TryRegister(atlas.tag, _ => { }));
                recursive = false;
                Assert.That(owner.TryRegister(atlas.tag, value => Assert.That(value, Is.SameAs(atlas))), Is.True);
            }
            Assert.That(handlers, Is.Null);
        }

        [Test]
        public void AuthoredAtlasLoaderUsesOnlyTheCommonResourcesPath()
        {
            var atlas = Common();
            var requested = new List<string>();
            using (var owner = new UmaResourceAtlasRequests(() =>
            {
                requested.Add("UI/Common/Common_Atlas");
                return new[] { atlas };
            }, _ => { }, _ => { }))
            {
                Assert.That(owner.TryRegister("Common_Atlas", value => Assert.That(value, Is.SameAs(atlas))), Is.True);
                Assert.That(requested, Is.EqualTo(new[] { "UI/Common/Common_Atlas" }));
            }
        }

        [Test]
        public void DuplicateAuthoredTagsFailBeforeRegistrationAndKeepOtherSubscribers()
        {
            var atlas = Common();
            Action<string, Action<SpriteAtlas>> handlers = null;
            using (var owner = new UmaResourceAtlasRequests(() => new[] { atlas, atlas },
                handler => handlers += handler, handler => handlers -= handler))
                Assert.Throws<InvalidOperationException>(() => owner.TryRegister(atlas.tag, _ => Assert.Fail("Ambiguous registration.")));
            Assert.That(handlers, Is.Null);
        }
    }

    public class UmaSceneTransitionTests
    {
        List<Scene> scenes = new List<Scene>();
        const string ConfigReceiptKey = "UmaViewer.Fidelity.Tests.SceneTransition.Config";

        [Serializable]
        sealed class ConfigReceipt
        {
            public string path;
        }

        void RequireIsolatedEditScene()
        {
            Assert.That(Application.isPlaying, Is.False);
            Assert.That(SceneManager.sceneCount, Is.EqualTo(1), "Outer test lease must isolate one transient scene before dispatch.");
            var scene = SceneManager.GetActiveScene();
            Assert.That(scene.path, Is.Null.Or.Empty, "Do not enter Play with a saved user/viewer scene loaded.");
            Assert.That(scene.GetRootGameObjects().Any(root => root.GetComponentsInChildren<UmaViewerMain>(true).Length > 0
                || root.GetComponentsInChildren<UmaSceneController>(true).Length > 0), Is.False,
                "The real viewer would construct Config/write native data during Play-test startup.");
            Assert.That(UnityEditor.SessionState.GetString(ConfigReceiptKey, ""), Is.Empty,
                "A previous transition test still owns its Config receipt.");
            Assert.That(Config.Instance, Is.Null, "Outer isolation must detach the original Config reference without serializing its contents.");
            UnityEditor.SessionState.SetString(ConfigReceiptKey, JsonUtility.ToJson(new ConfigReceipt
            {
                path = Config.configPath
            }));
        }

        static void AssertConfigAfterEnterPlay()
        {
            string json = UnityEditor.SessionState.GetString(ConfigReceiptKey, "");
            Assert.That(json, Is.Not.Empty, "Pre-Play Config receipt must survive domain reload.");
            var receipt = JsonUtility.FromJson<ConfigReceipt>(json);
            Assert.That(Config.configPath, Is.EqualTo(receipt.path));
            Assert.That(Config.Instance, Is.Null, "No real viewer Awake may construct Config in isolated Play.");
        }

        Scene NewScene(string label)
        {
            var scene = SceneManager.CreateScene(label + " " + Guid.NewGuid().ToString("N")); scenes.Add(scene); return scene;
        }
        static GameObject Root(Scene scene, string name)
        {
            var go = new GameObject(name); go.SetActive(false); SceneManager.MoveGameObjectToScene(go, scene); return go;
        }
        static IEnumerator Until(Func<bool> condition)
        {
            double deadline = UnityEditor.EditorApplication.timeSinceStartup + 10;
            while (!condition())
            {
                Assert.That(UnityEditor.EditorApplication.timeSinceStartup, Is.LessThan(deadline), "Scene operation never completed.");
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator FailedIncomingCallbackRestoresInputAudioSelectionAndTransferredRoots()
        {
            RequireIsolatedEditScene();
            yield return new EnterPlayMode();
            AssertConfigAfterEnterPlay();
            scenes = new List<Scene>();
            // Iterator closures allocated before EnterPlayMode are not restored by the test
            // runner's domain reload. Create the entire captured Play-phase state afterward.
            yield return FailedIncomingCallbackInPlay();
        }

        IEnumerator FailedIncomingCallbackInPlay()
        {
            using var foreign = new ExistingOwners();
            var originalActive = SceneManager.GetActiveScene();
            var outgoing = NewScene("Outgoing" ); var incoming = NewScene("Incoming"); var unrelated = NewScene("Unrelated");
            var oldRoot = Root(outgoing, "Outgoing owners");
            var oldSystem = oldRoot.AddComponent<EventSystem>(); var oldModule = oldRoot.AddComponent<StandaloneInputModule>();
            var oldAudio = oldRoot.AddComponent<AudioListener>(); oldRoot.SetActive(true);
            var selection = Root(outgoing, "Selected control"); selection.SetActive(true); oldSystem.SetSelectedGameObject(selection);
            var alreadyDisabled = Root(outgoing, "Disabled listener").AddComponent<AudioListener>(); alreadyDisabled.enabled = false;
            alreadyDisabled.gameObject.SetActive(true);
            var other = Root(unrelated, "Untouched inactive owner").AddComponent<EventSystem>(); other.enabled = false;
            var moved = Root(outgoing, "Transferred existing root"); moved.SetActive(true);
            var nextRoot = Root(incoming, "Incoming owners");
            var nextSystem = nextRoot.AddComponent<EventSystem>(); nextRoot.AddComponent<StandaloneInputModule>(); var nextAudio = nextRoot.AddComponent<AudioListener>();
            bool released = false; UmaSceneTransition lease = null;
            try
            {
                SceneManager.SetActiveScene(outgoing);
                lease = new UmaSceneTransition(outgoing, () => released = true);
                Assert.That(oldSystem.enabled || oldModule.enabled, Is.False);
                Assert.That(oldAudio.enabled, Is.True, "Outgoing audio remains available while the incoming scene loads.");
                Assert.That(alreadyDisabled.enabled, Is.False); Assert.That(other.enabled, Is.False);
                var load = new PendingLoad { Progress = .9f };
                lease.ObserveLoadOperation(load, incoming.name);
                load.OnActivation = () => Assert.That(oldAudio.enabled, Is.True, "Outgoing audio must survive the activation wait.");
                lease.AllowActivation();
                yield return null;
                Assert.That(oldAudio.isActiveAndEnabled, Is.True);
                nextRoot.SetActive(true); load.Finish(); lease.ActivateIncoming(incoming);
                Assert.That(oldAudio.enabled, Is.False, "Load completion retires the outgoing audio owner before rendering.");
                Assert.That(load.ListenerCount, Is.Zero);
                var created = new GameObject("Callback-created root");
                Assert.That(created.scene, Is.EqualTo(incoming));
                SceneManager.MoveGameObjectToScene(moved, incoming);
                try { throw new InvalidOperationException("Synthetic loaded callback failure"); }
                catch (InvalidOperationException) { lease.Dispose(); }
                yield return Until(() => released);
                Assert.That(incoming.isLoaded, Is.False);
                Assert.That(SceneManager.GetActiveScene(), Is.EqualTo(outgoing));
                Assert.That(moved.scene, Is.EqualTo(outgoing)); Assert.That(created == null, Is.True);
                Assert.That(oldSystem.enabled && oldModule.enabled && oldAudio.enabled, Is.True);
                Assert.That(EventSystem.current, Is.SameAs(oldSystem)); Assert.That(oldSystem.currentSelectedGameObject, Is.SameAs(selection));
                Assert.That(alreadyDisabled.enabled || other.enabled, Is.False);
                Assert.That(nextSystem == null && nextAudio == null, Is.True);
                lease.Dispose(); Assert.That(oldSystem.enabled, Is.True);
                LogAssert.NoUnexpectedReceived();
            }
            finally
            {
                lease?.Dispose();
                if (oldRoot) oldRoot.SetActive(false);
                if (nextRoot) nextRoot.SetActive(false);
                if (originalActive.isLoaded) SceneManager.SetActiveScene(originalActive);
            }
        }

        [UnityTest]
        public IEnumerator CancellationAfterUnloadRequestKeepsIncomingSceneAndReleasesTransitionOnce()
        {
            RequireIsolatedEditScene();
            yield return new EnterPlayMode();
            AssertConfigAfterEnterPlay();
            scenes = new List<Scene>();
            yield return CancellationAfterUnloadRequestInPlay();
        }

        IEnumerator CancellationAfterUnloadRequestInPlay()
        {
            using var foreign = new ExistingOwners();
            var original = SceneManager.GetActiveScene();
            var outgoing = NewScene("Outgoing committed"); var incoming = NewScene("Incoming committed");
            var oldRoot = Root(outgoing, "Old"); oldRoot.AddComponent<AudioListener>(); oldRoot.AddComponent<EventSystem>(); oldRoot.SetActive(true);
            int releases = 0; UmaSceneTransition lease = null;
            var nextRoot = Root(incoming, "Next"); nextRoot.AddComponent<AudioListener>(); var nextSystem = nextRoot.AddComponent<EventSystem>();
            try
            {
                SceneManager.SetActiveScene(outgoing);
                lease = new UmaSceneTransition(outgoing, () => releases++);
                var load = new PendingLoad { Progress = .9f };
                lease.ObserveLoadOperation(load, incoming.name);
                lease.AllowActivation();
                nextRoot.SetActive(true); load.Finish(); lease.ActivateIncoming(incoming);
                lease.ActivateIncoming(incoming);
                lease.UnloadOutgoing(); lease.Dispose(); lease.Dispose();
                yield return Until(() => releases == 1);
                Assert.That(outgoing.isLoaded, Is.False); Assert.That(incoming.isLoaded, Is.True);
                Assert.That(SceneManager.GetActiveScene(), Is.EqualTo(incoming));
                Assert.That(EventSystem.current, Is.SameAs(nextSystem));
                Assert.That(nextRoot.GetComponent<AudioListener>().enabled, Is.True);
                Assert.That(releases, Is.EqualTo(1));
                LogAssert.NoUnexpectedReceived();
            }
            finally
            {
                lease?.Dispose(); if (nextRoot) nextRoot.SetActive(false);
                if (original.isLoaded) SceneManager.SetActiveScene(original);
            }
        }

        [UnityTest]
        public IEnumerator FailureBeforeLoadRestoresWithoutTouchingUnrelatedScene()
        {
            RequireIsolatedEditScene();
            yield return new EnterPlayMode();
            AssertConfigAfterEnterPlay();
            scenes = new List<Scene>();
            yield return FailureBeforeLoadInPlay();
        }

        IEnumerator FailureBeforeLoadInPlay()
        {
            using var foreign = new ExistingOwners();
            var original = SceneManager.GetActiveScene(); var outgoing = NewScene("Load rejection");
            var root = Root(outgoing, "Rejected-load owners");
            var events = root.AddComponent<EventSystem>(); var listener = root.AddComponent<AudioListener>(); root.SetActive(true);
            int released = 0;
            try
            {
                SceneManager.SetActiveScene(outgoing);
                using (var lease = new UmaSceneTransition(outgoing, () => released++))
                    Assert.Throws<InvalidOperationException>(() => lease.ObserveLoad(null, "Missing scene"));
                Assert.That(events.enabled && listener.enabled, Is.True);
                Assert.That(SceneManager.GetActiveScene(), Is.EqualTo(outgoing)); Assert.That(released, Is.EqualTo(1));
                LogAssert.NoUnexpectedReceived();
            }
            finally { if (root) root.SetActive(false); if (original.isLoaded) SceneManager.SetActiveScene(original); }
            yield break;
        }

        sealed class PendingLoad : UmaSceneTransition.ILoadOperation
        {
            bool allow = true;
            public bool IsDone { get; private set; }
            public float Progress { get; set; }
            public Action OnActivation;
            public bool AllowSceneActivation
            {
                get => allow;
                set { allow = value; if (value) OnActivation?.Invoke(); }
            }
            public event Action Completed;
            public int ListenerCount => Completed?.GetInvocationList().Length ?? 0;
            public void Finish() { IsDone = true; Completed?.Invoke(); }
        }

        [UnityTest]
        public IEnumerator CancellationBeforeActivationReopensGateAndRestoresExactOutgoingOwners()
        {
            RequireIsolatedEditScene();
            yield return new EnterPlayMode();
            AssertConfigAfterEnterPlay();
            scenes = new List<Scene>();
            yield return CancellationBeforeActivationInPlay();
        }

        IEnumerator CancellationBeforeActivationInPlay()
        {
            using var foreign = new ExistingOwners();
            var original = SceneManager.GetActiveScene();
            var outgoing = NewScene("Pending outgoing"); var incoming = NewScene("Pending incoming");
            var oldRoot = Root(outgoing, "Pending owner");
            var audio = oldRoot.AddComponent<AudioListener>();
            var events = oldRoot.AddComponent<EventSystem>(); oldRoot.SetActive(true);
            var selected = Root(outgoing, "Retained selection"); selected.SetActive(true); events.SetSelectedGameObject(selected);
            var inactive = Root(outgoing, "Initially inactive audio").AddComponent<AudioListener>();
            var next = Root(incoming, "Cancelled incoming"); next.AddComponent<AudioListener>();
            var load = new PendingLoad { Progress = .25f };
            int releases = 0; UmaSceneTransition lease = null;
            try
            {
                SceneManager.SetActiveScene(outgoing);
                lease = new UmaSceneTransition(outgoing, () => releases++);
                lease.ObserveLoadOperation(load, incoming.name);
                Assert.That(load.AllowSceneActivation, Is.False); Assert.That(lease.CanActivate, Is.False);
                Assert.Throws<InvalidOperationException>(lease.AllowActivation);
                yield return null;
                Assert.That(audio.isActiveAndEnabled, Is.True);
                Assert.That(events.enabled, Is.False); Assert.That(inactive.enabled, Is.True);
                load.OnActivation = () => Assert.That(audio.enabled, Is.True, "Cancellation must retain audio while activation is pending.");
                lease.Dispose(); lease.Dispose();
                Assert.That(load.AllowSceneActivation, Is.True, "Cancelled gated loads must not block Unity's async queue.");
                Assert.That(releases, Is.Zero, "The transition remains owned until pending load and rollback finish.");
                yield return null;
                Assert.That(audio.isActiveAndEnabled, Is.True);
                next.SetActive(true);
                load.Finish();
                Assert.That(load.ListenerCount, Is.Zero);
                yield return Until(() => releases == 1);
                Assert.That(incoming.isLoaded, Is.False);
                Assert.That(audio.isActiveAndEnabled && events.isActiveAndEnabled, Is.True);
                Assert.That(EventSystem.current, Is.SameAs(events));
                Assert.That(events.currentSelectedGameObject, Is.SameAs(selected));
                Assert.That(inactive.gameObject.activeSelf, Is.False); Assert.That(inactive.enabled, Is.True);
                Assert.That(SceneManager.GetActiveScene(), Is.EqualTo(outgoing));
                LogAssert.NoUnexpectedReceived();
            }
            finally
            {
                lease?.Dispose();
                if (oldRoot) oldRoot.SetActive(false);
                if (next) next.SetActive(false);
                if (original.isLoaded) SceneManager.SetActiveScene(original);
            }
        }

        sealed class ExistingOwners : IDisposable
        {
            readonly Behaviour[] components = Object.FindObjectsOfType<Behaviour>(true).Where(b => b.isActiveAndEnabled
                && (b is EventSystem || b is BaseInputModule || b is AudioListener)).ToArray();
            readonly EventSystem current = EventSystem.current;
            readonly GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            public ExistingOwners() { foreach (var component in components) component.enabled = false; }
            public void Dispose()
            {
                foreach (var component in components) if (component) component.enabled = true;
                if (current) { EventSystem.current = current; current.SetSelectedGameObject(selected ? selected : null); }
            }
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (scenes != null)
            {
                foreach (var scene in scenes)
                    if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
                scenes.Clear();
            }
            // Erase before ExitPlayMode, whose domain reload recreates this fixture again.
            UnityEditor.SessionState.EraseString(ConfigReceiptKey);
            if (Application.isPlaying) yield return new ExitPlayMode();
        }
    }
}
