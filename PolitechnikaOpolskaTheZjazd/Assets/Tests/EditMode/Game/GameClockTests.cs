using NUnit.Framework;
using UnityEngine;

namespace TheZjazd.Game.Tests
{
    public class GameClockTests
    {
        [Test]
        public void StartsAtZero()
        {
            Assert.AreEqual(0f, new GameClock().ElapsedSeconds);
        }

        [Test]
        public void AdvanceAddsSeconds()
        {
            var clock = new GameClock();
            clock.Advance(1.5f);
            clock.Advance(2f);
            Assert.AreEqual(3.5f, clock.ElapsedSeconds, 0.0001f);
        }

        [Test]
        public void NegativeAdvanceIsIgnored()
        {
            var clock = new GameClock();
            clock.Advance(5f);
            clock.Advance(-3f);
            Assert.AreEqual(5f, clock.ElapsedSeconds, 0.0001f);
        }

        [Test]
        public void ElapsedSecondsSurviveUnitySerialization()
        {
            var clock = new GameClock();
            clock.Advance(42f);

            var restored = JsonUtility.FromJson<GameClock>(JsonUtility.ToJson(clock));

            Assert.AreEqual(42f, restored.ElapsedSeconds, 0.0001f);
        }
    }
}
