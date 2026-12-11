using System;
using UnityEngine;

namespace TheZjazd.Game
{
    /// <summary>
    /// The real ECTS counter. Starts at 0 every time the game launches (saving is issue #21).
    /// Serializable so Unity keeps the total when scripts are recompiled during Play mode.
    /// </summary>
    [Serializable]
    public class EctsWallet : IEctsWallet
    {
        [SerializeField] float total;

        public float Total => total;

        public event Action<float> Changed;

        public void AddEcts(float amount)
        {
            total += amount;
            Changed?.Invoke(total);
        }
    }
}
