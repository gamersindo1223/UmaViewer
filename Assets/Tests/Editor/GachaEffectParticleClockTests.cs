using System.Collections.Generic;
using Gallop.CutIn.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class GachaEffectParticleClockTests
{
    // Synthetic in-memory particles only; no database, bundles, scene loads or player loop.
    const float Tolerance = 0.0001f;
    readonly List<Object> objects = new List<Object>();
    readonly List<GachaPrefabTrack> tracks = new List<GachaPrefabTrack>();

    [TearDown]
    public void Cleanup()
    {
        foreach (var track in tracks)
        {
            // Production Dispose uses delayed Destroy; these EditMode fixtures own their clones.
            if (track.Root != null) Object.DestroyImmediate(track.Root);
            track.Dispose();
        }
        for (int i = objects.Count - 1; i >= 0; i--)
            if (objects[i] != null) Object.DestroyImmediate(objects[i]);
        tracks.Clear(); objects.Clear();
    }

    [TestCase(true, false)]
    [TestCase(false, true)]
    public void FixedParticleClockDoesNotAdvanceWithinTheSameFrame(bool fixedTime, bool shortFixedTime)
    {
        var track = NewTrack(0, false, Play(30, fixedTime, shortFixedTime));
        var particle = Top(track);
        track.Evaluate(1.337f);
        AssertParticle(particle, 1, 10f / 30f);
        float sampledTime = particle.time;
        float sampledAge = Age(particle);

        foreach (float time in new[] { 1.337f, 1.341f, 1.345f })
        {
            track.Evaluate(time);
            Assert.That(particle.time, Is.EqualTo(sampledTime));
            Assert.That(Age(particle), Is.EqualTo(sampledAge));
            Assert.That(particle.particleCount, Is.EqualTo(1));
        }
    }

    [TestCase(true, false)]
    [TestCase(false, true)]
    public void FixedParticleClockAdvancesAtTheNextRoundedFrame(bool fixedTime, bool shortFixedTime)
    {
        var track = NewTrack(0, false, Play(30, fixedTime, shortFixedTime));
        track.Evaluate(1.345f); // Frame 40.
        AssertParticle(Top(track), 1, 10f / 30f);
        track.Evaluate(1.351f); // Frame 41, not raw elapsed 0.351 seconds.
        AssertParticle(Top(track), 1, 11f / 30f);
    }

    [TestCase(true, false)]
    [TestCase(false, true)]
    public void HoldKeyRetainsTheLastPlayKeysFixedClockAndOrigin(bool fixedTime, bool shortFixedTime)
    {
        var track = NewTrack(0, false, Play(30, fixedTime, shortFixedTime),
            new TimelineKeyEffectData { _frame = 36 });
        track.Evaluate(1.1f);
        track.Evaluate(1.341f);
        AssertParticle(Top(track), 1, 10f / 30f);
    }

    [TestCase(true, false)]
    [TestCase(false, true)]
    public void RewindRestartsAtTheQuantizedAgeWithoutAccumulatingParticles(bool fixedTime, bool shortFixedTime)
    {
        var track = NewTrack(0, false, Play(30, fixedTime, shortFixedTime));
        track.Evaluate(1.741f);
        AssertParticle(Top(track), 1, 22f / 30f);
        track.Evaluate(1.341f);
        AssertParticle(Top(track), 1, 10f / 30f);
        track.Evaluate(1.378f);
        AssertParticle(Top(track), 1, 11f / 30f);
    }

    [TestCase(true, false)]
    [TestCase(false, true)]
    public void ParentInclusiveSimulationAdvancesEachChildOnlyOnce(bool fixedTime, bool shortFixedTime)
    {
        var track = NewTrack(0, true, Play(30, fixedTime, shortFixedTime));
        var parent = Top(track);
        var child = track.Root.transform.Find("top/child").GetComponent<ParticleSystem>();
        track.Evaluate(1.341f);
        AssertParticle(parent, 1, 10f / 30f);
        AssertParticle(child, 3, 10f / 30f);

        track.Evaluate(1.378f);
        AssertParticle(parent, 1, 11f / 30f);
        AssertParticle(child, 3, 11f / 30f);
        track.Evaluate(1.341f);
        AssertParticle(parent, 1, 10f / 30f);
        AssertParticle(child, 3, 10f / 30f);
    }

    [Test]
    public void NonFixedPlayKeepsRawSecondsEvenWhenAHoldRequestsFixedTime()
    {
        var track = NewTrack(0, false, Play(30, false, false),
            new TimelineKeyEffectData { _frame = 36, IsUseFixedTime = true, IsUseFixedTimeForShort = true });
        track.Evaluate(1.337f);
        AssertParticle(Top(track), 1, 0.337f);
        track.Evaluate(1.345f); // Still frame 40, but the raw clock must advance.
        AssertParticle(Top(track), 1, 0.345f);
        track.Evaluate(1.341f);
        AssertParticle(Top(track), 1, 0.341f);
    }

    [TestCase(true, false)]
    [TestCase(false, true)]
    [TestCase(false, false)]
    public void NewPlaySelectsItsOwnClockAndRestartsTheOrigin(bool fixedTime, bool shortFixedTime)
    {
        var track = NewTrack(0, false, Play(30, !fixedTime, !shortFixedTime),
            Play(60, fixedTime, shortFixedTime));
        track.Evaluate(1.341f);
        track.Evaluate(2.341f);
        AssertParticle(Top(track), 1, fixedTime || shortFixedTime ? 10f / 30f : 0.341f);
    }

    [TestCase(true, false)]
    [TestCase(false, true)]
    public void FixedTimeZeroUsesNativeEpsilonAndIncludesTrackDelay(bool fixedTime, bool shortFixedTime)
    {
        var track = NewTrack(7, false, Play(30, fixedTime, shortFixedTime));
        var particle = Top(track);
        track.Evaluate(37f / 30f);
        // October SetFixedTime 0x4FF1270 / ApplyParticleTime 0x4FED1D0 use 1e-5 seconds.
        Assert.That(particle.time, Is.EqualTo(1e-5f).Within(1e-7f));
        Assert.That(particle.particleCount, Is.EqualTo(1));
        track.Evaluate(37f / 30f + 0.004f);
        Assert.That(particle.time, Is.EqualTo(1e-5f).Within(1e-7f));

        track.Evaluate(1.575f); // Global frame 47, delayed frame 40.
        AssertParticle(particle, 1, 10f / 30f);
        track.Reset();
        track.Evaluate(1.575f);
        AssertParticle(particle, 1, 10f / 30f);
    }

    GachaPrefabTrack NewTrack(int delayFrame, bool nested, params TimelineKeyEffectData[] keys)
    {
        var parent = NewObject("Synthetic particle session");
        var source = NewObject("Synthetic particle prefab");
        source.SetActive(false);
        var top = AddParticles("top", source.transform, 1);
        if (nested) AddParticles("child", top.transform, 3);
        var data = new TimelineEffectData
        {
            _keys = new TimelineKeyEffectDataList
            {
                _prefab = source, _delayFrame = delayFrame,
                thisList = new List<TimelineKeyEffectData>(keys)
            }
        };
        var track = new GachaPrefabTrack(data, parent.transform, null);
        tracks.Add(track);
        return track;
    }

    GameObject NewObject(string name, Transform parent = null)
    {
        var value = new GameObject(name) { hideFlags = HideFlags.HideAndDontSave };
        if (parent != null) value.transform.SetParent(parent, false);
        objects.Add(value);
        return value;
    }

    ParticleSystem AddParticles(string name, Transform parent, short count)
    {
        var particle = NewObject(name, parent).AddComponent<ParticleSystem>();
        particle.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = particle.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 10;
        main.startDelay = 0;
        main.startLifetime = 10;
        main.startSpeed = 0;
        main.maxParticles = count;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.simulationSpeed = 1;
        var shape = particle.shape; shape.enabled = false;
        var emission = particle.emission;
        emission.enabled = true;
        emission.rateOverTime = 0;
        emission.rateOverDistance = 0;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0, count) });
        particle.useAutoRandomSeed = false;
        particle.randomSeed = 1;
        return particle;
    }

    static TimelineKeyEffectData Play(int frame, bool fixedTime, bool shortFixedTime)
        => new TimelineKeyEffectData
        {
            _frame = frame, _play = true,
            IsUseFixedTime = fixedTime, IsUseFixedTimeForShort = shortFixedTime
        };

    static ParticleSystem Top(GachaPrefabTrack track)
        => track.Root.transform.Find("top").GetComponent<ParticleSystem>();

    static float Age(ParticleSystem particle)
    {
        var values = new ParticleSystem.Particle[particle.main.maxParticles];
        Assert.That(particle.GetParticles(values), Is.GreaterThan(0));
        return values[0].startLifetime - values[0].remainingLifetime;
    }

    static void AssertParticle(ParticleSystem particle, int count, float age)
    {
        var values = new ParticleSystem.Particle[particle.main.maxParticles];
        Assert.That(particle.GetParticles(values), Is.EqualTo(count));
        Assert.That(particle.time, Is.EqualTo(age).Within(Tolerance));
        for (int i = 0; i < count; i++)
            Assert.That(values[i].startLifetime - values[i].remainingLifetime,
                Is.EqualTo(age).Within(Tolerance));
    }
}
