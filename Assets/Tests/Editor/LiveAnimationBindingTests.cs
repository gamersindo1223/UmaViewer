using System;
using System.Collections.Generic;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class LiveAnimationBindingTests
{
    readonly List<Object> owned = new List<Object>();

    T Own<T>(T value) where T : Object { owned.Add(value); return value; }
    AnimationObjectController Actor(string name, float origin = 0)
    {
        var go = Own(new GameObject(name));
        var clip = Own(new AnimationClip { legacy = true, name = "binding fixture" });
        clip.SetCurve("", typeof(Transform), "m_LocalPosition.x", AnimationCurve.Linear(0, origin, 4, origin + 4));
        var animation = go.AddComponent<Animation>();
        animation.playAutomatically = false; animation.cullingType = AnimationCullingType.AlwaysAnimate;
        animation.AddClip(clip, clip.name);
        return go.AddComponent<AnimationObjectController>();
    }
    static AnimationUpdateInfo Sample(string name, float time = 1) => new AnimationUpdateInfo
    {
        data = new LiveTimelineAnimationData { name = name }, UseAnimationTime = true,
        AnimationTime = time, wrapMode = WrapMode.ClampForever
    };
    static void Position(AnimationObjectController actor, float value)
        => Assert.That(actor.transform.localPosition.x, Is.EqualTo(value).Within(.00001));

    [TearDown]
    public void Cleanup()
    {
        for (int i = owned.Count - 1; i >= 0; i--) if (owned[i] != null) Object.DestroyImmediate(owned[i]);
        owned.Clear();
    }

    [Test]
    public void AuthoredLegacySlotsWinOverHierarchyOrderAndNameFallback()
    {
        var first = Actor("first in hierarchy", 10);
        var second = Actor("second in hierarchy", 20);
        var fallback = Actor("AnimeObjA", 30);
        var index = new LiveAnimationTargetIndex(2);
        index.SetLegacyTarget(0, second); index.SetLegacyTarget(1, first);
        index.AddNamedTarget(fallback);
        Assert.That(index.Apply("AnimeObjA", Sample("AnimeObjA")), Is.True);
        Position(second, 21); Position(first, 0); Position(fallback, 0);
        Assert.That(index.Apply("AnimeObjB", Sample("AnimeObjB")), Is.True);
        Position(first, 11);
    }

    [Test]
    public void EverySameNameControllerReceivesTheUpdateEvenWhenInactive()
    {
        var a = Actor("exact target", 10); var b = Actor("exact target", 20);
        b.gameObject.SetActive(false);
        var index = new LiveAnimationTargetIndex(0);
        index.AddNamedTarget(a); index.AddNamedTarget(b); index.AddNamedTarget(a);
        Assert.That(index.Apply("exact target", Sample("exact target", .5f)), Is.True);
        Position(a, 10.5f); Position(b, 20.5f);
    }

    [Test]
    public void NullAndDestroyedLegacySlotsUseOnlyExactNameFallback()
    {
        var fallback = Actor("AnimeObjB", 10);
        var destroyed = Actor("destroyed");
        var index = new LiveAnimationTargetIndex(2);
        index.SetLegacyTarget(1, destroyed); index.AddNamedTarget(fallback);
        Object.DestroyImmediate(destroyed.gameObject);
        Assert.That(index.Apply("AnimeObjB", Sample("AnimeObjB")), Is.True);
        Position(fallback, 11);
        Assert.That(index.Apply("AnimeObjA", Sample("AnimeObjA")), Is.False);
        Assert.That(index.Apply("AnimeObjC", Sample("AnimeObjC")), Is.False);
    }

    [Test]
    public void LiteralCloneCleanupPreservesCaseWhitespaceVariantAndExplicitSuffix()
    {
        var actor = Actor("Exact(Clone)_Variant ");
        var index = new LiveAnimationTargetIndex(0);
        index.AddNamedTarget(actor, "_suffix");
        foreach (string name in new[] { "Exact", "exact_Variant _suffix", "Exact_Variant_suffix", "Exact_Variant " })
            Assert.That(index.Apply(name, Sample(name)), Is.False, name);
        Assert.That(index.Apply("Exact_Variant _suffix", Sample("Exact_Variant _suffix")), Is.True);
        Position(actor, 1);
    }

    [Test]
    public void DistinctNamesWithSameFnvHashFailRatherThanSelectingOneTarget()
    {
        const string a = "test_u1ZDXIa4pADM", b = "test_v3gCeLxlc7bN";
        Assert.That(LiveTextureRendererEvaluator.NameHash(a), Is.EqualTo(LiveTextureRendererEvaluator.NameHash(b)));
        var index = new LiveAnimationTargetIndex(0);
        index.AddNamedTarget(Actor(a));
        Assert.Throws<InvalidOperationException>(() => index.AddNamedTarget(Actor(b)));
        Assert.Throws<InvalidOperationException>(() => index.Apply(b, Sample(b)));
    }

    [Test]
    public void RebuildingTheIndexDoesNotRetainOldTargets()
    {
        var old = Actor("target", 10); var next = Actor("target", 20);
        var index = new LiveAnimationTargetIndex(1);
        index.SetLegacyTarget(0, old); index.AddNamedTarget(old);
        index = new LiveAnimationTargetIndex(1);
        index.SetLegacyTarget(0, next); index.AddNamedTarget(next);
        Assert.That(index.Apply("target", Sample("target")), Is.True);
        Position(next, 21); Position(old, 0);
    }

    [Test]
    public void StageRegistrationUsesExactPrefabIdentityAndPreservesSerializedSlotOrder()
    {
        var stageRoot = Own(new GameObject("inactive stage fixture")); stageRoot.SetActive(false);
        var stage = stageRoot.AddComponent<StageController>();
        var prefabA = Actor("same source name"); var prefabB = Actor("same source name");
        var cloneA = Actor("same source name(Clone)", 10); var cloneB = Actor("same source name(Clone)", 20);
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(StageController).GetField("_animationObjects", flags).SetValue(stage,
            new[] { prefabB.gameObject, prefabA.gameObject });
        var register = typeof(StageController).GetMethod("RegisterAnimationTargets", flags);
        register.Invoke(stage, new object[] { prefabA.gameObject, cloneA.gameObject });
        register.Invoke(stage, new object[] { prefabB.gameObject, cloneB.gameObject });
        var info = Sample("AnimeObjA"); stage.UpdateAnimation(ref info);
        Position(cloneB, 21); Position(cloneA, 0); Position(prefabB, 0);
        info = Sample("same source name", 2); stage.UpdateAnimation(ref info);
        Position(cloneA, 12); Position(cloneB, 22);
    }

    [Test]
    public void LegacySelectionUsesCloneComponentBeforeViewerHiding()
    {
        var source = Own(new GameObject("source root"));
        var clone = Own(new GameObject("clone root"));
        var child = Actor("child", 10); child.transform.SetParent(clone.transform, false);
        var selected = LiveAnimationTargetIndex.ResolveClone(source, clone);
        Assert.That(selected, Is.SameAs(child));
        var index = new LiveAnimationTargetIndex(1); index.SetLegacyTarget(0, selected);
        child.gameObject.SetActive(false);
        Assert.That(index.Apply("AnimeObjA", Sample("AnimeObjA")), Is.True);
        Position(child, 11);
    }

    [Test]
    public void MissingOrMalformedProtocolLabelsNeverSelectNearbyTargets()
    {
        var index = new LiveAnimationTargetIndex(1); index.SetLegacyTarget(0, Actor("unrelated"));
        foreach (string name in new[] { "animeObjA", "AnimeObjAA", "AnimeObj[", "AnimeObj@", "unrelated", "" })
            Assert.That(index.Apply(name, Sample(name)), Is.False, name);
        Assert.Throws<ArgumentOutOfRangeException>(() => index.SetLegacyTarget(1, null));
    }
}
