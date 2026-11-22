using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using Mono.Data.Sqlite;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class LiveNativeSystemTextFrameTests
    {
        SqliteConnection master;
        readonly List<Object> owned = new List<Object>();
        readonly Dictionary<string, UmaDatabaseEntry> index = new Dictionary<string, UmaDatabaseEntry>();
        readonly Dictionary<string, AnimationClip> clips = new Dictionary<string, AnimationClip>();
        LiveNativeMotionClipLibrary library;
        LiveNativeSystemMotionOwner motion;
        [SetUp] public void Setup()
        {
            master = new SqliteConnection("Data Source=:memory:;Version=3;New=True;"); master.Open();
            using (var command = master.CreateCommand())
            {
                command.CommandText = @"CREATE TABLE chara_motion_set(id INTEGER,body_motion TEXT,body_motion_type INTEGER,body_motion_path_segment INTEGER,body_motion_play_type INTEGER,face_type TEXT,cheek INTEGER,eye_default INTEGER,ear_motion TEXT,tail_motion TEXT,tail_motion_type INTEGER);
CREATE TABLE character_system_text(character_id INTEGER,voice_id INTEGER,motion_set INTEGER,motion_second_set INTEGER,motion_second_start INTEGER);
INSERT INTO chara_motion_set VALUES(1,'first',3,1,2,'Base',1,1,'EarIdle','',0);
INSERT INTO chara_motion_set VALUES(2,'second',3,1,4,'Base',0,0,'EarIdle','',0);
INSERT INTO character_system_text VALUES(1234,7,1,2,2000);";
                command.ExecuteNonQuery();
            }
            AddClip("3d/Motion/Event/Body/Type00/anm_eve_type00_first_S", 1);
            AddClip("3d/Motion/Event/Body/Type00/anm_eve_type00_first_loop", 4);
            AddClip("3d/Motion/Event/Body/Type00/anm_eve_type00_first_E", .8f);
            AddClip("3d/Motion/Event/Body/Type00/anm_eve_type00_second_loop", 3);
            library = new LiveNativeMotionClipLibrary(index, entry => clips[entry.Name]);
            var data = new LiveNativeMotionMaster(master);
            motion = new LiveNativeSystemMotionOwner(1234, () => data, library);
        }
        void AddClip(string path, float length)
        {
            var clip = new AnimationClip { name = path.Substring(path.LastIndexOf('/') + 1), legacy = true };
            clip.SetCurve("bone", typeof(Transform), "localPosition.x", AnimationCurve.Linear(0, 0, length, 1));
            owned.Add(clip); clips.Add(path, clip); index.Add(path, new UmaDatabaseEntry { Name = path });
        }
        static LiveTimelineKeyCharaMotionData Key(bool enabled = true) => new LiveTimelineKeyCharaMotionData
        {
            frame = 0, playFrameLength = 600, playSpeed = 1, overrideMotionSysTextId = 7,
            UseSecondMotion = true, useOverrideMotionFacial = enabled, isMotionHeadFrameAll = true,
            motionHeadFrame = 0, EyeTraceSmoothness = true
        };
        [TearDown] public void Cleanup()
        {
            motion?.Reset(); library?.Dispose(); master?.Dispose();
            for (int i = owned.Count - 1; i >= 0; i--) if (owned[i] != null) Object.DestroyImmediate(owned[i]);
            owned.Clear(); index.Clear(); clips.Clear();
        }
        [Test] public void TypedFrameCarriesAbsoluteClockActorHeadAndUnwrappedSecondaryClock()
        {
            var frames = new List<LiveNativeSystemTextFrame>(); int legacy = 0;
            motion.SubMotionFrame += frames.Add; motion.SubMotion += (text, set, second, time, smooth) => legacy++;
            var key = Key(); motion.Sample(key, 4.5f, 80f, 17);
            Assert.That(frames.Count, Is.EqualTo(1)); var frame = frames[0];
            float activation = 2f + (clips["3d/Motion/Event/Body/Type00/anm_eve_type00_first_E"].length - LiveNativeSystemMotionPlayer.NativeBlendTime);
            Assert.That(frame.DirectorTime, Is.EqualTo(80f)); Assert.That(frame.MotionHeadFrame, Is.EqualTo(17));
            Assert.That(frame.IsSecond, Is.True); Assert.That(frame.Selected.Id, Is.EqualTo(2));
            Assert.That(frame.SelectedSetTime, Is.EqualTo(4.5f - activation));
            Assert.That(frame.MotionCharacterId, Is.EqualTo(1234)); Assert.That(frame.SequenceToken, Is.SameAs(key));
            Assert.That(legacy, Is.Zero, "Never call both payload contracts for a model.");
        }
        [Test] public void FalseOverrideStillProducesStopPayloadButNeverLegacySubmotionPlayback()
        {
            var frames = new List<LiveNativeSystemTextFrame>(); int resets = 0, legacy = 0;
            motion.SubMotionFrame += frames.Add; motion.SubMotionReset += () => resets++;
            motion.SubMotion += (a, b, c, d, e) => legacy++;
            motion.Sample(Key(false), 1f, 22f, 0);
            Assert.That(frames.Count, Is.EqualTo(1)); Assert.That(frames[0].UseOverrideFacialMotion, Is.False);
            Assert.That(legacy, Is.Zero); motion.Reset(); motion.Reset(); Assert.That(resets, Is.EqualTo(1));
        }
        static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        LiveTimelineControl Control(out LiveTimelineWorkSheet sheet)
        {
            var root = new GameObject("facial central control"); root.SetActive(false); owned.Add(root);
            var control = root.AddComponent<LiveTimelineControl>();
            control.data = ScriptableObject.CreateInstance<LiveTimelineData>(); owned.Add(control.data);
            sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>(); owned.Add(sheet);
            sheet.enableAtRuntime = true; sheet.SheetType = LiveTimelineDefine.SheetIndex.MainLive;
            control.data.worksheetList = new List<LiveTimelineWorkSheet> { sheet };
            control.SelectWorksheet(0);
            return control;
        }
        void SetPrivate(object target, string name, object value) => target.GetType().GetField(name, Private).SetValue(target, value);
        [Test] public void CentralBridgeForwardsOriginalActorAndRejectsMissingConsumersWithoutDoubleDelivery()
        {
            var control = Control(out _); var frames = new List<LiveNativeSystemTextFrame>();
            int slot = -1, resets = 0, legacy = 0;
            Action<int, LiveNativeSystemTextFrame> typed = (actor, frame) => { slot = actor; frames.Add(frame); };
            Action<int> reset = actor => { Assert.That(actor, Is.EqualTo(6)); resets++; };
            control.OnNativeSystemTextSubMotionFrame += typed; control.OnNativeSystemTextReset += reset;
            control.OnNativeSystemTextSubMotion += (a, b, c, d, e, f) => legacy++;
            using (control.BindNativeSystemTextProducer(6, motion))
            {
                var key = Key(); motion.Sample(key, 4.5f, 87.25f, 19);
                Assert.That(slot, Is.EqualTo(6)); Assert.That(frames.Count, Is.EqualTo(1));
                Assert.That(frames[0].DirectorTime, Is.EqualTo(87.25f)); Assert.That(frames[0].MotionTime, Is.EqualTo(4.5f));
                Assert.That(frames[0].MotionHeadFrame, Is.EqualTo(19)); Assert.That(frames[0].SequenceToken, Is.SameAs(key));
                Assert.That(frames[0].SelectedSetTime, Is.LessThan(4.5f)); Assert.That(legacy, Is.Zero);
                motion.Reset(); Assert.That(resets, Is.EqualTo(1));
                control.OnNativeSystemTextSubMotionFrame -= typed;
                motion.Sample(key, 1f, 90f, 0); Assert.That(legacy, Is.EqualTo(1));
                motion.Sample(Key(false), 1f, 90f, 0); Assert.That(resets, Is.EqualTo(2));
                motion.Reset(); Assert.That(resets, Is.EqualTo(2));
            }
            var empty = Control(out _);
            using (empty.BindNativeSystemTextProducer(3, motion))
                Assert.Throws<InvalidOperationException>(() => motion.Sample(Key(), 0f, 0f, 0));
            // Subscription disposal detached its typed forward, not just its public listener.
            int directLegacy = 0;
            motion.SubMotion += (a, b, c, d, e) => directLegacy++;
            motion.Sample(Key(), 0f); Assert.That(directLegacy, Is.EqualTo(1));
        }
        [Test] public void ActualControlBodyBoundaryRunsAfterEveryActorAndResetsOnOrdinaryAbsentSheetAndDispose()
        {
            var control = Control(out var sheet); var firstRoot = new GameObject("first actor");
            var secondRoot = new GameObject("second actor"); owned.Add(firstRoot); owned.Add(secondRoot);
            firstRoot.SetActive(false); secondRoot.SetActive(false);
            var a = new GameObject("bone").transform; a.SetParent(firstRoot.transform, false);
            var b = new GameObject("bone").transform; b.SetParent(secondRoot.transform, false);
            var keyA = Key(); keyA.UseSecondMotion = false;
            var keyB = new LiveTimelineKeyCharaMotionData { frame = 0, playFrameLength = 600, playSpeed = 1, isMotionHeadFrameAll = true,
                clip = clips["3d/Motion/Event/Body/Type00/anm_eve_type00_first_S"] };
            var keysA = new LiveTimelineKeyCharaMotionSeqDataList(); keysA.Add(keyA);
            var keysB = new LiveTimelineKeyCharaMotionSeqDataList(); keysB.Add(keyB);
            sheet.charaMotSeqList = new List<LiveTimelineCharaMotSeqData> {
                new LiveTimelineCharaMotSeqData { keys = keysA }, new LiveTimelineCharaMotSeqData { keys = keysB } };
            var first = new LiveNativeMotionSequence(0, .5f, new[] { firstRoot.transform }, library) { SystemMotion = motion };
            var second = new LiveNativeMotionSequence(1, .5f, new[] { secondRoot.transform }, library);
            SetPrivate(control, "_nativeMotionSequences", new[] { first, second });
            SetPrivate(control, "_nativeMotionGroupIndices", new[] { 0, 1 });
            int resets = 0, accepted = 0, boundaries = 0;
            control.OnNativeSystemTextSubMotionFrame += (slot, frame) => { Assert.That(slot, Is.Zero); accepted++; };
            control.OnNativeSystemTextReset += slot => { Assert.That(slot, Is.Zero); resets++; };
            control.OnNativeBodyMotionsSampled += () => {
                boundaries++; Assert.That(accepted, Is.GreaterThan(0));
                Assert.That(a.localPosition.x, Is.EqualTo(.5f).Within(.00001f));
                Assert.That(b.localPosition.x, Is.EqualTo(.5f).Within(.00001f));
            };
            using (control.BindNativeSystemTextProducer(0, motion))
            {
                control.AlterUpdate_CharaMotionSequence(.5f); Assert.That(boundaries, Is.EqualTo(1));
                first.SetKeys(keysB); first.Sample(30, .5f, 60f, null); Assert.That(resets, Is.EqualTo(1));
                first.SetKeys(keysA); first.Sample(30, .5f, 60f, null); first.Sample(900, 15f, 60f, null);
                Assert.That(resets, Is.EqualTo(2));
                first.Sample(30, .5f, 60f, null); control.SelectWorksheet(0); Assert.That(resets, Is.EqualTo(3));
                first.Sample(30, .5f, 60f, null); control.ReleaseNativeMotionSequences(); Assert.That(resets, Is.EqualTo(4));
                Assert.That(firstRoot.GetComponents<Animation>(), Is.Empty); Assert.That(secondRoot.GetComponents<Animation>(), Is.Empty);
            }
        }
        [Test] public void CentralReleaseDetachesEveryProducerWhenOneResetConsumerThrows()
        {
            var control = Control(out _); var root = new GameObject("reset failure actor"); root.SetActive(false); owned.Add(root);
            var sequence = new LiveNativeMotionSequence(2, .5f, new[] { root.transform }, library) { SystemMotion = motion };
            var subscriptions = (List<IDisposable>)control.GetType().GetField("_nativeSystemTextSubscriptions", Private).GetValue(control);
            subscriptions.Add(control.BindNativeSystemTextProducer(2, motion));
            control.OnNativeSystemTextSubMotionFrame += (slot, frame) => { };
            control.OnNativeSystemTextReset += slot => throw new InvalidOperationException("expected reset failure");
            SetPrivate(control, "_nativeMotionSequences", new[] { sequence });
            motion.Sample(Key(), 0f, 0f, 0);
            Assert.Throws<AggregateException>(() => control.ReleaseNativeMotionSequences());
            Assert.That(subscriptions, Is.Empty); Assert.That(root.GetComponents<Animation>(), Is.Empty);
            int legacy = 0; motion.SubMotion += (a, b, c, d, e) => legacy++;
            motion.Sample(Key(), 0f); Assert.That(legacy, Is.EqualTo(1));
            Assert.DoesNotThrow(control.ReleaseNativeMotionSequences);
        }

        [Test] public void SequenceResetsOnceOnNoKeyOrdinaryMotionSheetChangeAndDispose()
        {
            var root = new GameObject("model"); root.SetActive(false); owned.Add(root);
            var bone = new GameObject("bone"); bone.transform.SetParent(root.transform, false);
            int resets = 0; var frames = new List<LiveNativeSystemTextFrame>();
            motion.SubMotionReset += () => resets++; motion.SubMotionFrame += frames.Add;
            var system = Key(); system.playFrameLength = 2; system.isMotionHeadFrameAll = false;
            system.motionHeadFrameSeparetes = new int[LiveCharaSlots.Count]; system.motionHeadFrameSeparetes[1] = 19;
            var ordinary = new LiveTimelineKeyCharaMotionData { frame = 3, playFrameLength = 2, playSpeed = 1, clip = clips["3d/Motion/Event/Body/Type00/anm_eve_type00_first_S"] };
            var keys = new LiveTimelineKeyCharaMotionSeqDataList(); keys.Add(system); keys.Add(ordinary);
            var sequence = new LiveNativeMotionSequence(1, .5f, new[] { root.transform }, library) { SystemMotion = motion };
            try
            {
                sequence.SetKeys(keys); sequence.Sample(0, 0f, 60f, null);
                Assert.That(frames[0].MotionHeadFrame, Is.EqualTo(19));
                sequence.Sample(3, 3f / 60f, 60f, null); Assert.That(resets, Is.EqualTo(1));
                sequence.Sample(4, 4f / 60f, 60f, null); Assert.That(resets, Is.EqualTo(1));
                sequence.Sample(0, 0f, 60f, null); sequence.Sample(7, 7f / 60f, 60f, null);
                Assert.That(resets, Is.EqualTo(2));
                sequence.Sample(0, 0f, 60f, null); sequence.SetKeys(new LiveTimelineKeyCharaMotionSeqDataList());
                Assert.That(resets, Is.EqualTo(3));
                sequence.SetKeys(keys); sequence.Sample(0, 0f, 60f, null); sequence.Dispose();
                Assert.That(resets, Is.EqualTo(4));
            }
            finally { sequence.Dispose(); }
        }
    }
}
