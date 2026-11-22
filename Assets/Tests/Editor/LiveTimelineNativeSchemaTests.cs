using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using Gallop.Live.Cutt;
using NUnit.Framework;
using Channel = Gallop.Live.Cutt.LiveTimelineDefine.LiveTimelineKeyDataType;

// Schema-only tests. The frozen fixture was extracted from fully qualified Gallop metadata
// and original son1082 bundle typetrees, not from these C# declarations. It records SHA-256s.
// Passing these tests does not prove high-slot runtime dispatch or all-channel playback.
public class LiveTimelineNativeSchemaTests
{
    public class NativeMember { public string name; public int value; public int line; }
    public class NativeEnum
    {
        public string nativeType, runtimeType, underlyingType;
        public int typeDefIndex;
        public NativeMember[] members, portAliases;
    }
    public class Source { public string path, sha256; }
    public class Bundle { public string sourceSha256, decodedSha256, scriptType; }
    public class FormationSlot { public string field, nativeType; public int actorIndex, keyCount; }
    public class FootLightArray { public string field; public int length; }
    public class SerializedField
    {
        public string typeTreePath, nativeType, runtimeType, field, runtimeFieldType;
        public int byteSize;
    }
    public class KeyLayout { public string runtimeType; public string[] nativeFieldNames; }
    public class Fixture
    {
        public Source source;
        public NativeEnum[] enums;
        public Bundle[] bundles;
        public FormationSlot[] formationSlots;
        public FootLightArray[] footLightArrays;
        public SerializedField[] serializedFields;
        public KeyLayout[] keyLayouts;
        public int[] motionSequenceIndices, effectOwners, globalLightMasks;
    }

    private static readonly Lazy<Fixture> Reference = new Lazy<Fixture>(ReadFixture);

    private static Fixture ReadFixture()
    {
        // Pure managed parsing permits the same schema tests to run offline without Unity.
        // Unity normally uses the project root; ancestor lookup also supports a test build folder.
        foreach (string start in new[] { TestContext.CurrentContext.TestDirectory, Directory.GetCurrentDirectory() })
        {
            for (var dir = new DirectoryInfo(start); dir != null; dir = dir.Parent)
            {
                string path = Path.Combine(dir.FullName, "Assets/Tests/Editor/Fixtures/LiveTimelineNativeSchema.json");
                if (!File.Exists(path)) continue;
                using (var stream = File.OpenRead(path))
                    return (Fixture)new DataContractJsonSerializer(typeof(Fixture)).ReadObject(stream);
            }
        }
        throw new FileNotFoundException("LiveTimelineNativeSchema.json was not found under the project root.");
    }

    private static Type Resolve(string name)
    {
        if (name == typeof(int).FullName) return typeof(int);
        return typeof(LiveCharaPosition).Assembly.GetType(name, true);
    }

    private static NativeEnum Native(string name)
    {
        return Reference.Value.enums.Single(e => e.nativeType == "Gallop.Live.Cutt." + name);
    }

    public static IEnumerable<TestCaseData> NativeOrdinals()
    {
        foreach (var definition in Reference.Value.enums)
            foreach (var member in definition.members)
                yield return new TestCaseData(definition.runtimeType, member.name, member.value)
                    .SetName(definition.nativeType + "." + member.name + "_NativeOrdinal");
    }

    [TestCaseSource(nameof(NativeOrdinals))]
    public void EveryNativeFieldMatchesMetadata(string typeName, string name, int expected)
    {
        Type type = Resolve(typeName);
        Assert.That(Enum.IsDefined(type, name), Is.True, typeName + "." + name);
        Assert.That(Convert.ToInt32(Enum.Parse(type, name)), Is.EqualTo(expected));
    }

