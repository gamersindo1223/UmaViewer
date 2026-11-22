using System.Collections.Generic;
using System.Reflection;
using Gallop;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public class FacialSpringPoseTests
    {
        [TestCase(true)]
        [TestCase(false)]
        public void EarRestApplicationKeepsHistoryAndParticleIdentity(bool physics)
        {
            var root = new GameObject("Synthetic facial spring");
            var target = ScriptableObject.CreateInstance<FaceDrivenKeyTarget>();
            try
            {
                var character = root.AddComponent<UmaContainerCharacter>();
                character.EnablePhysics = physics;
                target.Container = character;
                var ear = new GameObject("Ear_01_L").transform;
                ear.SetParent(root.transform, false);
                ear.localPosition = Vector3.right;
                ear.localRotation = Quaternion.identity;
                var particle = new DynamicBone.Particle
                {
                    m_Transform = ear, m_Position = new Vector3(7, 8, 9), m_PrevPosition = new Vector3(4, 5, 6),
                    m_InitLocalPosition = Vector3.up, m_InitLocalRotation = Quaternion.Euler(20, 30, 40)
                };
                var flags = BindingFlags.Instance | BindingFlags.NonPublic;
                var recorder = (Dictionary<DynamicBone.Particle, Vector3>)typeof(FaceDrivenKeyTarget)
                    .GetField("ParticleRecorder", flags).GetValue(target);
                recorder.Add(particle, Vector3.zero);
                typeof(FaceDrivenKeyTarget).GetMethod("ApplySpringRestPose", flags).Invoke(target, null);
                Assert.That(ear.localPosition, Is.EqualTo(physics ? Vector3.up : Vector3.right));
                Assert.That(Quaternion.Angle(ear.localRotation, physics ? particle.m_InitLocalRotation : Quaternion.identity), Is.LessThan(0.001f));
                Assert.That(particle.m_Position, Is.EqualTo(new Vector3(7, 8, 9)));
                Assert.That(particle.m_PrevPosition, Is.EqualTo(new Vector3(4, 5, 6)));
                Assert.That(recorder.ContainsKey(particle), Is.True);
            }
            finally { Object.DestroyImmediate(target); Object.DestroyImmediate(root); }
        }
    }
}
