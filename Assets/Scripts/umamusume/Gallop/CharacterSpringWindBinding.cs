using System;
using System.Collections.Generic;
using System.IO;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop
{
    // Native CySpringController.Parts, October TypeDefIndex25344.
    public enum CharacterSpringWindPart { Head = 0, Body = 1, Tail = 2 }

    /// <summary>
    /// Native pre-kernel wind-vector construction. This is NOT the native cloth solver:
    /// NativeCloth.UpdateForce0x49A6EC0 applies individual outgoing-node slow/fast rates,
    /// while DynamicBone has one chain-wide force and different timestep/scale semantics.
    /// </summary>
    public static class CharacterSpringWindInput
    {
        // Actual October immediates: UpdateSpringHasWind0x496AD99..0x496AE00.
        private const float HorizontalRate = 0.005f;
        private const float VerticalRate = 0.015f;

        // CySpring.Create0x49670D8..0x496710F: authored element ordinal/count,
        // including elements whose bones fail to bind; not index among surviving DynamicBones.
        public static float RootPhase(int authoredIndex, int authoredCount)
        {
            if (authoredIndex < 0 || authoredIndex >= authoredCount)
                throw new ArgumentOutOfRangeException(nameof(authoredIndex));
            return ((float)authoredIndex / authoredCount) * Mathf.PI * 0.5f;
        }

        public static Vector3 Evaluate(CySpringWindParam param, CharacterSpringWindPart part,
            Quaternion rootLocalRotation, float windTime, float phaseShift,
            bool containerVertical, bool containerHorizontal)
        {
            CySpringWindParam.Validate(param);
            int index = (int)part;
            if (index < 0 || index >= CySpringWindParam.NativePartCount)
                throw new ArgumentOutOfRangeException(nameof(part));
            if ((param.PartsMask & (1 << index)) == 0) return Vector3.zero;
            bool vertical = param.IsEnableVertical || containerVertical;
            bool horizontal = param.IsEnableHorizontal || containerHorizontal;
            if (!vertical && !horizontal) return Vector3.zero;
            if (!IsFinite(windTime) || !IsFinite(phaseShift))
                throw new ArgumentOutOfRangeException(nameof(windTime));
            // Do not invent an epsilon cycle or an ambient breeze. Native divides by the
            // authored cycle. Non-finite inputs are explicitly unsupported by this bridge.
            if ((vertical && (!IsFinite(param.VerticalCycle) || param.VerticalCycle == 0f)) ||
                (horizontal && (!IsFinite(param.HorizontalCycle) || param.HorizontalCycle == 0f)))
                throw new NotSupportedException("An enabled native wind axis has a zero/non-finite authored cycle.");

            Vector3 direction = param.Direction;
            Vector3 right = param.Right;
            // CreateWindControlData0x49669C9 calls Transform.get_localRotation;
            // GetDirection0x49ACD90 rotates Direction for IsLocalDirection, then
            // recomputes Right=Cross(up, rotated Direction), NOT rotation*authored Right.
            if (param.IsLocalDirection)
            {
                direction = rootLocalRotation * direction;
                right = Vector3.Cross(Vector3.up, direction);
            }
            // Explicit BeginWind skips CaluculateWindParam: centerWindAngle=0
            // (BeginSimulation0x495F046..0x495F1EA). No direction magnitude boost.
            Vector3 sum = Vector3.zero;
            if (vertical)
            {
                float t = Mathf.Sin(windTime * (2f * Mathf.PI) / param.VerticalCycle + phaseShift) * 0.5f + 0.5f;
                Vector3 upper = Quaternion.AngleAxis(param.VerticalAngleWidth * 0.5f, right) * direction;
                Vector3 lower = Quaternion.AngleAxis(-param.VerticalAngleWidth * 0.5f, right) * direction;
                sum += Vector3.Lerp(upper, lower, t);
            }
            if (horizontal)
            {
                float t = Mathf.Sin(windTime * (2f * Mathf.PI) / param.HorizontalCycle + phaseShift) * 0.5f + 0.5f;
                Vector3 r = Quaternion.AngleAxis(param.HorizontalAngleWidth * 0.5f, Vector3.up) * direction;
                Vector3 l = Quaternion.AngleAxis(-param.HorizontalAngleWidth * 0.5f, Vector3.up) * direction;
                sum += Vector3.Lerp(r, l, t);
            }
            // UpdateSpringHasWind0x496AD5F: normalize full sum, then normalize XZ
            // independently; vertical and horizontal use DIFFERENT native scale constants.
            Vector3 unit = sum.normalized;
            Vector3 planar = new Vector3(unit.x, 0f, unit.z).normalized;
            float power = param.PowerScaleArray[index];
            Vector3 result = new Vector3(planar.x * HorizontalRate * power,
                unit.y * VerticalRate * power, planar.z * HorizontalRate * power);
            if (!IsFinite(result.x) || !IsFinite(result.y) || !IsFinite(result.z))
                throw new NotSupportedException("Non-finite native wind input.");
            return result;
        }

        // Current native path adds center-angle movement wind; the public compatibility
        // evaluator above keeps its existing unsupported-input contract for old callers.
        internal static Vector3 EvaluateNative(CySpringWindParam param, CharacterSpringWindPart part,
            Quaternion localRotation, float time, float phase, bool vertical, bool horizontal, float centerAngle)
        {
            CySpringWindParam.Validate(param);
            if ((param.PartsMask & (1 << (int)part)) == 0) return Vector3.zero;
            Vector3 direction = param.Direction;
            Vector3 right = param.Right;
            if (param.IsLocalDirection)
            {
                direction = localRotation * direction;
                right = Vector3.Cross(Vector3.up, direction);
            }
            // A stationary controller authors zero movement direction. Native Unity
            // Normalize(NaN) returns zero too; don't manufacture an ambient breeze/cycle.
            if (direction.Equals(Vector3.zero)) return Vector3.zero;
            Vector3 sum = Vector3.zero;
            if (param.IsEnableVertical || vertical)
            {
                float t = Mathf.Sin(time * (2f * Mathf.PI) / param.VerticalCycle + phase) * .5f + .5f;
                sum += Vector3.Lerp(Quaternion.AngleAxis(-centerAngle + param.VerticalAngleWidth * .5f, right) * direction,
                    Quaternion.AngleAxis(-centerAngle - param.VerticalAngleWidth * .5f, right) * direction, t);
            }
            if (param.IsEnableHorizontal || horizontal)
            {
                float t = Mathf.Sin(time * (2f * Mathf.PI) / param.HorizontalCycle + phase) * .5f + .5f;
                sum += Vector3.Lerp(Quaternion.AngleAxis(param.HorizontalAngleWidth * .5f, Vector3.up) * direction,
                    Quaternion.AngleAxis(-param.HorizontalAngleWidth * .5f, Vector3.up) * direction, t);
            }
            Vector3 unit = sum.normalized;
            Vector3 planar = new Vector3(unit.x, 0f, unit.z).normalized;
            float power = param.PowerScaleArray[(int)part];
            return new Vector3(planar.x * HorizontalRate * power, unit.y * VerticalRate * power, planar.z * HorizontalRate * power);
        }

        private static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }

    /// <summary>
    /// Scoped compatibility input for the viewer's existing DynamicBone backend. It sends
    /// proven native pre-kernel vectors to a REAL solver input, preserving the prior force.
    /// It does not claim native per-node rates, native integration, additive-data blending,
    /// model movement wind, native warmup or identical seek history. No authored input is
    /// silently padded, broadcast to another actor, or substituted with guessed constants.
    /// </summary>
    public sealed class CharacterSpringWindBinding : IDisposable
    {
        public sealed class Target
        {
            public readonly DynamicBone Spring;
            public readonly CharacterSpringWindPart Part;
            public readonly float Phase;
            public readonly bool ContainerVertical, ContainerHorizontal;
            public Target(DynamicBone spring, CharacterSpringWindPart part, int authoredIndex,
                int authoredCount, bool vertical, bool horizontal)
            {
                Spring = spring != null ? spring : throw new ArgumentNullException(nameof(spring));
                Part = part;
                Phase = CharacterSpringWindInput.RootPhase(authoredIndex, authoredCount);
                ContainerVertical = vertical;
                ContainerHorizontal = horizontal;
            }
        }

        private sealed class State
        {
            public Target Target;
            public Vector3 Baseline, LastWritten;
            public bool HasWritten;
        }
        private readonly State[] states;
        private readonly Transform root;
        private readonly CySpringWindParam payload = new CySpringWindParam();
        private readonly Vector3[] frameInput;
        private bool explicitWind, disposed;
        private float windTime;
        public bool HasNativeSolverParity => false;
        public int TargetCount => states.Length;
        public bool HasExplicitWind => explicitWind;
        public float WindTime => windTime;

        public CharacterSpringWindBinding(Transform characterRoot, IEnumerable<Target> targets)
        {
            root = characterRoot != null ? characterRoot : throw new ArgumentNullException(nameof(characterRoot));
            if (targets == null) throw new ArgumentNullException(nameof(targets));
            var list = new List<State>();
            var seen = new HashSet<DynamicBone>();
            foreach (var target in targets)
            {
                if (target == null || !seen.Add(target.Spring))
                    throw new ArgumentException("Every wind target must identify a unique spring.", nameof(targets));
                list.Add(new State { Target = target });
            }
            states = list.ToArray();
            frameInput = new Vector3[states.Length];
        }

        public void Apply(LiveCharaWindSample sample)
        {
            if (disposed || sample == null) return;
            // Native list gate/missing current key: no call, therefore HOLD previous state.
            // Do NOT turn None into EndWind. This matters for disabled lists and rewinds.
            if (sample.Command == LiveCharaWindCommand.None) return;
            if (sample.Command == LiveCharaWindCommand.EndWind)
            {
                ReleaseTimeline(); sample.HasSolverBinding |= states.Length != 0; return;
            }
            payload.CopyFrom(sample.NativePayload); // Native BeginWind copies, never aliases authored data.
            explicitWind = true;
            sample.HasSolverBinding |= states.Length != 0;
        }

        public void BeforeSolve(float deltaTime, bool resetHistory = false)
        {
            if (disposed || !explicitWind) return;
            if (float.IsNaN(deltaTime) || float.IsInfinity(deltaTime) || deltaTime < 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaTime));
            // Viewer seek reset, NOT an assertion of native warmup/seek replay equivalence.
            if (resetHistory) windTime = 0f;
            Quaternion rotation = root != null ? root.localRotation : Quaternion.identity;
            // Native setup precedes GatherSpring's windTime += deltaTime. Stage all inputs
            // first, so invalid authored data cannot leave only half the actor updated.
            for (int i = 0; i < states.Length; ++i)
            {
                var t = states[i].Target;
                frameInput[i] = explicitWind ? CharacterSpringWindInput.Evaluate(payload, t.Part,
                    rotation, windTime, t.Phase, t.ContainerVertical, t.ContainerHorizontal) : Vector3.zero;
            }
            for (int i = 0; i < states.Length; ++i)
            {
                var state = states[i];
                var spring = state.Target.Spring;
                if (spring == null) continue;
                if (!state.HasWritten || !spring.m_Force.Equals(state.LastWritten))
                    state.Baseline = spring.m_Force;
                // A zero input does not acquire the force field at all. In particular a
                // masked-out part cannot overwrite another caller's baseline.
                if (frameInput[i].Equals(Vector3.zero)) { Restore(state); continue; }
                state.LastWritten = state.Baseline + frameInput[i];
                spring.m_Force = state.LastWritten;
                state.HasWritten = true;
            }
            windTime += deltaTime;
        }

        private static void Restore(State state)
        {
            if (!state.HasWritten) return;
            var spring = state.Target.Spring;
            // Only restore a value this binding still owns. A replacement from another
            // caller belongs to that caller; never put a stale acquisition-time value back.
            if (spring != null && spring.m_Force.Equals(state.LastWritten))
                spring.m_Force = state.Baseline;
            state.HasWritten = false;
        }

        public void ReleaseTimeline()
        {
            explicitWind = false;
            foreach (var state in states) Restore(state);
            // Native EndWind0x4960540 sets shouldBlendWindParam=true; viewer currently
            // has no motion-generated baseline wind. Restore EXISTING input, do not invent it.
        }

        public void ResetTimeline() { ReleaseTimeline(); windTime = 0f; }
        public void Dispose() { if (disposed) return; ReleaseTimeline(); disposed = true; }

        public static CharacterSpringWindBinding Create(UmaContainerCharacter character)
        {
            if (character == null || character.cySpringDataContainers == null) return null;
            var targets = new List<Target>();
            foreach (var container in character.cySpringDataContainers)
            {
                if (container == null || container.springParam == null || container.DynamicBones.Count == 0) continue;
                // LoadPhysics(entry) knows the real asset-index source before Instantiate.
                // Read that identity directly: no bundle scans, clone-name guesses or loads.
                if (!character.TryGetSpringSourcePath(container, out string sourcePath))
                    throw new InvalidOperationException("No recorded LoadPhysics source for wind container: " + container.name);
                CharacterSpringWindPart part = PartFromIndexedSource(sourcePath);
                for (int i = 0; i < container.springParam.Count; ++i)
                {
                    var element = container.springParam[i];
                    if (element == null) continue;
                    foreach (var spring in container.DynamicBones)
                        if (spring != null && spring.m_Root != null && spring.m_Root.name == element._boneName)
                            targets.Add(new Target(spring, part, i, container.springParam.Count,
                                container.enableVerticalWind, container.enableHorizontalWind));
                }
            }
            return targets.Count == 0 ? null : new CharacterSpringWindBinding(character.transform, targets);
        }

        public static CharacterSpringWindPart PartFromIndexedSource(string assetPath)
        {
            if (assetPath == null) throw new ArgumentNullException(nameof(assetPath));
            string file = Path.GetFileName(assetPath);
            // Actual load roles: UmaViewerBuilder body/head/tail LoadPhysics calls;
            // native LoadHeadSpringParam0x49617A0 includes bust as HEAD add-data.
            if (assetPath.StartsWith(UmaDatabaseController.HeadPath, StringComparison.Ordinal)) return CharacterSpringWindPart.Head;
            if (assetPath.StartsWith(UmaDatabaseController.BodyPath, StringComparison.Ordinal))
                return file.IndexOf("_bust", StringComparison.Ordinal) >= 0 ? CharacterSpringWindPart.Head : CharacterSpringWindPart.Body;
            // Tail has no viewer TailPath constant. The indexed root token is from the
            // already-loaded source, not a synthesized asset lookup or anatomical guess.
            if (file.StartsWith("pfb_tail", StringComparison.Ordinal)) return CharacterSpringWindPart.Tail;
            throw new NotSupportedException("Unsupported indexed cloth part: " + assetPath);
        }
    }
}