    [Test]
    public void NamesAndInt32TypesAreExactApartFromDocumentedPortAliases()
    {
        foreach (var definition in Reference.Value.enums)
        {
            Type type = Resolve(definition.runtimeType);
            Assert.That(Enum.GetUnderlyingType(type).FullName, Is.EqualTo(definition.underlyingType));
            var expected = definition.members.Concat(definition.portAliases).ToArray();
            CollectionAssert.AreEquivalent(expected.Select(m => m.name), Enum.GetNames(type));
            foreach (var alias in definition.portAliases)
                Assert.That(Convert.ToInt32(Enum.Parse(type, alias.name)), Is.EqualTo(alias.value));
        }
        Assert.That(typeof(LiveCharaPositionFlag).IsDefined(typeof(FlagsAttribute), false), Is.True);
    }

    // Named source: D:/il2cppdumper/_dump_oct/artifacts/dump.cs,
    // SHA-256 9fbb8a250fe9fc393d03d23a32f7efb7351407da8f892b4b7979caf334bddc75.
    // Attribute enum: TypeDefIndex 28334, lines 1097904–1097911.
    // Facial constants: TypeDefIndex 28396, lines 1099967–1099973.
    [Test]
    public void KeyAttributeContainsExactlyNativeCommonInt32Flags()
    {
        Type type = typeof(LiveTimelineKeyAttribute);
        Assert.That(Enum.GetUnderlyingType(type), Is.EqualTo(typeof(int)));
        Assert.That(type.IsDefined(typeof(FlagsAttribute), false), Is.True);
        CollectionAssert.AreEquivalent(new[]
        {
            "Disable", "CameraDelayEnable", "CameraDelayInherit", "KeyCommonBitMask"
        }, Enum.GetNames(type));
        Assert.That((int)LiveTimelineKeyAttribute.Disable, Is.EqualTo(1));
        Assert.That((int)LiveTimelineKeyAttribute.CameraDelayEnable, Is.EqualTo(2));
        Assert.That((int)LiveTimelineKeyAttribute.CameraDelayInherit, Is.EqualTo(4));
        Assert.That((int)LiveTimelineKeyAttribute.KeyCommonBitMask, Is.EqualTo(32768));
        Assert.That(typeof(LiveTimelineKey).GetField("attribute").FieldType, Is.EqualTo(type));
    }

    [Test]
    public void FacialFlagsRemainNativeChannelConstants()
    {
        Assert.That(LiveTimelineKeyFacialEffectData.kAttrCheek, Is.EqualTo(65536));
        Assert.That(LiveTimelineKeyFacialEffectData.kAttrTeary, Is.EqualTo(131072));
        Assert.That(LiveTimelineKeyFacialEffectData.kAttrTearful, Is.EqualTo(262144));
        Assert.That(LiveTimelineKeyFacialEffectData.kAttrTeardrop, Is.EqualTo(524288));
        Assert.That(LiveTimelineKeyFacialEffectData.kAttrMangame, Is.EqualTo(2097152));
        Assert.That(LiveTimelineKeyFacialEffectData.kAttrFaceShadow, Is.EqualTo(4194304));
        Assert.That(LiveTimelineKeyFacialEffectData.kAttrFaceShadowVisible, Is.EqualTo(8388608));
        foreach (string name in new[]
        {
            "kAttrCheek", "kAttrTeary", "kAttrTearful", "kAttrTeardrop",
            "kAttrMangame", "kAttrFaceShadow", "kAttrFaceShadowVisible"
        })
        {
            var field = typeof(LiveTimelineKeyFacialEffectData).GetField(name);
            Assert.That(field, Is.Not.Null, name);
            Assert.That(field.FieldType, Is.EqualTo(typeof(int)), name);
            Assert.That(field.IsLiteral && field.IsStatic, Is.True, name + " must not become a serialized field");
        }
    }

