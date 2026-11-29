using System;
using UnityEngine;

namespace TheZjazd.Dialogue
{
    /// <summary>
    /// Base class for every NPC the player can talk to with E.
    /// Static text lives in the NPC's dialogue file (<see cref="dialogueFile"/>); behaviour lives in C#:
    /// each NPC type overrides <see cref="OnAnswerChosen"/> to react to the player's answer.
    /// The NPC needs a Collider2D so <see cref="PlayerInteractor"/> can find it.
    /// </summary>
    public abstract class Npc : MonoBehaviour
    {
        // Temporary format (JSON) until the team decides; swap the loader to change it.
        static readonly INpcDialogueLoader Loader = new JsonNpcDialogueLoader();

        // One file per NPC with all its conversations.
        [SerializeField] TextAsset dialogueFile;

        NpcDialogue _dialogue;

        /// <summary>Frame on which the NPC was (re)enabled. Used so the E press that showed it doesn't also start a talk.</summary>
        public int EnabledFrame { get; private set; } = -1;

        /// <summary>Name shown above the NPC's text.</summary>
        public string Speaker => _dialogue != null ? _dialogue.Speaker : name;

        protected virtual void Awake()
        {
            LoadDialogue();
        }

        protected virtual void OnEnable()
        {
            EnabledFrame = Time.frameCount;
        }

        void LoadDialogue()
        {
            _dialogue = null;
            if (dialogueFile == null)
            {
                Debug.LogError("NPC \"" + name + "\" has no dialogue file.", this);
                return;
            }

            try
            {
                _dialogue = Loader.Load(dialogueFile.name, dialogueFile.text);
            }
            catch (ConversationLoadException exception)
            {
                // A broken file only silences this NPC; the rest of the game keeps working.
                Debug.LogError(exception.Message, this);
            }
        }

        /// <summary>The conversation to play now, or null if no condition passes (then the NPC doesn't respond).</summary>
        public Conversation PickConversation(Func<string, bool> isQuestDone)
        {
            return _dialogue != null ? DialogueCondition.SelectConversation(_dialogue.Conversations, isQuestDone) : null;
        }

        /// <summary>
        /// Called after the dialogue box has closed, only if the player picked an answer.
        /// Override it to give an NPC type its own actions (start a quest, give an item...).
        /// </summary>
        public virtual void OnAnswerChosen(string answerId)
        {
        }
    }
}
