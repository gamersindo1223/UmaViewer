using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Gallop.Live;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;
using Column = UmaViewer.Fidelity.Tests.LiveNativeRosterCueTests.Column;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveNativeRosterContextTests
    {
        static byte[] Utf(string name,params Column[] columns)=>LiveNativeRosterCueTests.Utf(name,columns);
        internal static LiveNativeRosterAudioContext Context(string label="authored_label")
            =>LiveNativeRosterAudioContext.FromAcf(Utf("Header",
                new Column("SelectorTable",11,Utf("Selector",new Column("Name",10,"BGM_Selector"),
                    new Column("NumLabels",2,(ushort)1),new Column("LabelStartIndex",2,(ushort)0),new Column("GlobalLabelIndex",2,(ushort)0))),
                new Column("StringValueTable",11,Utf("StringValues",new Column("StringValue",10,label)))));
        static DataRow Row(params object[] fields)=>LiveModelPlanTests.Row(fields);
        static byte[] BE(params float[] values)=>values.SelectMany(value=>BitConverter.GetBytes(value).Reverse()).ToArray();
        static byte[] Note()=>new byte[]{7,0xd0,4,0,2,0,0,0,0,0};

        [Test]
        public void AcfLabelMappingUsesTableNamesNotHardcodedSuffixOrAssetOrder()
        {
            var context=Context("different_native_label");
            Assert.That(context.SelectorLabel(0),Is.Empty);
            Assert.That(context.SelectorLabel(1),Is.EqualTo("different_native_label"));
            Assert.Throws<InvalidDataException>(()=>context.SelectorLabel(2));
            Assert.That(context.HasShuffle,Is.False);
        }
        [Test]
        public void NativeShuffleCopiesRawPoolAndUsesReverseFisherYatesBounds()
        {
            int[] original={9,3,7,1};var calls=new List<int>();
            var context=Context().WithNativeShuffle(original,(min,max)=>{Assert.That(min,Is.Zero);calls.Add(max);return 0;});
            Assert.That(calls,Is.EqualTo(new[]{4,3,2}));
            Assert.That(context.ShuffledCharacterIds,Is.EqualTo(new[]{3,7,1,9}));
            Assert.That(original,Is.EqualTo(new[]{9,3,7,1}));
            Assert.Throws<ArgumentOutOfRangeException>(()=>Context().WithNativeShuffle(original,(min,max)=>max));
        }
        [Test]
        public void ExplicitRawShuffleSelectsEligibleNonexcludedSingerNeverAvailableAsset()
        {
            var policy=LiveNativeVocalPolicy.FromRows(Row("music_id",7331,"song_chara_type",2),
                new[]{Row("music_id",7331,"chara_id",1077),Row("music_id",7331,"chara_id",1088)},
                new[]{Row("id",1001,"start_date",0L),Row("id",1077,"start_date",0L),Row("id",1088,"start_date",0L)},1);
            var actor=LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(),new LiveModelDataSource(
                new[]{LiveModelPlanTests.Dress()},new[]{LiveModelPlanTests.Chara()},LiveModelPlanTests.BaseAssets()));
            var assets=new Dictionary<string,UmaDatabaseEntry>();
            var resources=LiveResourceResolver.Resolve(LiveSettingsParser.Parse("id,type,param1\n"),7331,new LiveResourceIndex(assets.Keys),new LiveResourceContext(true));
            var context=Context().WithShuffledCharacters(new[]{1001,1077,1088},"captured native order");
            var plan=LiveNativeVocalResolver.Resolve(resources,new[]{actor,actor},2,policy,assets,_=>false,context:context);
            Assert.That(plan.Vocals.Select(v=>v.VocalCharacterId),Is.EqualTo(new[]{1077,1088}));
            Assert.That(plan.IsReady,Is.False,"Missing exact banks remain blocked; eligibility does not seek another asset.");
        }
        [Test]
        public void CueSelectorRequiresAndConsumesExactAcfContext()
        {
            var strings=Utf("StringValues",new Column("StringValue",10,"BGM_Selector"));
            // One-row fixture addresses one string for both fields; use a valid authored selector label
            // equal to BGM_Selector to test IDs through the table, not a guessed label suffix.
            var commands=new byte[]{0,100,4,0,0,0,0};
            var bytes=LiveNativeRosterCueTests.Header("fixture",Note(),mode:8,trackCommands:commands,strings:strings);
            Assert.That(LiveNativeRosterCueProgram.Read(bytes).IsSupported,Is.False);
            var program=LiveNativeRosterCueProgram.Read(bytes,Context("BGM_Selector"));
            Assert.That(program.Issues,Is.Empty);
            Assert.That(program.Notes.Single().SelectorLabel,Is.EqualTo("BGM_Selector"));
        }
        [Test]
        public void NativeGraphVersionChangesDestinationEncodingNotAuthoredValues()
        {
            byte[] controls=BE(0,1000);byte[] curve={0,100,0,100};
            var old=LiveNativeRosterAudioGraph.Read(1,0x01400000,controls,new byte[]{0,0,0x27,0x10},curve);
            var modern=LiveNativeRosterAudioGraph.Read(1,0x01410100,controls,BE(0,1),curve);
            foreach(float time in new[]{-10f,0,250,500,1000,2000})Assert.That(old.Sample(time),Is.EqualTo(modern.Sample(time)));
            Assert.That(old.Sample(250),Is.EqualTo(0.25f));
            Assert.Throws<InvalidDataException>(()=>LiveNativeRosterAudioGraph.Read(1,0x01410100,controls,new byte[]{0,0,0x27,0x10},curve));
        }
        [Test]
        public void ExplicitGraphCurveBlobPreservesNativeLinearBranchDespiteNonzeroMode()
        {
            var graph=LiveNativeRosterAudioGraph.Read(1,0x01400000,BE(0,1000),new byte[]{0,0,0x27,0x10},new byte[]{0,100,3,100});
            Assert.That(graph.AuthoredCurveModes[1],Is.EqualTo(3));
            Assert.That(graph.Sample(250),Is.EqualTo(0.25f));
            Assert.That(LiveNativeRosterAudioGraph.Curve(3,0.25f,1),Is.EqualTo(0.15625f));
        }
        [TestCase(0,0.25f)] [TestCase(1,0.0625f)] [TestCase(2,0.4375f)] [TestCase(3,0.15625f)] [TestCase(4,0.375f)]
        public void NativeEnvelopeCurveModesUseDecodedPolynomial(int mode,float expected)
        {
            Assert.That(LiveNativeRosterAudioGraph.Curve(mode,0.25f,1),Is.EqualTo(expected).Within(0.000001f));
            var envelope=new LiveNativeRosterAudioEnvelope(1000,mode,1);
            Assert.That(envelope.AttackAt(250),Is.EqualTo(expected).Within(0.000001f));
            Assert.That(envelope.ReleaseAt(250),Is.EqualTo(1-expected).Within(0.000001f));
        }
        [Test]
        public void NativeEmptyAttachedAisacDoesNotInventModulationOrRequireGraphTable()
        {
            var aisac=Utf("Aisac",new Column("GraphIndexes",11,Array.Empty<byte>()));
            var metadata=LiveNativeRosterCueTests.Header("fixture",Note(),aisacs:aisac,trackAisacRefs:new byte[]{0,0});
            var program=LiveNativeRosterCueProgram.Read(metadata);
            Assert.That(program.IsSupported,Is.True);Assert.That(program.Notes.Single().VolumeGraphs,Is.Empty);
        }
        [Test]
        public void NativeTimeAisacReachesPerNoteVolumeConsumer()
        {
            var graph=Utf("Graph",new Column("Type",2,(ushort)1),new Column("Controls",11,BE(0,1000)),
                new Column("Destinations",11,new byte[]{0,0,0x27,0x10}),new Column("Curve",11,new byte[]{0,100,0,100}));
            var aisac=Utf("Aisac",new Column("GraphIndexes",11,new byte[]{0,0}),new Column("Type",0,(byte)1),
                new Column("ControlType",0,(byte)2),new Column("RandomRange",8,0f),new Column("AutoModulationIndex",2,ushort.MaxValue));
            var bytes=LiveNativeRosterCueTests.Header("fixture",Note(),aisacs:aisac,graphs:graph,trackAisacRefs:new byte[]{0,0});
            var program=LiveNativeRosterCueProgram.Read(bytes);
            Assert.That(program.Issues,Is.Empty);Assert.That(program.Notes.Single().GainAtMilliseconds(250),Is.EqualTo(0.25f));
        }
        [Test]
        public void ManualAisacUsesDeclaredDefaultNotSongTime()
        {
            LiveNativeRosterCueProgram Read(ushort type, float end, byte flag)
            {
                var graph=Utf("Graph",new Column("Type",2,type),new Column("Controls",11,BE(0,1)),
                    new Column("Destinations",11,BE(0,end)),new Column("Curve",11,new byte[]{0,100,0,100}));
                var aisac=Utf("Aisac",new Column("GraphIndexes",11,new byte[]{0,0}),new Column("Type",0,(byte)0),
                    new Column("ControlType",0,(byte)1),new Column("DefaultControlFlag",0,flag),new Column("DefaultControl",8,.25f),
                    new Column("AutoModulationIndex",2,ushort.MaxValue));
                return LiveNativeRosterCueProgram.Read(LiveNativeRosterCueTests.Header("fixture",Note(),aisacs:aisac,
                    graphs:graph,trackAisacRefs:new byte[]{0,0},version:0x01410100));
            }
            var volume=Read(1,1,1);
            Assert.That(volume.Issues,Is.Empty);
            Assert.That(volume.Notes.Single().GainAtMilliseconds(5000),Is.EqualTo(.25f));
            Assert.That(Read(15,40,1).Notes.Single().PanDegrees,Is.EqualTo(10));
            Assert.That(Read(1,1,0).IsSupported,Is.False);
            Assert.That(Read(2,1,1).IsSupported,Is.False);
        }

        [Test]
        public void NativeEnvelopeCommandsReachAttackAndExplicitNoteOffConsumers()
        {
            byte[] commands={0,36,4,3,0xe8,0,100,0,40,4,3,0xe8,2,100};
            var program=LiveNativeRosterCueProgram.Read(LiveNativeRosterCueTests.Header("fixture",Note(),synthCommands:commands));
            Assert.That(program.Issues,Is.Empty);Assert.That(program.Notes.Single().GainAtMilliseconds(250),Is.EqualTo(0.25f));
            var off=new LiveNativeRosterNoteOff(program);off.Request(new[]{500d});
            Assert.That(off.Gain(0,750),Is.EqualTo(0.5625f));Assert.That(off.Gain(0,1500),Is.Zero);
        }
        [Test]
        public void NativeReleaseOwnsOnlyItsRootAndIsIdempotent()
        {
            var root = new GameObject("NativeAudioOwnedRoot");
            var unrelated = new GameObject("UnrelatedAudioRoot");
            try
            {
                var lifetime = root.AddComponent<LiveNativeRosterAudioLifetime>();
                var source = root.AddComponent<AudioSource>();
                var clip = AudioClip.Create("SilentOwnedClip", 16, 1, 48000, false);
                source.clip = clip; lifetime.Own(clip);
                var program = LiveNativeRosterCueProgram.Read(LiveNativeRosterCueTests.Header("fixture", Note()));
                var sound = new UmaViewerAudio.CuteAudioSource { sourceList = new List<AudioSource> { source } };
                const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                typeof(UmaViewerAudio.CuteAudioSource).GetField("NativeProgram", flags).SetValue(sound, program);
                typeof(UmaViewerAudio.CuteAudioSource).GetField("NativeLifetime", flags).SetValue(sound, lifetime);
                typeof(UmaViewerAudio.CuteAudioSource).GetField("NativeRoot", flags).SetValue(sound, root);
                UmaViewerAudio.Release(sound); UmaViewerAudio.Release(sound);
                Assert.That(sound.sourceList, Is.Empty);
                Assert.That(lifetime == null, Is.True);
                Assert.That(clip == null, Is.True);
                Assert.That(unrelated, Is.Not.Null);
            }
            finally { if (root) Object.DestroyImmediate(root); if (unrelated) Object.DestroyImmediate(unrelated); }
        }

        [Test]
        public void PrimaryDressChoicesUseLiveOwnershipAndActorGeometryWithoutIcons()
        {
            var common = LiveModelPlanTests.Dress(31);
            common["body_shape"] = 1;
            common["use_gender"] = 1;
            var disabled = LiveModelPlanTests.Dress(32);
            disabled["use_live"] = 0;
            var data = new LiveModelDataSource(new[] { common, disabled,
                LiveModelPlanTests.Dress(500001, 101, 2, owner: 1001),
                LiveModelPlanTests.Dress(500002, 101, 2, owner: 1002) },
                new[] { LiveModelPlanTests.Chara() }, LiveModelPlanTests.BaseAssets(),
                new[] { Row("mob_id", 1001, "sex", 2) });
            var choices = LiveNativeRosterUi.PrimaryDressChoices(new CharaEntry { Id = 1001 }, data);
            Assert.That(choices, Is.EquivalentTo(new[] { (31, "0006_00_04"), (500001, "02") }));
            var mob = LiveNativeRosterUi.PrimaryDressChoices(new CharaEntry { Id = 1001, IsMob = true }, data);
            Assert.That(mob, Is.EqualTo(new[] { (31, "0006_00_05") }));
        }

        [Test]
        public void SharedBodyRequiresExplicitDressAndHeadEditRetainsThatId()
        {
            var data = new LiveModelDataSource(new[] { LiveModelPlanTests.Dress(), LiveModelPlanTests.Dress(81) },
                new[] { LiveModelPlanTests.Chara() }, LiveModelPlanTests.BaseAssets("3d/chara/head/chr1001_02/pfb_chr1001_02"));
            var character = new CharaEntry { Id = 1001 };
            var choices = LiveNativeRosterUi.PrimaryDressChoices(character, data).ToArray();
            Assert.That(choices, Is.EquivalentTo(new[] { (7, "0006_00_00"), (81, "0006_00_00") }));
            var go = new GameObject("ExplicitDressEdit");
            try
            {
                var selector = go.AddComponent<LiveCharacterSelect>();
                var choice = choices.Single(c => c.DressId == 81);
                Assert.Throws<InvalidOperationException>(() => LiveNativeRosterUi.ResolvePrimaryEdit(selector, character, choice.CostumeId, null, null, data));
                Assert.Throws<InvalidOperationException>(() => LiveNativeRosterUi.ResolvePrimaryEdit(selector, character, choice.CostumeId, null, 99, data));
                var selected = LiveNativeRosterUi.ResolvePrimaryEdit(selector, character, choice.CostumeId, null, choice.DressId, data);
                selector.SetNative(character, selected);
                Assert.That(selector.OriginalDressId, Is.EqualTo(81));
                var head = LiveNativeRosterUi.ResolvePrimaryEdit(selector, character, selector.CostumeId, "02", selector.OriginalDressId, data);
                Assert.That(head.Models[0].DressId, Is.EqualTo(81));
                Assert.That(head.Models[0].HeadCostumeId, Is.EqualTo("02"));
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void PrimaryEditPreservesSecondOutfitVocalAndDoesNotMutateSourceOnFailure()
        {
            var data=new LiveModelDataSource(new[]{LiveModelPlanTests.Dress()},new[]{LiveModelPlanTests.Chara()},LiveModelPlanTests.BaseAssets());
            var actor=LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(second:7,secondColor:3,vocal:1077),data);
            var go=new GameObject("AtomicPrimaryEdit");
            try
            {
                var selector=go.AddComponent<LiveCharacterSelect>();var character=new CharaEntry{Id=1001,Name=""};selector.SetNative(character,actor);
                var edited=LiveNativeRosterUi.ResolvePrimaryEdit(selector,character,actor.Models[0].CostumeId,"00",7,data);
                Assert.That(edited.Context.Selection.DressIds,Is.EqualTo(new[]{7,7}));
                Assert.That(edited.Context.Selection.DressColors,Is.EqualTo(new[]{2,3}));
                Assert.That(edited.Context.VocalCharacterId,Is.EqualTo(1077));
                Assert.Throws<InvalidOperationException>(()=>LiveNativeRosterUi.ResolvePrimaryEdit(selector,character,"not a costume","00",null,data));
                Assert.That(selector.ActorPlan,Is.SameAs(actor));
            }
            finally{Object.DestroyImmediate(go);}
        }
    }
}
