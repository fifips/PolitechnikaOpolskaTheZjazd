namespace TheZjazd.Game
{
    /// <summary>How full a HUD bar (health, energy) is drawn.</summary>
    public static class HudBar
    {
        /// <summary>0 = empty, 1 = full. Values outside that (or NaN) are clamped, so a bar never draws past its frame.</summary>
        public static float ToFillAmount(float fraction)
        {
            if (float.IsNaN(fraction) || fraction < 0f) return 0f;
            return fraction > 1f ? 1f : fraction;
        }
    }
}
