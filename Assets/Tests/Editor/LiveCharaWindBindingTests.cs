using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

// Engine tests for schema + actual timeline event/owner/DynamicBone input binding.
// No assertion here claims native cloth integration or reference-frame equivalence.
public sealed class LiveCharaWindBindingTests
{
    private readonly List<GameObject> objects = new List<GameObject>();
    private readonly List<IDisposable> leases = new List<IDisposable>();
    private readonly List<ScriptableObject> assets = new List<ScriptableObject>();

    [TearDown]
    public void Cleanup()
    {
        for (int i = leases.Count - 1; i >= 0; --i) leases[i].Dispose();
        foreach (var go in objects) if (go != null) Object.DestroyImmediate(go);
        foreach (var asset in assets) if (asset != null) Object.DestroyImmediate(asset);
        leases.Clear(); objects.Clear(); assets.Clear();
    }

    private GameObject Root(string name, bool active = true)
    {
        var go = new GameObject(name); go.SetActive(active); objects.Add(go); return go;
    }

    private DynamicBone Spring(string name)
    {
        var root = Root(name);
        var tip = new GameObject("tip"); tip.transform.SetParent(root.transform, false);
        tip.transform.localPosition = Vector3.forward;
        var spring = root.AddComponent<DynamicBone>();
        spring.m_Root = root.transform;
        spring.m_Gravity = Vector3.zero;
        spring.m_Force = Vector3.zero;
        spring.m_Damping = 1f; spring.m_Elasticity = 0f; spring.m_Stiffness = 0f;
        spring.m_Inert = 0f;
        spring.SetupParticles();
        return spring;
    }

    private static LiveTimelineKeyCharaWindDataList Keys(Vector3 direction, int mask = 7)
    {
        var keys = new LiveTimelineKeyCharaWindDataList();
        keys.thisList.Add(new LiveTimelineKeyCharaWind
        {
            frame = 0, IsEnableWind = true,
            WindParam = new CySpringWindParam { Direction = direction, PartsMask = mask,
                IsEnableHorizontal = true, HorizontalCycle = 1f }
        });
        return keys;
    }

    private CharacterSpringWindBinding Bind(DynamicBone spring, CharacterSpringWindPart part,
        bool vertical = false, bool horizontal = false)
    {
        var binding = new CharacterSpringWindBinding(spring.transform,
            new[] { new CharacterSpringWindBinding.Target(spring, part, 0, 1, vertical, horizontal) });
        leases.Add(binding); return binding;
    }

