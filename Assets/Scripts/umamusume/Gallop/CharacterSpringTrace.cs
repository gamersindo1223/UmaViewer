#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using RootMotion.FinalIK;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop
{
    // Observe existing owners without changing their timing, camera targets or spring state.
    [DefaultExecutionOrder(20000)]
    public sealed class CharacterSpringTrace : MonoBehaviour
    {
        [Serializable]
        public sealed class ParticleState
        {
            public string bone;
            public int parent;
            public Vector3 position, previous, world, local, restPosition;
            public Quaternion worldRotation, localRotation, restRotation;
            public bool collision;
        }
        [Serializable]
        public sealed class Sample
        {
            public int sequence, frame, spring, camera, steps;
            public string phase, root;
            public float time, delta, unscaledDelta, requestedDelta, timeVariable;
            public double wallTime;
            public bool focused, active, enabled, external, skirtOwned, physics, ikEnabled;
            public Vector3 parentPosition, parentScale, cameraPosition;
            public Quaternion parentRotation, cameraRotation;
            public float fov;
            public ParticleState[] particles;
        }
        [Serializable]
        public sealed class FocusEvent
        {
            public int frame;
            public double wallTime;
            public bool focused;
        }
        [Serializable]
        public sealed class Result
        {
            public string schema = "umaviewer-spring-trace/v1";
            public string status, reason, actor, unityVersion;
            public int charaId, firstFrame, lastFrame, requestedFrames, samples;
            public float captureDelta, timeScale;
            public bool runInBackground, timingUnchanged;
            public FocusEvent[] focusEvents;
        }

        readonly List<Sample> samples = new List<Sample>();
        readonly List<FocusEvent> focusEvents = new List<FocusEvent>();
        readonly HashSet<DynamicBone> springs = new HashSet<DynamicBone>();
        UmaContainerCharacter actor;
        BipedIK ik;
        string directory;
        int firstFrame, requestedFrames;
        float savedCaptureDelta, savedScale;
        bool savedBackground, hooked, finished;
        string failure;

        public static CharacterSpringTrace Begin(UmaContainerCharacter character, string outputDirectory,
            int frameCount, string rootPattern = "ear|tail")
        {
            if (!Application.isPlaying || character == null) throw new InvalidOperationException("A loaded Play-mode actor is required.");
            if (frameCount <= 0) throw new ArgumentOutOfRangeException(nameof(frameCount));
            if (Directory.Exists(outputDirectory) || File.Exists(outputDirectory)) throw new IOException("Use a new trace directory.");
            var matcher = new System.Text.RegularExpressions.Regex(rootPattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            var selected = character.GetComponentsInChildren<DynamicBone>(true)
                .Where(s => s.m_Root != null && matcher.IsMatch(s.m_Root.name)).ToArray();
            if (selected.Length == 0) throw new InvalidOperationException("No spring roots match the trace filter.");
            Directory.CreateDirectory(outputDirectory);
            var trace = new GameObject("Character spring trace").AddComponent<CharacterSpringTrace>();
            trace.actor = character;
            trace.ik = character.GetComponent<BipedIK>();
            trace.directory = outputDirectory;
            trace.requestedFrames = frameCount;
            trace.firstFrame = Time.frameCount;
            trace.savedCaptureDelta = Time.captureDeltaTime;
            trace.savedScale = Time.timeScale;
            trace.savedBackground = Application.runInBackground;
            foreach (var spring in selected) trace.springs.Add(spring);
            DynamicBone.DiagnosticSample += trace.Observe;
            RenderPipelineManager.endCameraRendering += trace.Rendered;
            Application.focusChanged += trace.FocusChanged;
            UnityEditor.EditorApplication.playModeStateChanged += trace.PlayModeChanged;
            trace.hooked = true;
            trace.FocusChanged(Application.isFocused);
            trace.ObserveAll("begin");
            return trace;
        }

        void Observe(DynamicBone spring, string phase, float requestedDelta, float timeVariable, int steps)
        {
            if (springs.Contains(spring)) Add(spring, phase, requestedDelta, timeVariable, steps, null);
        }

        void Add(DynamicBone spring, string phase, float requestedDelta, float timeVariable, int steps, Camera camera)
        {
            if (finished || failure != null || actor == null || spring == null) return;
            // Diagnostic memory bound, not a simulation limit. Overflow invalidates the trace.
            if (samples.Count >= 250000) { failure = "Trace sample limit reached."; return; }
            var parent = spring.m_Root.parent;
            samples.Add(new Sample
            {
                sequence = samples.Count, frame = Time.frameCount, spring = spring.GetInstanceID(),
                camera = camera != null ? camera.GetInstanceID() : 0, steps = steps, phase = phase,
                root = spring.m_Root.name, time = Time.time, delta = Time.deltaTime,
                unscaledDelta = Time.unscaledDeltaTime, requestedDelta = requestedDelta, timeVariable = timeVariable,
                wallTime = Time.realtimeSinceStartupAsDouble, focused = Application.isFocused,
                active = spring.gameObject.activeInHierarchy, enabled = spring.enabled,
                external = spring.ExternalClock, skirtOwned = spring.UpdateOwner != null,
                physics = actor.EnablePhysics, ikEnabled = ik != null && ik.enabled,
                parentPosition = parent != null ? parent.position : Vector3.zero,
                parentRotation = parent != null ? parent.rotation : Quaternion.identity,
                parentScale = parent != null ? parent.lossyScale : Vector3.one,
                cameraPosition = camera != null ? camera.transform.position : Vector3.zero,
                cameraRotation = camera != null ? camera.transform.rotation : Quaternion.identity,
                fov = camera != null ? camera.fieldOfView : 0,
                particles = spring.Particles.Select(p => new ParticleState
                {
                    bone = p.m_Transform != null ? p.m_Transform.name : "<end>", parent = p.m_ParentIndex,
                    position = p.m_Position, previous = p.m_PrevPosition,
                    world = p.m_Transform != null ? p.m_Transform.position : p.m_Position,
                    local = p.m_Transform != null ? p.m_Transform.localPosition : Vector3.zero,
                    worldRotation = p.m_Transform != null ? p.m_Transform.rotation : Quaternion.identity,
                    localRotation = p.m_Transform != null ? p.m_Transform.localRotation : Quaternion.identity,
                    restPosition = p.m_InitLocalPosition, restRotation = p.m_InitLocalRotation,
                    collision = p.m_isCollide
                }).ToArray()
            });
        }
        void ObserveAll(string phase, Camera camera = null)
        {
            foreach (var spring in springs) Add(spring, phase, 0, 0, 0, camera);
        }
        void Rendered(ScriptableRenderContext context, Camera camera) { ObserveAll("render", camera); }
        void LateUpdate() { ObserveAll("late"); }
        void FocusChanged(bool focused)
        {
            focusEvents.Add(new FocusEvent { frame = Time.frameCount, wallTime = Time.realtimeSinceStartupAsDouble, focused = focused });
        }
        void PlayModeChanged(UnityEditor.PlayModeStateChange state)
        {
            if (state == UnityEditor.PlayModeStateChange.ExitingPlayMode) Finish("cancelled", "Play mode exited.");
        }
        void Update()
        {
            if (failure != null) Finish("failed", failure);
            else if (actor == null) Finish("failed", "Actor disappeared.");
            else if (Time.frameCount - firstFrame >= requestedFrames) Finish("completed", null);
        }
        public void Cancel() { Finish("cancelled", "Cancelled explicitly."); }
        void Finish(string status, string reason, bool destroyObject = true)
        {
            if (finished) return;
            finished = true;
            Unhook();
            if (directory == null) return;
            try
            {
                using (var stream = new StreamWriter(new FileStream(Path.Combine(directory, "samples.jsonl"),
                    FileMode.CreateNew, FileAccess.Write, FileShare.Read), new UTF8Encoding(false)))
                    foreach (var sample in samples) stream.WriteLine(JsonUtility.ToJson(sample));
                var result = new Result
                {
                    status = status, reason = reason, actor = actor != null ? actor.name : "<destroyed>",
                    charaId = actor != null && actor.CharaEntry != null ? actor.CharaEntry.Id : -1,
                    unityVersion = Application.unityVersion, firstFrame = firstFrame, lastFrame = Time.frameCount,
                    requestedFrames = requestedFrames, samples = samples.Count, captureDelta = savedCaptureDelta,
                    timeScale = savedScale, runInBackground = savedBackground,
                    timingUnchanged = Time.captureDeltaTime == savedCaptureDelta && Time.timeScale == savedScale
                        && Application.runInBackground == savedBackground, focusEvents = focusEvents.ToArray()
                };
                using (var stream = new StreamWriter(new FileStream(Path.Combine(directory, "trace.json"),
                    FileMode.CreateNew, FileAccess.Write, FileShare.Read), new UTF8Encoding(false)))
                    stream.Write(JsonUtility.ToJson(result, true));
            }
            finally { samples.Clear(); if (destroyObject && this != null) Destroy(gameObject); }
        }
        void Unhook()
        {
            if (!hooked) return;
            hooked = false;
            DynamicBone.DiagnosticSample -= Observe;
            RenderPipelineManager.endCameraRendering -= Rendered;
            Application.focusChanged -= FocusChanged;
            UnityEditor.EditorApplication.playModeStateChanged -= PlayModeChanged;
        }
        void OnDestroy() { if (!finished) Finish("cancelled", "Trace destroyed.", false); Unhook(); }
    }
}
#endif
