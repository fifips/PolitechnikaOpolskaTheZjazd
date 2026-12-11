namespace TheZjazd.Game
{
    /// <summary>Which pixel-art glyph draws each character of a HUD number: digits 0-9, then ':' and '.'.</summary>
    public static class HudDigits
    {
        public const int GlyphCount = 12;
        const int ColonIndex = 10;
        const int DotIndex = 11;

        /// <summary>Index into the glyph sprites, or -1 if there is no glyph for this character.</summary>
        public static int GlyphIndex(char character)
        {
            if (character >= '0' && character <= '9') return character - '0';
            if (character == ':') return ColonIndex;
            if (character == '.') return DotIndex;
            return -1;
        }
    }
}
