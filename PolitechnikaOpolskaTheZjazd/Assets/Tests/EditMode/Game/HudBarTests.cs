using NUnit.Framework;

namespace TheZjazd.Game.Tests
{
    public class HudBarTests
    {
        [Test]
        public void FractionInsideRangeIsKept()
        {
            Assert.AreEqual(0.7f, HudBar.ToFillAmount(0.7f), 0.0001f);
            Assert.AreEqual(0f, HudBar.ToFillAmount(0f));
            Assert.AreEqual(1f, HudBar.ToFillAmount(1f));
        }

        [Test]
        public void FractionOutsideRangeIsClamped()
        {
            Assert.AreEqual(0f, HudBar.ToFillAmount(-0.5f));
            Assert.AreEqual(1f, HudBar.ToFillAmount(2f));
        }

        [Test]
        public void NotANumberShowsAnEmptyBar()
        {
            Assert.AreEqual(0f, HudBar.ToFillAmount(float.NaN));
        }
    }
}