    [Test]
    public void CombinedCommonAndFacialAttributeBitsSurviveUnityJsonRoundtrip()
    {
        int common = (int)(LiveTimelineKeyAttribute.Disable | LiveTimelineKeyAttribute.CameraDelayEnable
            | LiveTimelineKeyAttribute.CameraDelayInherit | LiveTimelineKeyAttribute.KeyCommonBitMask);
        int facial = LiveTimelineKeyFacialEffectData.kAttrCheek | LiveTimelineKeyFacialEffectData.kAttrTeary
            | LiveTimelineKeyFacialEffectData.kAttrTearful | LiveTimelineKeyFacialEffectData.kAttrTeardrop
            | LiveTimelineKeyFacialEffectData.kAttrMangame | LiveTimelineKeyFacialEffectData.kAttrFaceShadow
            | LiveTimelineKeyFacialEffectData.kAttrFaceShadowVisible;
        int combined = common | facial;
        var original = new LiveTimelineKeyFacialEffectData { attribute = (LiveTimelineKeyAttribute)combined };
        var restored = UnityEngine.JsonUtility.FromJson<LiveTimelineKeyFacialEffectData>(
            UnityEngine.JsonUtility.ToJson(original));
        Assert.That(restored, Is.Not.Null);
        Assert.That((int)restored.attribute, Is.EqualTo(combined));
        Assert.That((int)restored.attribute & facial, Is.EqualTo(facial), "Do not mask off subclass bits");
        Assert.That((int)restored.attribute & common, Is.EqualTo(common));
    }

    [Test]
    public void FixtureRetainsNativeProvenance()
    {
        Assert.That(Reference.Value.source.sha256,
            Is.EqualTo("9fbb8a250fe9fc393d03d23a32f7efb7351407da8f892b4b7979caf334bddc75"));
        Assert.That(Reference.Value.source.path.Replace('\\', '/'), Does.EndWith("_dump_oct/artifacts/dump.cs"));
        foreach (var bundle in Reference.Value.bundles)
        {
            Assert.That(bundle.sourceSha256, Does.Match("^[0-9a-f]{64}$"));
            Assert.That(bundle.decodedSha256, Does.Match("^[0-9a-f]{64}$"));
            Assert.That(bundle.scriptType, Does.StartWith("Gallop.Live.Cutt."));
        }
    }

    [Test]
    public void TwentyActorsHaveDistinctPositionsButContiguousMaskBits()
    {
        var positions = Native("LiveCharaPosition").members.Where(m => m.name.StartsWith("Place")).ToArray();
        var flags = Native("LiveCharaPositionFlag").members.ToDictionary(m => m.name, m => m.value);
        Assert.That(positions.Length, Is.EqualTo(Reference.Value.formationSlots.Length));
        Assert.That(positions.Length, Is.EqualTo(20));
        CollectionAssert.AllItemsAreUnique(positions.Select(p => p.value).ToArray());
        for (int actorIndex = 0; actorIndex < positions.Length; actorIndex++)
        {
            var position = positions[actorIndex];
            int bit = Convert.ToInt32(Enum.Parse(typeof(LiveCharaPositionFlag), position.name));
            Assert.That(bit, Is.EqualTo(flags[position.name]));
            Assert.That(bit, Is.EqualTo(1 << actorIndex));
            Assert.That((int)LiveCharaPositionFlag.All & bit, Is.EqualTo(bit));
            foreach (var special in new[] { LiveCharaPosition.World, LiveCharaPosition.Camera,
                LiveCharaPosition.Stage, LiveCharaPosition.None })
                Assert.That(position.value, Is.Not.EqualTo((int)special));
        }
    }

