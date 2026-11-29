using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheZjazd.Dialogue
{
    /// <summary>
    /// One numbered answer the player can pick. Static data only: what happens after the pick
    /// is decided in C# by the NPC class (<c>Npc.OnAnswerChosen</c>), which gets <see cref="Id"/>.
    /// </summary>
    [Serializable]
    public class DialogueAnswer
    {
        // Field names are the JSON keys, so they stay camelCase without the "_" prefix.
        [SerializeField] string id;
        [SerializeField] string text;
        [SerializeField] string[] replyLines;
        [SerializeField] string condition;

        // Needed by JsonUtility, which creates the object before filling its fields.
        public DialogueAnswer() { }

        public DialogueAnswer(string id, string text, string[] replyLines, string condition)
        {
            this.id = id;
            this.text = text;
            this.replyLines = replyLines;
            this.condition = condition;
        }

        /// <summary>Passed to the NPC's callback, e.g. "accept". Unique within the NPC's file.</summary>
        public string Id => id;
        public string Text => text;
        /// <summary>NPC lines shown after this answer is picked. Empty when the answer has no reply.</summary>
        public IReadOnlyList<string> ReplyLines => replyLines ?? Array.Empty<string>();
        /// <summary>"quest_id", "!quest_id" or empty; see <see cref="DialogueCondition"/>.</summary>
        public string Condition => condition;
    }
}
