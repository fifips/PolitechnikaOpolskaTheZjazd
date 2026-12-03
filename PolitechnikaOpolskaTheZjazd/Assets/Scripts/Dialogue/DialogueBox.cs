using System.Text;
using TMPro;
using UnityEngine;

namespace TheZjazd.Dialogue
{
    /// <summary>
    /// The box across the bottom of the screen. Only displays what <see cref="DialogueRunner"/> gives it:
    /// speaker and NPC text on the left with a hint under it, numbered answers stacked on the right.
    /// Its look is edited in the DialogueBox prefab.
    /// </summary>
    public class DialogueBox : MonoBehaviour
    {
        const string ContinueHint = "[E] Dalej";
        const string CloseHint = "[E] Zamknij";

        [SerializeField] GameObject panel;
        [SerializeField] TMP_Text speakerText;
        [SerializeField] TMP_Text lineText;
        [SerializeField] TMP_Text hintText;
        [SerializeField] TMP_Text answersText;

        readonly StringBuilder _answers = new StringBuilder();

        public void Show(DialogueSession session)
        {
            speakerText.text = session.Speaker;
            lineText.text = session.CurrentText;
            hintText.text = HintText(session.Hint);

            _answers.Clear();
            for (int i = 0; i < session.Answers.Count; i++)
            {
                if (i > 0) _answers.Append('\n');
                _answers.Append(i + 1).Append(". ").Append(session.Answers[i].Text);
            }
            answersText.text = _answers.ToString();

            panel.SetActive(true);
        }

        public void Hide()
        {
            panel.SetActive(false);
        }

        static string HintText(DialogueHint hint)
        {
            switch (hint)
            {
                case DialogueHint.Continue: return ContinueHint;
                case DialogueHint.Close: return CloseHint;
                default: return "";
            }
        }
    }
}
