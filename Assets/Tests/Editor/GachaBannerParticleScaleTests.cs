using System;
using System.Reflection;
using AnimateToUnity;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class GachaBannerParticleScaleTests
{
    [TestCase(ParticleSystemScalingMode.Local)]
    [TestCase(ParticleSystemScalingMode.Hierarchy)]
    public void GachaEffectKeepsAuthoredParticleScaleThroughParentResizeAndRewind(ParticleSystemScalingMode mode)
    {
        var owner = new GameObject("Synthetic Flash root");
        var source = new GameObject("Synthetic native glitter");
        source.SetActive(false);
        var intermediate = new GameObject("Authored intermediate"); intermediate.transform.SetParent(source.transform, false);
        intermediate.transform.localScale = new Vector3(.8f, .9f, 1.1f);
        var child = new GameObject("Authored particle"); child.transform.SetParent(intermediate.transform, false);
        child.transform.localScale = new Vector3(1.2f, .7f, 1.4f);
        var system = child.AddComponent<ParticleSystem>();
        var main = system.main; main.playOnAwake = false; main.scalingMode = mode; main.startSpeed = 0;
        var action = new Gallop.FlashActionPlayer.ActionParameter();
        object effect = null;
        try
        {
            var type = typeof(AnManualPlayer).Assembly.GetType("AnimateToUnity.AnBannerEffect", true);
            effect = Activator.CreateInstance(type, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                null, new object[] { source, action, owner.transform, "Default", 0, 0d, 0, null }, null);
            var setTime = type.GetMethod("SetTime", BindingFlags.Public | BindingFlags.Instance);
            var root = owner.transform.GetChild(0);
            var clonedIntermediate = root.Find(intermediate.name);
            var clonedParticle = clonedIntermediate.Find(child.name);
            foreach (float scale in new[] { .005f, .01f, .003f })
            {
                owner.transform.localScale = Vector3.one * scale;
                foreach (float time in new[] { .3f, .6f, .2f, .2f })
                {
                    setTime.Invoke(effect, new object[] { time });
                    Assert.That(clonedIntermediate.localScale, Is.EqualTo(intermediate.transform.localScale));
                    Assert.That(clonedParticle.localScale, Is.EqualTo(child.transform.localScale));
                    Assert.That(clonedParticle.GetComponent<ParticleSystem>().main.scalingMode, Is.EqualTo(mode));
                }
            }
        }
        finally
        {
            (effect as IDisposable)?.Dispose();
            Object.DestroyImmediate(owner); Object.DestroyImmediate(source);
        }
    }
}
