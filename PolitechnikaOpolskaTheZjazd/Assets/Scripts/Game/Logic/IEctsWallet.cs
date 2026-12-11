using System;

namespace TheZjazd.Game
{
    /// <summary>The player's ECTS total for the whole game.</summary>
    public interface IEctsWallet
    {
        float Total { get; }
        void AddEcts(float amount);
        /// <summary>Raised after every <see cref="AddEcts"/>, with the new total.</summary>
        event Action<float> Changed;
    }
}
