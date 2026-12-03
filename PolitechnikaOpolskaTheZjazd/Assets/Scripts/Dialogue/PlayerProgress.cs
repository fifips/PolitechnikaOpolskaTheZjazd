using System.Collections.Generic;
using UnityEngine;

namespace TheZjazd.Dialogue
{
    /// <summary>
    /// What the player has done so far. Lives on the player object (added per scene, not in Player.prefab).
    /// Only kept while the scene runs: saving to disk belongs to issue #21.
    /// </summary>
    public class PlayerProgress : MonoBehaviour
    {
        // Quest IDs without repeats, added when the player ACCEPTS a quest (e.g. "exam_supervision").
        readonly HashSet<string> _doneQuests = new HashSet<string>();

        public bool IsQuestDone(string questId) => _doneQuests.Contains(questId);

        public void MarkQuestDone(string questId) => _doneQuests.Add(questId);
    }
}