    private CharacterSpringOwner Own(DynamicBone spring, CharacterSpringWindBinding wind)
    {
        var owner = new CharacterSpringOwner(new[] { spring });
        // A test-only injection avoids loading native assets just to exercise the clock splice.
        typeof(CharacterSpringOwner).GetField("_wind", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(owner, wind);
        leases.Add(owner); return owner;
    }

    private LiveTimelineWorkSheet Sheet()
    {
        var sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        assets.Add(sheet); sheet.enableAtRuntime = true; sheet.charaWind = new LiveTimelineCharaWindData();
        return sheet;
    }

    private static void Vec(Vector3 actual, Vector3 expected)
    {
        Assert.That(Vector3.Distance(actual, expected), Is.LessThan(1e-6f));
    }

    [Test]
    public void NativeConstructorCreatesTwentyIndependentEmptyLists()
    {
        // October LiveTimelineCharaWindData::.ctor0x4E289B0, not a test-only padding rule.
        var data = new LiveTimelineCharaWindData();
        var lists = data.GetKeyListArray();
        Assert.That(lists.Length, Is.EqualTo(20));
        var identities = new HashSet<LiveTimelineKeyCharaWindDataList>();
        for (int i = 0; i < lists.Length; ++i)
        {
            Assert.That(lists[i], Is.Not.Null);
            Assert.That(lists[i].thisList, Is.Empty);
            Assert.That(identities.Add(lists[i]), Is.True);
        }
    }

    [Test]
    public void WorksheetRetainsNativeCompositeListAndInheritedFields()
    {
        var sheet = Sheet();
        EditorJsonUtility.FromJsonOverwrite("{\"charaWind\":{\"centerKeys\":{\"_attribute\":0,\"_playMode\":1," +
            "\"thisList\":[{\"frame\":19,\"attribute\":32769,\"interpolateType\":1,\"easingType\":0," +
            "\"IsEnableWind\":true,\"WindParam\":{\"_partsMask\":4,\"_powerScaleArray\":[2,3,4]," +
            "\"_direction\":{\"x\":3,\"y\":4,\"z\":5},\"_right\":{\"x\":90,\"y\":80,\"z\":70}," +
            "\"_isLocalDirection\":true}}]},\"place20Keys\":{\"thisList\":[{\"frame\":23}]}}}", sheet);
        using (var serialized = new SerializedObject(sheet))
        {
            Assert.That(serialized.FindProperty("charaWind.centerKeys.thisList").arraySize, Is.EqualTo(1));
            Assert.That(serialized.FindProperty("charaWind.place20Keys.thisList").arraySize, Is.EqualTo(1));
        }
        var key = sheet.charaWind.centerKeys.thisList[0];
        Assert.That(key.frame, Is.EqualTo(19));
        Assert.That((int)key.attribute, Is.EqualTo(32769));
        Assert.That(key.interpolateType, Is.EqualTo(LiveCameraInterpolateType.Linear));
        Assert.That(sheet.charaWind.centerKeys.playMode, Is.EqualTo(TimelineKeyPlayMode.LightOnly));
        Assert.That(key.WindParam.PowerScaleArray, Is.EqualTo(new[] { 2f, 3f, 4f }));
        Vec(key.WindParam.Right, new Vector3(90,80,70)); // raw field retained, not property setter recomputation
        Assert.That(key.WindParam.IsLocalDirection, Is.True);
        Assert.That(sheet.charaWind.GetKeyList(19).thisList[0].frame, Is.EqualTo(23));
    }

    [Test]
    public void ListGatesHoldExistingInputButKeyDisableFlagIsNotAListGate()
    {
        var spring = Spring("hold"); var binding = Bind(spring, CharacterSpringWindPart.Body);
        var evaluator = new LiveTimelineCharaWindEvaluator(); var keys = Keys(Vector3.right);
        keys.thisList[0].attribute = LiveTimelineKeyAttribute.Disable;
        binding.Apply(evaluator.Evaluate(keys, 0, 0)); binding.BeforeSolve(0);
        Vec(spring.m_Force, Vector3.right * .005f);
        keys.attribute = LiveTimelineKeyDataListAttr.Disable;
        binding.Apply(evaluator.Evaluate(keys, 20, 1)); binding.BeforeSolve(0);
        Vec(spring.m_Force, Vector3.right * .005f);
        binding.Apply(evaluator.Evaluate(null, 20, 1)); binding.BeforeSolve(0);
        Vec(spring.m_Force, Vector3.right * .005f);
        keys.attribute = 0; keys.thisList[0].IsEnableWind = false;
        binding.Apply(evaluator.Evaluate(keys, 20, 1));
        Vec(spring.m_Force, Vector3.zero);
    }

    [Test]
    public void DispatchUsesCurrentPayloadCopiesItAndNeverConsumesInterpolationWorkspace()
    {
        var spring = Spring("copy"); var binding = Bind(spring, CharacterSpringWindPart.Body);
        var keys = Keys(Vector3.right);
        keys.thisList.Add(new LiveTimelineKeyCharaWind { frame = 20, IsEnableWind = true,
            interpolateType = LiveCameraInterpolateType.Linear,
            WindParam = new CySpringWindParam { Direction = Vector3.forward, PartsMask = 7,
                IsEnableHorizontal = true, HorizontalCycle = 1f } });
        var sample = new LiveTimelineCharaWindEvaluator().Evaluate(keys, 10, 10 / 60f);
        binding.Apply(sample);
        Assert.That(sample.HasSolverBinding, Is.True);
        Assert.That(binding.HasNativeSolverParity, Is.False);
        keys.thisList[0].WindParam.Direction = Vector3.left;
        keys.thisList[0].WindParam.PowerScaleArray[1] = 20f;
        binding.BeforeSolve(0);
        Vec(spring.m_Force, Vector3.right * .005f);
    }

    [Test]
    public void NativePartMaskAndPowerScalesDoNotBroadcastAcrossParts()
    {
        var head = Spring("head"); var body = Spring("body"); var tail = Spring("tail");
        var binding = new CharacterSpringWindBinding(head.transform, new[] {
            new CharacterSpringWindBinding.Target(head, CharacterSpringWindPart.Head,0,1,false,false),
            new CharacterSpringWindBinding.Target(body, CharacterSpringWindPart.Body,0,1,false,false),
            new CharacterSpringWindBinding.Target(tail, CharacterSpringWindPart.Tail,0,1,false,false) });
        leases.Add(binding);
        var keys = Keys(Vector3.forward, 5);
        keys.thisList[0].WindParam.PowerScaleArray = new[] { 2f, 9f, 4f };
        binding.Apply(new LiveTimelineCharaWindEvaluator().Evaluate(keys,0,0)); binding.BeforeSolve(0);
        Vec(head.m_Force, Vector3.forward*.010f); Vec(body.m_Force, Vector3.zero); Vec(tail.m_Force,Vector3.forward*.020f);
    }

    [Test]
    public void NativeDirectionMagnitudeIsNormalizedAndHorizontalVerticalRatesDiffer()
    {
        var p = new CySpringWindParam { Direction = new Vector3(30,40,0), PartsMask=7,
            IsEnableVertical=true, VerticalCycle=1f, PowerScaleArray=new[]{1f,2f,3f} };
        Vec(CharacterSpringWindInput.Evaluate(p, CharacterSpringWindPart.Body, Quaternion.identity,0,0,false,false),
            new Vector3(.010f,.024f,0));
        p.Direction *= 4f;
        Vec(CharacterSpringWindInput.Evaluate(p, CharacterSpringWindPart.Body, Quaternion.identity,0,0,false,false),
            new Vector3(.010f,.024f,0));
    }

    [Test]
    public void LocalDirectionRotatesDirectionAndRecomputesRightFromWorldUp()
    {
        var p = new CySpringWindParam { Direction=Vector3.forward, IsLocalDirection=true, PartsMask=7,
            IsEnableHorizontal=true, HorizontalCycle=1f };
        Vec(CharacterSpringWindInput.Evaluate(p,CharacterSpringWindPart.Head,Quaternion.Euler(0,90,0),0,0,false,false),
            Vector3.right*.005f);
        p.IsEnableVertical=true; p.VerticalCycle=1f; p.VerticalAngleWidth=60f;
        p.IsEnableHorizontal=false; p.Right=Vector3.up; // deliberately not Cross(up,Direction)
        var local=CharacterSpringWindInput.Evaluate(p,CharacterSpringWindPart.Head,Quaternion.Euler(20,90,30),.25f,0,false,false);
        var rotated=Quaternion.Euler(20,90,30)*p.Direction;
        p.IsLocalDirection=false;p.Direction=rotated; // setter reconstructs exactly native local Right
        Vec(CharacterSpringWindInput.Evaluate(p,CharacterSpringWindPart.Head,Quaternion.identity,.25f,0,false,false),local);
        p.Direction=Vector3.forward;p.IsEnableVertical=false;p.IsEnableHorizontal=true;
        Vec(CharacterSpringWindInput.Evaluate(p,CharacterSpringWindPart.Head,Quaternion.Euler(0,90,0),0,0,false,false),
            Vector3.forward*.005f);
    }

    [Test]
    public void ContainerAxesAreAnOrGateNotInventedSteadyBreeze()
    {
        var p=new CySpringWindParam { Direction=Vector3.forward, HorizontalCycle=1f };
        Vec(CharacterSpringWindInput.Evaluate(p,CharacterSpringWindPart.Body,Quaternion.identity,0,0,false,false),Vector3.zero);
        Vec(CharacterSpringWindInput.Evaluate(p,CharacterSpringWindPart.Body,Quaternion.identity,0,0,false,true),Vector3.forward*.005f);
    }

    [Test]
    public void AuthoredRootOrdinalDeterminesPhaseEvenIfEarlierRootIsMissing()
    {
        Assert.That(CharacterSpringWindInput.RootPhase(2,4),Is.EqualTo(Mathf.PI*.25f));
        Assert.Throws<ArgumentOutOfRangeException>(()=>CharacterSpringWindInput.RootPhase(4,4));
        var p=new CySpringWindParam { Direction=Vector3.forward, IsEnableVertical=true, VerticalCycle=1f,
            VerticalAngleWidth=60f };
        Vector3 a=CharacterSpringWindInput.Evaluate(p,CharacterSpringWindPart.Body,Quaternion.identity,0,0,false,false);
        Vector3 b=CharacterSpringWindInput.Evaluate(p,CharacterSpringWindPart.Body,Quaternion.identity,0,
            CharacterSpringWindInput.RootPhase(2,4),false,false);
        Assert.That(Mathf.Abs(b.y-a.y),Is.GreaterThan(1e-5f));
    }

    [Test]
    public void InvalidEnabledAxisDoesNotInventCycleOrPartArrayPadding()
    {
        var p=new CySpringWindParam { Direction=Vector3.forward, IsEnableVertical=true };
        Assert.Throws<NotSupportedException>(()=>CharacterSpringWindInput.Evaluate(p,CharacterSpringWindPart.Head,
            Quaternion.identity,0,0,false,false));
        p.PowerScaleArray=new float[2];
        Assert.Throws<ArgumentException>(()=>CharacterSpringWindInput.Evaluate(p,CharacterSpringWindPart.Head,
            Quaternion.identity,0,0,false,false));
    }

    [TestCase("3d/chara/head/chr1001_00/clothes/pfb_chr1001_00_cloth00",CharacterSpringWindPart.Head)]
    [TestCase("3d/chara/body/bdy0001/clothes/pfb_bdy0001_bust1_cloth00",CharacterSpringWindPart.Head)]
    [TestCase("3d/chara/body/bdy0001/clothes/pfb_bdy0001_cloth00",CharacterSpringWindPart.Body)]
    [TestCase("3d/chara/tail/tail0001_00/clothes/pfb_tail0001_00_cloth00",CharacterSpringWindPart.Tail)]
    public void IndexedLoadRoleResolvesNativeParts(string path,CharacterSpringWindPart expected)
    {
        Assert.That(CharacterSpringWindBinding.PartFromIndexedSource(path),Is.EqualTo(expected));
    }

    [Test]
    public void UnrecognizedIndexedPartIsExplicitlyUnsupported()
    {
        Assert.Throws<NotSupportedException>(()=>CharacterSpringWindBinding.PartFromIndexedSource("arbitrary/tailword"));
    }

    [Test]
    public void EndWindAndDisposeRestoreExistingInputWithoutClaimingNativeMovementWind()
    {
        var spring=Spring("restore"); spring.m_Force=new Vector3(.2f,.3f,.4f);
        var baseline=spring.m_Force; var binding=Bind(spring,CharacterSpringWindPart.Body);
        var evaluator=new LiveTimelineCharaWindEvaluator(); var keys=Keys(Vector3.right);
        binding.Apply(evaluator.Evaluate(keys,0,0)); binding.BeforeSolve(0);
        Vec(spring.m_Force,baseline+Vector3.right*.005f);
        keys.thisList[0].IsEnableWind=false; binding.Apply(evaluator.Evaluate(keys,1,1/60f));
        Vec(spring.m_Force,baseline);
        keys.thisList[0].IsEnableWind=true; binding.Apply(evaluator.Evaluate(keys,2,2/60f));binding.BeforeSolve(0);
        binding.Dispose();Vec(spring.m_Force,baseline);
    }

    [Test]
    public void NoWindCommandDoesNotOwnForceOrAdvanceWindTime()
    {
        var spring = Spring("unrequested wind");
        var original = spring.m_Force = new Vector3(.2f, .3f, .4f);
        var binding = Bind(spring, CharacterSpringWindPart.Body);
        binding.BeforeSolve(.1f);
        Vec(spring.m_Force, original);
        Assert.That(binding.WindTime, Is.Zero);
        var replacement = spring.m_Force = new Vector3(3, 2, 1);
        binding.ResetTimeline(); binding.Dispose();
        Vec(spring.m_Force, replacement);
    }

    [Test]
    public void WindCapturesForceAtFirstWriteAndDoesNotRestoreOverAnotherOwner()
    {
        var spring = Spring("late force baseline");
        var binding = Bind(spring, CharacterSpringWindPart.Body);
        var baseline = spring.m_Force = new Vector3(.2f, .3f, .4f);
        binding.Apply(new LiveTimelineCharaWindEvaluator().Evaluate(Keys(Vector3.right), 0, 0));
        binding.BeforeSolve(0);
        Vec(spring.m_Force, baseline + Vector3.right * .005f);
        var replacement = spring.m_Force = new Vector3(4, 3, 2);
        binding.ReleaseTimeline();
        Vec(spring.m_Force, replacement);
        binding.Apply(new LiveTimelineCharaWindEvaluator().Evaluate(Keys(Vector3.forward), 0, 0));
        binding.BeforeSolve(0);
        Vec(spring.m_Force, replacement + Vector3.forward * .005f);
        binding.Dispose();
        Vec(spring.m_Force, replacement);
    }

    [Test]
    public void ZeroMaskedInputNeverAcquiresOrRestoresOtherPartForces()
    {
        var spring = Spring("masked body");
        var binding = Bind(spring, CharacterSpringWindPart.Body);
        var baseline = spring.m_Force = new Vector3(1, 2, 3);
        binding.Apply(new LiveTimelineCharaWindEvaluator().Evaluate(Keys(Vector3.right, 1), 0, 0));
        binding.BeforeSolve(0);
        Vec(spring.m_Force, baseline);
        var replacement = spring.m_Force = new Vector3(7, 8, 9);
        binding.Dispose();
        Vec(spring.m_Force, replacement);
    }

    [Test]
    public void CharacterWithoutWindDoesNotRequireClothProvenance()
    {
        var spring = Spring("character without wind");
        var character = spring.gameObject.AddComponent<UmaContainerCharacter>();
        var cloth = spring.gameObject.AddComponent<CySpringDataContainer>();
        cloth.springParam = new List<CySpringParamDataElement> { new CySpringParamDataElement { _boneName = spring.m_Root.name } };
        cloth.DynamicBones.Add(spring);
        character.cySpringDataContainers = new List<CySpringDataContainer> { cloth };
        var baseline = spring.m_Force = new Vector3(.1f, .2f, .3f);
        var owner = new CharacterSpringOwner(character); leases.Add(owner);
        Assert.That(typeof(CharacterSpringOwner).GetField("_wind", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(owner), Is.Null);
        owner.PrepareFrame(1); owner.SolveFrame(1, 0);
        var endKeys = Keys(Vector3.forward); endKeys.thisList[0].IsEnableWind = false;
        owner.ApplyWind(new LiveTimelineCharaWindEvaluator().Evaluate(endKeys, 0, 0));
        Vec(spring.m_Force, baseline);
        Assert.Throws<InvalidOperationException>(() => owner.ApplyWind(
            new LiveTimelineCharaWindEvaluator().Evaluate(Keys(Vector3.forward), 0, 0)));
        Assert.That(owner.OwnsClock, Is.True);
        owner.Dispose();
        Assert.That(spring.ExternalClock, Is.False);
        Vec(spring.m_Force, baseline);
    }

    [Test]
    public void RecordedClothSourceReachesLazyWindWithoutBundleOrSingletonLookups()
    {
        var spring = Spring("recorded wind source");
        var character = spring.gameObject.AddComponent<UmaContainerCharacter>();
        var cloth = spring.gameObject.AddComponent<CySpringDataContainer>();
        cloth.springParam = new List<CySpringParamDataElement> { new CySpringParamDataElement { _boneName = spring.m_Root.name } };
        cloth.DynamicBones.Add(spring);
        character.cySpringDataContainers = new List<CySpringDataContainer> { cloth };
        // Supply the same exact identity recorded by LoadPhysics(entry), without loading native files in this fixture.
        var sources = (Dictionary<CySpringDataContainer, string>)typeof(UmaContainerCharacter)
            .GetField("_springSourcePaths", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(character);
        const string path = "3d/chara/body/bdy0001/clothes/pfb_bdy0001_cloth00";
        sources.Add(cloth, path);
        Assert.That(character.TryGetSpringSourcePath(cloth, out var found), Is.True);
        Assert.That(found, Is.EqualTo(path));
        var owner = new CharacterSpringOwner(character); leases.Add(owner);
        owner.ApplyWind(new LiveTimelineCharaWindEvaluator().Evaluate(Keys(Vector3.right), 0, 0));
        owner.PrepareFrame(1); owner.SolveFrame(1, 1f / 60f);
        Vec(spring.m_Force, Vector3.right * .005f);
        Assert.That(spring.Particles[1].m_Position.x, Is.GreaterThan(0));
        owner.Dispose(); Vec(spring.m_Force, Vector3.zero);
    }

    [Test]
    public void RealControlEventDirectorSlotAndOwnerTickReachActualPhysicsInput()
    {
        var timelineRoot=Root("timeline",false); var control=timelineRoot.AddComponent<LiveTimelineControl>();
        var director=Root("director",false).AddComponent<Director>();
        var spring0=Spring("actor0");var spring1=Spring("actor1");
        var wind0=Bind(spring0,CharacterSpringWindPart.Body);var wind1=Bind(spring1,CharacterSpringWindPart.Body);
        var owner0=Own(spring0,wind0);var owner1=Own(spring1,wind1);
        var owners=(List<CharacterSpringOwner>)typeof(Director).GetField("_springOwners",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(director);
        owners.Add(owner0);owners.Add(owner1);
        control.OnUpdateCharaWind+=director.ApplyCharaWind;
        var sheet=Sheet();sheet.charaWind.left1Keys=Keys(Vector3.right);
        owner0.PrepareFrame(1);owner1.PrepareFrame(1);
        control.AlterUpdate_CharaWind(sheet,0,0,2);
        owner0.SolveFrame(1,1/60f);owner1.SolveFrame(1,1/60f);
        Vec(spring0.m_Force,Vector3.zero);Vec(spring1.m_Force,Vector3.right*.005f);
        Assert.That(spring1.Particles[1].m_Position.x,Is.GreaterThan(0f));
        Assert.That(wind1.WindTime,Is.EqualTo(1/60f));
        Assert.That(owner1.SolveFrame(1,1/60f),Is.False);
        Assert.That(wind1.WindTime,Is.EqualTo(1/60f));
        control.OnUpdateCharaWind-=director.ApplyCharaWind;
        owners.Clear();
    }

    [Test]
    public void DisabledSheetAndListsDoNotDispatchAndTwentySlotBoundaryIsExact()
    {
        var control=Root("control",false).AddComponent<LiveTimelineControl>();var sheet=Sheet();
        sheet.charaWind.centerKeys=Keys(Vector3.forward);sheet.charaWind.place20Keys=Keys(Vector3.right);
        var slots=new List<int>();control.OnUpdateCharaWind+=(slot,sample)=>slots.Add(slot);
        control.AlterUpdate_CharaWind(sheet,0,0,19);CollectionAssert.AreEqual(new[]{0},slots);
        slots.Clear();control.AlterUpdate_CharaWind(sheet,0,0,21);CollectionAssert.AreEqual(new[]{0,19},slots);
        slots.Clear();sheet.enableAtRuntime=false;control.AlterUpdate_CharaWind(sheet,0,0,20);Assert.That(slots,Is.Empty);
        sheet.enableAtRuntime=true;sheet.charaWind.centerKeys.attribute=LiveTimelineKeyDataListAttr.Disable;
        sheet.charaWind.place20Keys.playMode=TimelineKeyPlayMode.LightOnly;
        control.AlterUpdate_CharaWind(sheet,0,0,20);Assert.That(slots,Is.Empty);
    }
}
