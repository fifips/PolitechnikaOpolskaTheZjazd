using System;
using System.Collections.Generic;

namespace TheZjazd.Dialogue
{
    /// <summary>
    /// The "condition" written on a conversation or an answer:
    /// "quest_id" = the quest is in the player's done quests, "!quest_id" = it is not, empty = always.
    /// <paramref name="isQuestDone"/> answers whether a quest ID is in the player's done quests.
    /// </summary>
    public static class DialogueCondition
    {
        const char Not = '!';

        public static bool IsMet(string condition, Func<string, bool> isQuestDone)
        {
            if (string.IsNullOrWhiteSpace(condition)) return true;

            string trimmed = condition.Trim();
            if (trimmed[0] == Not) return !isQuestDone(trimmed.Substring(1).Trim());
            return isQuestDone(trimmed);
        }

        /// <summary>False for a "!" without a quest ID after it; empty counts as valid (always met).</summary>
        public static bool IsValid(string condition)
        {
            if (string.IsNullOrWhiteSpace(condition)) return true;
            return condition.Trim().TrimStart(Not).Trim().Length > 0;
        }

        /// <summary>The first conversation (in file order) whose condition passes, or null if none does.</summary>
        public static Conversation SelectConversation(IEnumerable<Conversation> conversations, Func<string, bool> isQuestDone)
        {
            foreach (var conversation in conversations)
            {
                if (IsMet(conversation.Condition, isQuestDone)) return conversation;
            }
            return null;
        }

        /// <summary>The answers the player may see, in file order. Hidden answers leave no gaps in numbering.</summary>
        public static List<DialogueAnswer> VisibleAnswers(Conversation conversation, Func<string, bool> isQuestDone)
        {
            var visible = new List<DialogueAnswer>();
            foreach (var answer in conversation.Answers)
            {
                if (IsMet(answer.Condition, isQuestDone)) visible.Add(answer);
            }
            return visible;
        }
    }
}
