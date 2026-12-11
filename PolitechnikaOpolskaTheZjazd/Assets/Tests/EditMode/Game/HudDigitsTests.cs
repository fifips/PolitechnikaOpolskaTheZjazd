using NUnit.Framework;

namespace TheZjazd.Game.Tests
{
    public class HudDigitsTests
    {
        [Test]
        public void DigitsMapToTheirOwnGlyph()
        {
            Assert.AreEqual(0, HudDigits.GlyphIndex('0'));
            Assert.AreEqual(7, HudDigits.GlyphIndex('7'));
            Assert.AreEqual(9, HudDigits.GlyphIndex('9'));
        }

        [Test]
        public void ColonAndDotHaveGlyphsAfterTheDigits()
        {
            Assert.AreEqual(10, HudDigits.GlyphIndex(':'));
            Assert.AreEqual(11, HudDigits.GlyphIndex('.'));
            Assert.AreEqual(12, HudDigits.GlyphCount);
        }

        [Test]
        public void OtherCharactersHaveNoGlyph()
        {
            Assert.AreEqual(-1, HudDigits.GlyphIndex(','));
            Assert.AreEqual(-1, HudDigits.GlyphIndex('a'));
            Assert.AreEqual(-1, HudDigits.GlyphIndex(' '));
        }
    }
}
