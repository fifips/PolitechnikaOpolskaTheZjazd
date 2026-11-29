using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheZjazd.Dialogue
{
    /// <summary>
    /// Runs the open conversation: reads E and number keys, freezes the game while the box is open,
    /// and calls the NPC's <see cref="Npc.OnAnswerChosen"/> after the box has closed.
    /// </summary>
    public class DialogueRunner : MonoBehaviour
    {
        [SerializeField] DialogueBox dialogueBox;
        [SerializeField] PlayerControls player;

        DialogueSession _session;
        Npc _npc;
        int _openedFrame = -1;
        int _closedFrame = -1;
        float _savedTimeScale = 1f;
        bool _savedInputEnabled = true;

        public bool IsOpen => _session != null;
        public bool ClosedThisFrame => _closedFrame == Time.frameCount;

        void Start()
        {
            dialogueBox.Hide();
        }

        public void Open(Npc npc, Conversation conversation, Func<string, bool> isQuestDone)
        {
            if (IsOpen) return;

            _npc = npc;
            _session = new DialogueSession(npc.Speaker, conversation, isQuestDone);
            _openedFrame = Time.frameCount;

            // Freeze the whole game. Update still runs, so keys keep working, but Time.deltaTime is 0.
            _savedTimeScale = Time.timeScale;
            _savedInputEnabled = player.InputEnabled;
            Time.timeScale = 0f;
            player.InputEnabled = false;

            dialogueBox.Show(_session);
        }

        void Update()
        {
            // The E press that opened the box must not also move it on.
            if (!IsOpen || Time.frameCount == _openedFrame) return;

            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.eKey.wasPressedThisFrame)
            {
                _session.Advance();
            }
            else
            {
                int number = PressedNumber(keyboard);
                if (number > 0) _session.Choose(number);
            }

            if (_session.Step == DialogueStep.Finished) Close();
            else dialogueBox.Show(_session);
        }

        // 1-9 from the number row or the numpad; 0 if none was pressed this frame.
        static int PressedNumber(Keyboard keyboard)
        {
            for (int number = 1; number <= JsonNpcDialogueLoader.MaxAnswers; number++)
            {
                var rowKey = keyboard[Key.Digit1 + (number - 1)];
                var numpadKey = keyboard[Key.Numpad1 + (number - 1)];
                if (rowKey.wasPressedThisFrame || numpadKey.wasPressedThisFrame) return number;
            }
            return 0;
        }

        void Close()
        {
            var npc = _npc;
            string answerId = _session.ChosenAnswerId;

            _session = null;
            _npc = null;
            _closedFrame = Time.frameCount;
            dialogueBox.Hide();
            Unfreeze();

            // One frame later, so the E press that closed the box can't also reach what the callback starts
            // (e.g. swing the ruler in the exam that the lecturer starts).
            if (answerId != null) StartCoroutine(CallAnswerChosenNextFrame(npc, answerId));
        }

        static IEnumerator CallAnswerChosenNextFrame(Npc npc, string answerId)
        {
            yield return null;
            if (npc != null) npc.OnAnswerChosen(answerId);
        }

        void Unfreeze()
        {
            Time.timeScale = _savedTimeScale;
            if (player != null) player.InputEnabled = _savedInputEnabled;
        }

        // If the runner is removed or the scene unloads mid-conversation, don't leave the game frozen.
        void OnDisable()
        {
            if (!IsOpen) return;
            _session = null;
            _npc = null;
            Unfreeze();
        }
    }
}
