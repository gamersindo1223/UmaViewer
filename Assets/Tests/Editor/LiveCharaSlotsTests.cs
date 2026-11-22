using System;
using Gallop.Live.Cutt;
using NUnit.Framework;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveCharaSlotsTests
    {
        [Test]
        public void EveryActorSlotRoundTripsAndOwnsExactlyOneMaskBit()
        {
            Assert.That(LiveCharaSlots.Count, Is.EqualTo(20));
            for (int i = 0; i < LiveCharaSlots.Count; i++)
            {
                var position = LiveCharaSlots.Position(i);
                Assert.That(LiveCharaSlots.Index(position), Is.EqualTo(i));
                Assert.That(((LiveCharaPositionFlag)(1 << i)).hasFlag(position), Is.True);
                Assert.That(position, Is.Not.EqualTo(LiveCharaPosition.World));
                Assert.That(position, Is.Not.EqualTo(LiveCharaPosition.Camera));
            }
            Assert.That(LiveCharaSlots.Position(18), Is.EqualTo(LiveCharaPosition.Place19));
            Assert.That(LiveCharaSlots.Position(19), Is.EqualTo(LiveCharaPosition.Place20));
        }

        [TestCase(LiveCharaPosition.World)]
        [TestCase(LiveCharaPosition.Camera)]
        [TestCase(LiveCharaPosition.Stage)]
        [TestCase(LiveCharaPosition.None)]
        public void NonCharacterPositionsNeverMatchAnyActorMask(LiveCharaPosition position)
        {
            Assert.That(LiveCharaSlots.Index(position), Is.EqualTo(-1));
            Assert.That(LiveCharaPositionFlag.All.hasFlag(position), Is.False);
        }

        [Test]
        public void HighSlotBitsDoNotSelectEarlierActors()
        {
            Assert.That(LiveCharaPositionFlag.Place19.hasFlag(LiveCharaPosition.Place19), Is.True);
            Assert.That(LiveCharaPositionFlag.Place20.hasFlag(LiveCharaPosition.Place20), Is.True);
            Assert.That(LiveCharaPositionFlag.Place19.hasFlag(LiveCharaPosition.Place20), Is.False);
            Assert.That(LiveCharaPositionFlag.Place20.hasFlag(LiveCharaPosition.Place19), Is.False);
            Assert.That(LiveTimelineControl.liveCharaPositionMax, Is.EqualTo(LiveCharaSlots.Count));
            Assert.That(LiveCharaSlots.Contains(LiveCharaPositionFlag.All, -1), Is.False);
            Assert.That(LiveCharaSlots.Contains(LiveCharaPositionFlag.All, LiveCharaSlots.Count), Is.False);
            Assert.Throws<ArgumentOutOfRangeException>(() => LiveCharaSlots.Position(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => LiveCharaSlots.Position(LiveCharaSlots.Count));
        }
    }
}
