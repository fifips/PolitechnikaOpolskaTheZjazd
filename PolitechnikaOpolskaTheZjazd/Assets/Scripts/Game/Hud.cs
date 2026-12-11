using UnityEngine;
using UnityEngine.UI;

namespace TheZjazd.Game
{
    /// <summary>
    /// The always-visible HUD: health and energy bars top-left. Top-right: the game clock, under it the ECTS badge.
    /// A mission swaps the clock for its hourglass countdown and adds an optional value row (icon + number,
    /// e.g. the exam's Pula) under the ECTS total.
    /// Only displays what it is given. Its look is edited in the GameSession prefab (Assets/Resources).
    /// </summary>
    public class Hud : MonoBehaviour
    {
        [SerializeField] Image healthFill;
        [SerializeField] Image energyFill;
        [SerializeField] Image ectsIcon;
        [SerializeField] DigitDisplay ectsDigits;
        [SerializeField] GameObject clockRow;
        [SerializeField] DigitDisplay gameTimeDigits;
        [SerializeField] GameObject countdownRow;
        [SerializeField] DigitDisplay countdownDigits;
        [SerializeField] GameObject valueRow;
        [SerializeField] Image valueIcon;
        [SerializeField] DigitDisplay valueDigits;

        /// <summary>The ECTS badge, so a mission can show an ECTS amount (e.g. the exam's Pula) in its value row.</summary>
        public Sprite EctsIcon => ectsIcon.sprite;

        /// <summary>Health bar: 0 = empty, 1 = full. Nothing tracks health yet; whoever adds it calls this.</summary>
        public void ShowHealth(float fraction) => healthFill.fillAmount = HudBar.ToFillAmount(fraction);

        /// <summary>Energy bar: 0 = empty, 1 = full. Nothing tracks energy yet; whoever adds it calls this.</summary>
        public void ShowEnergy(float fraction) => energyFill.fillAmount = HudBar.ToFillAmount(fraction);

        public void ShowEcts(float total) => ectsDigits.SetText(HudFormat.FormatNumber(total));

        public void ShowGameTime(float elapsedSeconds) => gameTimeDigits.SetText(HudFormat.FormatElapsed(elapsedSeconds));

        /// <summary>
        /// Call every frame while a mission runs: hides the game clock and shows the countdown.
        /// The value row is shown only when both <paramref name="valueIconSprite"/> and <paramref name="value"/> are given.
        /// </summary>
        public void ShowTask(float secondsLeft, Sprite valueIconSprite, string value)
        {
            clockRow.SetActive(false);
            countdownRow.SetActive(true);
            countdownDigits.SetText(HudFormat.FormatCountdown(secondsLeft));

            bool hasValue = valueIconSprite != null && value != null;
            valueRow.SetActive(hasValue);
            if (hasValue)
            {
                valueIcon.sprite = valueIconSprite;
                valueDigits.SetText(value);
            }
        }

        /// <summary>The mission ended: hide its countdown and bring the game clock back.</summary>
        public void HideTask()
        {
            countdownRow.SetActive(false);
            valueRow.SetActive(false);
            clockRow.SetActive(true);
        }
    }
}
