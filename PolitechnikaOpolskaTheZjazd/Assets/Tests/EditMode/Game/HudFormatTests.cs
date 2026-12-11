using System.Globalization;
using NUnit.Framework;

namespace TheZjazd.Game.Tests
{
    public class HudFormatTests
    {
        [Test]
        public void FormatNumberUsesOneDecimal()
        {
            Assert.AreEqual("12.5", HudFormat.FormatNumber(12.5f));
            Assert.AreEqual("0.0", HudFormat.FormatNumber(0f));
            Assert.AreEqual("3.3", HudFormat.FormatNumber(3.26f));
        }

        [Test]
        public void FormatNumberIgnoresPolishLocale()
        {
            // A Polish system writes 12,5; the HUD always uses a dot.
            var previous = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("pl-PL");
                Assert.AreEqual("12.5", HudFormat.FormatNumber(12.5f));
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        }

        [Test]
        public void FormatCountdownShowsMinutesAndSeconds()
        {
            Assert.AreEqual("0:42", HudFormat.FormatCountdown(42f));
            Assert.AreEqual("1:01", HudFormat.FormatCountdown(61f));
            Assert.AreEqual("10:00", HudFormat.FormatCountdown(600f));
        }

        [Test]
        public void FormatCountdownRoundsUp()
        {
            Assert.AreEqual("0:01", HudFormat.FormatCountdown(0.3f));
            Assert.AreEqual("0:42", HudFormat.FormatCountdown(41.2f));
        }

        [Test]
        public void FormatCountdownClampsAtZero()
        {
            Assert.AreEqual("0:00", HudFormat.FormatCountdown(0f));
            Assert.AreEqual("0:00", HudFormat.FormatCountdown(-3f));
        }

        [Test]
        public void FormatElapsedRoundsDown()
        {
            Assert.AreEqual("0:00", HudFormat.FormatElapsed(0f));
            Assert.AreEqual("0:59", HudFormat.FormatElapsed(59.9f));
            Assert.AreEqual("14:07", HudFormat.FormatElapsed(847f));
        }

        [Test]
        public void FormatElapsedShowsHoursFromOneHour()
        {
            Assert.AreEqual("59:59", HudFormat.FormatElapsed(3599f));
            Assert.AreEqual("1:00:00", HudFormat.FormatElapsed(3600f));
            Assert.AreEqual("1:02:05", HudFormat.FormatElapsed(3725f));
        }
    }
}