    [Test]
    public void HighestActorDoesNotReuseWorldOrCameraAndMasksDoNotShiftEnumOrdinals()
    {
        Assert.That((int)LiveCharaPosition.World, Is.EqualTo(18));
        Assert.That((int)LiveCharaPosition.Camera, Is.EqualTo(19));
        Assert.That((int)LiveCharaPosition.Place19, Is.EqualTo(20));
        Assert.That((int)LiveCharaPosition.Place20, Is.EqualTo(21));
        Assert.That((int)LiveCharaPosition.Stage, Is.EqualTo(22));
        Assert.That((int)LiveCharaPosition.None, Is.EqualTo(-1));
        Assert.That((int)LiveCharaPositionFlag.Place19, Is.EqualTo(1 << 18));
        Assert.That((int)LiveCharaPositionFlag.Place20, Is.EqualTo(1 << 19));
        // A raw enum shift aliases World/Camera to the two highest actor masks. It is NOT
        // a position-to-mask conversion; runtime consumers must translate via actor indices.
        Assert.That(1 << (int)LiveCharaPosition.Place20, Is.Not.EqualTo((int)LiveCharaPositionFlag.Place20));
        Assert.That(1 << (int)LiveCharaPosition.Camera, Is.EqualTo((int)LiveCharaPositionFlag.Place20));
        Assert.That((int)LiveCharaPosition.Max, Is.EqualTo(18), "Legacy alias must not become actor count");
        Assert.That((int)LiveCharaPosition.CharacterMax, Is.EqualTo(17), "Legacy alias must not move");
    }

    [Test]
    public void AggregateMasksContainExactlyTheirNativeActors()
    {
        int all = Native("LiveCharaPositionFlag").members.Where(m => m.name.StartsWith("Place"))
            .Aggregate(0, (mask, member) => mask | member.value);
        Assert.That(all, Is.EqualTo(1048575));
        Assert.That((int)LiveCharaPositionFlag.All, Is.EqualTo(all));
        Assert.That((int)LiveCharaPositionFlag.Back, Is.EqualTo(all & ~7));
        Assert.That((int)LiveCharaPositionFlag.Other, Is.EqualTo(all & ~1));
        Assert.That((int)LiveCharaPositionFlag.Side, Is.EqualTo(6));
        Assert.That(LiveCharaPositionFlag_Helper.Everyone, Is.EqualTo(LiveCharaPositionFlag.All));
        Assert.That((LiveCharaPositionFlag.All & LiveCharaPositionFlag.Place20), Is.EqualTo(LiveCharaPositionFlag.Place20));
    }

    [Test]
    public void ChannelFixtureCoversEveryOrdinalThroughNativeMax()
    {
        int max = (int)Channel.Max;
        Assert.That(max, Is.EqualTo(119));
        CollectionAssert.AreEqual(Enumerable.Range(0, max + 1),
            Native("LiveTimelineKeyDataType").members.Select(m => m.value));
        Assert.That(Channel.CharaMotionSequence, Is.EqualTo(Channel.CharaMotionSequecne));
        Assert.That(typeof(Channel).DeclaringType, Is.EqualTo(typeof(LiveTimelineDefine)),
            "Do not relocate the port enum and change existing managed/serialized field types");
        Assert.That(typeof(LiveTimelineKey).GetField("dataType").FieldType, Is.EqualTo(typeof(Channel)));
    }

    [Test]
    public void FormationCarrierKeepsAllTwentyNamedListsInNativeActorOrder()
    {
        var data = new LiveTimelineFormationOffsetData();
        var slots = Reference.Value.formationSlots;
        foreach (var slot in slots)
        {
            var field = typeof(LiveTimelineFormationOffsetData).GetField(slot.field);
            Assert.That(field, Is.Not.Null, slot.field);
            Assert.That(field.FieldType.Name, Is.EqualTo(slot.nativeType));
            Assert.That(slot.keyCount, Is.GreaterThan(0), "This must be authored source evidence");
            field.SetValue(data, new LiveTimelineKeyFormationOffsetDataList());
        }
        var ordered = data.Init();
        Assert.That(ordered.Count, Is.EqualTo(slots.Length));
        foreach (var slot in slots)
            Assert.That(ordered[slot.actorIndex], Is.SameAs(typeof(LiveTimelineFormationOffsetData)
                .GetField(slot.field).GetValue(data)), slot.field);
        Assert.That(ordered[18], Is.SameAs(data.place19Keys));
        Assert.That(ordered[19], Is.SameAs(data.place20Keys));
    }

