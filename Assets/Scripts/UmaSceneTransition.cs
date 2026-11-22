using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

/// <summary>Owns the temporary input/audio handoff between two additive viewer scenes.</summary>
public sealed class UmaSceneTransition : IDisposable
{
    readonly Scene outgoing;
    readonly GameObject[] outgoingRoots;
    readonly SceneInputs inputs;
    readonly Action finished;
    Scene incoming;
    ILoadOperation loading;
    AsyncOperation unloading;
    string requestedScene;
    bool committed, disposed, released;

    // The adapter permits activation/cancellation regression tests without loading a viewer
    // scene (whose Awake reads user data). Production always wraps the exact Unity operation.
    public interface ILoadOperation
    {
        bool IsDone { get; }
        float Progress { get; }
        bool AllowSceneActivation { get; set; }
        event Action Completed;
    }

    sealed class UnityLoadOperation : ILoadOperation
    {
        readonly AsyncOperation operation;
        public UnityLoadOperation(AsyncOperation operation)
        {
            this.operation = operation;
            operation.completed += Complete;
        }
        public bool IsDone => operation.isDone;
        public float Progress => operation.progress;
        public bool AllowSceneActivation { get => operation.allowSceneActivation; set => operation.allowSceneActivation = value; }
        public event Action Completed;
        void Complete(AsyncOperation value)
        {
            value.completed -= Complete;
            Completed?.Invoke();
        }
    }

    // Unity LoadSceneAsync stops at progress0.9 while activation is held. This is the
    // engine's activation boundary, not an authored live time or guessed load delay.
    public bool CanActivate => loading != null && (loading.IsDone || loading.Progress >= .9f);

    public Scene Outgoing => outgoing;

    public UmaSceneTransition(Scene outgoing, Action finished)
    {
        if (!outgoing.IsValid() || !outgoing.isLoaded)
            throw new ArgumentException("A loaded outgoing scene is required.", nameof(outgoing));
        this.outgoing = outgoing;
        this.finished = finished;
        outgoingRoots = outgoing.GetRootGameObjects();
        // Input stops immediately, but the outgoing listener remains the audio owner during
        // asynchronous loading. It is suspended only before incoming scene activation.
        inputs = new SceneInputs(outgoing, suspendAudio: false);
    }

    public void ObserveLoad(AsyncOperation operation, string sceneName)
    {
        if (operation == null) throw new InvalidOperationException("Scene load did not start: " + sceneName);
        ObserveLoadOperation(new UnityLoadOperation(operation), sceneName);
    }

    public void ObserveLoadOperation(ILoadOperation operation, string sceneName)
    {
        if (disposed) throw new ObjectDisposedException(nameof(UmaSceneTransition));
        if (loading != null) throw new InvalidOperationException("This handoff already owns a scene load.");
        loading = operation ?? throw new InvalidOperationException("Scene load did not start: " + sceneName);
        requestedScene = sceneName;
        loading.Completed += OnLoadCompleted;
        loading.AllowSceneActivation = false;
    }

    public void AllowActivation()
    {
        if (disposed) throw new ObjectDisposedException(nameof(UmaSceneTransition));
        if (!CanActivate) throw new InvalidOperationException("Incoming scene is not ready for activation.");
        ReleaseActivationGate();
    }

    void RemoveLoadCallbacks()
    {
        if (loading == null) return;
        loading.Completed -= OnLoadCompleted;
        loading.Completed -= RollbackAfterLoad;
    }

    void OnLoadCompleted()
    {
        if (loading != null) loading.Completed -= OnLoadCompleted;
        // Activation has admitted the incoming scene. Retire the exact outgoing listener
        // at the operation boundary, before the controller's loaded callback can render it.
        inputs.SuspendAudio();
    }

    void ReleaseActivationGate()
    {
        // Keep the outgoing listener alive through loading and activation. Cancellation still
        // releases the gate so Unity can complete the operation and reach rollback.
        if (loading != null) loading.AllowSceneActivation = true;
    }

    public static Scene FindLoadedScene(string name)
    {
        var scene = SceneManager.GetSceneByPath(name);
        return scene.IsValid() ? scene : SceneManager.GetSceneByName(System.IO.Path.GetFileNameWithoutExtension(name));
    }

    public void ActivateIncoming(Scene scene)
    {
        if (disposed) throw new ObjectDisposedException(nameof(UmaSceneTransition));
        if (!scene.IsValid() || !scene.isLoaded || scene == outgoing)
            throw new InvalidOperationException("The incoming scene is not loaded or is the outgoing scene.");
        incoming = scene;
        // The loaded callback instantiates the Director/actors. Those new roots must belong to
        // the incoming scene, not be destroyed by the outgoing scene's subsequent unload.
        // Unity 2022.3 returns false when the requested scene is already active.
        if (SceneManager.GetActiveScene() != incoming && !SceneManager.SetActiveScene(incoming))
            throw new InvalidOperationException("Could not activate incoming scene: " + incoming.name);
    }

