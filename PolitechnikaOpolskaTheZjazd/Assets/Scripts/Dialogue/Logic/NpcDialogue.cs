using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheZjazd.Dialogue
{
    /// <summary>
    /// Everything one NPC can say: one dialogue file per NPC.
    /// The conversations are tried in order and the first whose condition passes plays.
    /// </summary>
    [Serializable]
    public class NpcDialogue
    {
        // Field names are the JSON keys, so they stay camelCase without the "_" prefix.
        [SerializeField] string speaker;
        [SerializeField] Conversation[] conversations;

        // Needed by JsonUtility, which creates the object before filling its fields.
        public NpcDialogue() { }

        public NpcDialogue(string speaker, Conversation[] conversations)
        {
            this.speaker = speaker;
            this.conversations = conversations;
        }

        /// <summary>Name shown above the NPC's text, e.g. "Prowadzący".</summary>
        public string Speaker => speaker;
        public IReadOnlyList<Conversation> Conversations => conversations ?? Array.Empty<Conversation>();
    }
}
