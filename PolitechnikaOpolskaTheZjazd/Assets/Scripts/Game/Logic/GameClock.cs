using System;
using UnityEngine;

namespace TheZjazd.Game
{
    /// <summary>
    /// Overall play time, counted up from 0 when the game launches.
    /// Serializable so Unity keeps the time when scripts are recompiled during Play mode.
    /// </summary>
    [Serializable]
    public class GameClock
    {
        [SerializeField] float elapsedSeconds;

        public float ElapsedSeconds => elapsedSeconds;

        /// <summary>Adds the time of one frame. Negative values are ignored, so the clock never goes back.</summary>
        public void Advance(float seconds)
        {
            if (seconds > 0f) elapsedSeconds += seconds;
        }
    }
}