    public AsyncOperation UnloadOutgoing()
    {
        if (disposed) throw new ObjectDisposedException(nameof(UmaSceneTransition));
        if (!incoming.IsValid() || !incoming.isLoaded)
            throw new InvalidOperationException("Activate the incoming scene before unloading the outgoing scene.");
        unloading = SceneManager.UnloadSceneAsync(outgoing);
        if (unloading == null) throw new InvalidOperationException("Could not unload outgoing scene.");
        // After accepting unload, rollback is no longer possible. Cancellation must finish the
        // handoff, not unload BOTH scenes while the old scene's unload is still pending.
        committed = true;
        return unloading;
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        if (committed)
        {
            if (unloading != null && !unloading.isDone) unloading.completed += _ => Release();
            else Release();
            return;
        }
        // Unity cannot cancel LoadSceneAsync. If the controller is disabled/destroyed while it
        // loads, retain the handoff until activation and roll back that exact pending scene.
        // Release even if the outgoing scene was removed externally: a closed activation gate
        // otherwise stalls Unity's entire async scene queue.
        if (loading != null && !loading.IsDone)
        {
            loading.Completed += RollbackAfterLoad;
            ReleaseActivationGate();
            return;
        }
        Rollback();
    }

    void RollbackAfterLoad()
    {
        loading.Completed -= RollbackAfterLoad;
        Rollback();
    }

    void Rollback()
    {
        if (released) return;
        SceneInputs incomingInputs = null;
        try
        {
            if (!outgoing.isLoaded) { Release(); return; }
            if (!incoming.IsValid() && loading != null && !string.IsNullOrEmpty(requestedScene))
                incoming = FindLoadedScene(requestedScene);
            if (incoming.IsValid() && incoming.isLoaded && incoming != outgoing)
            {
                incomingInputs = new SceneInputs(incoming);
                // LoadLive's callback explicitly transfers existing roots. Undo those transfers
                // before removing callback-created roots with the failed incoming scene.
                foreach (var root in outgoingRoots)
                    if (root != null && root.scene == incoming)
                        SceneManager.MoveGameObjectToScene(root, outgoing);
                if (SceneManager.GetActiveScene() != outgoing && !SceneManager.SetActiveScene(outgoing))
                    throw new InvalidOperationException("Could not reactivate outgoing scene after a failed handoff.");
                var unload = SceneManager.UnloadSceneAsync(incoming);
                if (unload == null) throw new InvalidOperationException("Could not unload failed incoming scene.");
                incomingInputs.Discard();
                inputs.Restore();
                // Keep the controller's transition lock until rollback has actually unloaded.
                if (unload.isDone) Release();
                else unload.completed += _ => Release();
                return;
            }
            if (SceneManager.GetActiveScene() != outgoing && !SceneManager.SetActiveScene(outgoing))
                throw new InvalidOperationException("Could not restore outgoing active scene.");
        }
        catch (Exception error)
        {
            // A rollback failure is a real diagnostic. Do not strand enabled-state changes or
            // pretend a callback's partial scene changes were restored successfully.
            incomingInputs?.Restore();
            Debug.LogException(error);
        }
        Release();
    }

    void Release()
    {
        if (released) return;
        released = true;
        RemoveLoadCallbacks();
        try { inputs.Restore(); }
        finally { finished?.Invoke(); }
    }

    sealed class SceneInputs
    {
        readonly List<Behaviour> suspended = new List<Behaviour>();
        readonly List<(EventSystem system, GameObject selected)> selections = new List<(EventSystem, GameObject)>();
        readonly EventSystem current;
        readonly AudioListener[] audio;
        bool restored, audioSuspended;

        public SceneInputs(Scene scene, bool suspendAudio = true)
        {
            var roots = scene.GetRootGameObjects();
            audio = roots.SelectMany(root => root.GetComponentsInChildren<AudioListener>(true))
                .Where(listener => listener.isActiveAndEnabled).ToArray();
            var systems = roots.SelectMany(root => root.GetComponentsInChildren<EventSystem>(true))
                .Where(system => system.isActiveAndEnabled).ToArray();
            current = systems.Contains(EventSystem.current) ? EventSystem.current : null;
            foreach (var system in systems) selections.Add((system, system.currentSelectedGameObject));
            try
            {
                foreach (var module in roots.SelectMany(root => root.GetComponentsInChildren<BaseInputModule>(true))) Suspend(module);
                foreach (var system in systems) Suspend(system);
                if (suspendAudio) SuspendAudio();
            }
            catch { Restore(); throw; }
        }

        public void SuspendAudio()
        {
            if (restored || audioSuspended) return;
            audioSuspended = true;
            foreach (var listener in audio) if (listener != null) Suspend(listener);
        }

        void Suspend(Behaviour component)
        {
            if (!component.isActiveAndEnabled) return;
            suspended.Add(component);
            component.enabled = false;
        }

        public void Restore()
        {
            if (restored) return;
            restored = true;
            foreach (var component in suspended) if (component != null) component.enabled = true;
            foreach (var selection in selections)
                if (selection.system != null && selection.system.isActiveAndEnabled)
                    selection.system.SetSelectedGameObject(selection.selected != null && selection.selected.activeInHierarchy ? selection.selected : null);
            if (current != null && current.isActiveAndEnabled) EventSystem.current = current;
            suspended.Clear(); selections.Clear();
        }

        public void Discard() { restored = true; suspended.Clear(); selections.Clear(); }
    }
}
