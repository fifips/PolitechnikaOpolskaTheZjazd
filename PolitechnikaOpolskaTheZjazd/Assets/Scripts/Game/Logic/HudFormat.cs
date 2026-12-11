using System;
using System.Globalization;

namespace TheZjazd.Game
{
    /// <summary>How numbers and times look in the HUD.</summary>
    public static class HudFormat
    {
        const int SecondsPerHour = 3600;

        /// <summary>One decimal, always with a dot (a Polish system would otherwise write 12,5).</summary>
        public static string FormatNumber(float value) => value.ToString("0.0", CultureInfo.InvariantCulture);

        /// <summary>Mission time left as m:ss. Rounded up, so 0:00 only shows when time is really up.</summary>
        public static string FormatCountdown(float secondsLeft)
        {
            int wholeSeconds = (int)Math.Ceiling(Math.Max(0f, secondsLeft));
            return MinutesAndSeconds(wholeSeconds);
        }

        /// <summary>Play time as m:ss, or h:mm:ss from one hour.</summary>
        public static string FormatElapsed(float seconds)
        {
            int wholeSeconds = (int)Math.Floor(Math.Max(0f, seconds));
            if (wholeSeconds < SecondsPerHour) return MinutesAndSeconds(wholeSeconds);

            int hours = wholeSeconds / SecondsPerHour;
            int rest = wholeSeconds % SecondsPerHour;
            return string.Format(CultureInfo.InvariantCulture, "{0}:{1:00}:{2:00}", hours, rest / 60, rest % 60);
        }

        static string MinutesAndSeconds(int wholeSeconds) =>
            string.Format(CultureInfo.InvariantCulture, "{0}:{1:00}", wholeSeconds / 60, wholeSeconds % 60);
    }
}