    [Test]
    public void FootLightParallelArraysKeepOriginalTwentyActorCapacity()
    {
        var key = new LiveTimelineKeyCharaFootLightData();
        Assert.That(LiveTimelineKeyCharaFootLightData.LENGTH, Is.EqualTo(Reference.Value.formationSlots.Length));
        foreach (var expected in Reference.Value.footLightArrays)
        {
            var actual = (Array)typeof(LiveTimelineKeyCharaFootLightData).GetField(expected.field).GetValue(key);
            Assert.That(actual.Length, Is.EqualTo(expected.length), expected.field);
            Assert.That(actual.Length, Is.EqualTo(Reference.Value.formationSlots.Length));
            Assert.DoesNotThrow(() => actual.GetValue(actual.Length - 1));
        }
        Assert.That(key.lightColor.Length - 1, Is.EqualTo(19), "Actor index, not Place20 enum ordinal");
    }

    [Test]
    public void AuthoredMotionGroupsIncludeTheHighestActorMask()
    {
        int[] indices = Reference.Value.motionSequenceIndices;
        var settings = new LiveTimelineCharacterSettings { motionSequenceIndices = indices };
        Assert.That(indices.Length, Is.EqualTo(Reference.Value.formationSlots.Length));
        foreach (int group in indices.Distinct())
        {
            int expected = 0;
            for (int i = 0; i < indices.Length; i++)
                if (indices[i] == group) expected |= 1 << i;
            Assert.That(settings.GetCharacterFlagFromMotionSequenceIndex(group), Is.EqualTo(expected));
        }
        int highest = settings.GetCharacterFlagFromMotionSequenceIndex(indices[indices.Length - 1]);
        Assert.That(highest & (int)LiveCharaPositionFlag.Place20, Is.EqualTo((int)LiveCharaPositionFlag.Place20));
    }

    [Test]
    public void OriginalTypetreeIntegersRetainExistingManagedFieldTypes()
    {
        foreach (var expected in Reference.Value.serializedFields)
        {
            var field = Resolve(expected.runtimeType).GetField(expected.field);
            Assert.That(field, Is.Not.Null, expected.typeTreePath);
            Assert.That(expected.nativeType, Is.EqualTo("int"), expected.typeTreePath);
            Assert.That(expected.byteSize, Is.EqualTo(sizeof(int)), expected.typeTreePath);
            Assert.That(field.FieldType, Is.EqualTo(Resolve(expected.runtimeFieldType)), expected.typeTreePath);
            var wireType = field.FieldType.IsEnum ? Enum.GetUnderlyingType(field.FieldType) : field.FieldType;
            Assert.That(wireType, Is.EqualTo(typeof(int)), expected.typeTreePath);
        }
        // Native channel identity is a getter, not a serialized dataType field. The port's
        // existing field remains a port field; no numeric remapping of old saved assets occurs here.
        foreach (var layout in Reference.Value.keyLayouts)
            CollectionAssert.DoesNotContain(layout.nativeFieldNames, "dataType", layout.runtimeType);
    }

    [Test]
    public void LegacySubsetMasksAndWorldOwnersAreNotReinterpretedAsNewActors()
    {
        CollectionAssert.Contains(Reference.Value.effectOwners, (int)LiveCharaPosition.World);
        CollectionAssert.Contains(Reference.Value.globalLightMasks, 262143); // Authored 18-actor subset.
        CollectionAssert.Contains(Reference.Value.globalLightMasks, (int)LiveCharaPositionFlag.All);
        var legacySubset = (LiveCharaPositionFlag)262143;
        Assert.That(legacySubset, Is.Not.EqualTo(LiveCharaPositionFlag.All));
        Assert.That((int)(legacySubset & (LiveCharaPositionFlag.Place19 | LiveCharaPositionFlag.Place20)), Is.EqualTo(0));
        foreach (int mask in Reference.Value.globalLightMasks)
            Assert.That((int)(LiveCharaPositionFlag)mask, Is.EqualTo(mask));
    }
}
