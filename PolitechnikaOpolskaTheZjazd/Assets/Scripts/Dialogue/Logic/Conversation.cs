using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheZjazd.Dialogue
{
    /// <summary>
    /// One of an NPC's conversations: NPC lines, optionally ending with a question and its answers.
    /// The last line is the question when there are visible answers. No branching.
    /// </summary>
    [Serializable]
    public class Conversation
    {
        // Field names are the JSON keys, so they stay camelCase without the "_" prefix.
        [SerializeField] string condition;
        [SerializeField] string[] lines;
        [SerializeField] DialogueAnswer[] answers;

        // Needed by JsonUtility, which creates the object before filling its fields.
        public Conversation() { }

        public Conversation(string condition, string[] lines, DialogueAnswer[] answers)
        {
            this.condition = condition;
            this.lines = lines;
            this.answers = answers;
        }

        /// <summary>"quest_id", "!quest_id" or empty; see <see cref="DialogueCondition"/>.</summary>
        public string Condition => condition;
        public IReadOnlyList<string> Lines => lines ?? Array.Empty<string>();
        public IReadOnlyList<DialogueAnswer> Answers => answers ?? Array.Empty<DialogueAnswer>();
    }
}
