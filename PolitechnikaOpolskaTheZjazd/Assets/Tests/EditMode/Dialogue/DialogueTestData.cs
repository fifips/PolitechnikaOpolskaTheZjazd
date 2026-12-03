using System;
using System.Collections.Generic;

namespace TheZjazd.Dialogue.Tests
{
    /// <summary>Helpers that build conversations for the tests without going through JSON.</summary>
    static class DialogueTestData
    {
        public const string Speaker = "Prowadzący";

        public static DialogueAnswer Answer(string id, string text, string[] replyLines = null, string condition = null)
        {
            return new DialogueAnswer(id, text, replyLines ?? new string[0], condition);
        }

        public static Conversation Conversation(string[] lines, DialogueAnswer[] answers = null, string condition = null)
        {
            return new Conversation(condition, lines, answers ?? new DialogueAnswer[0]);
        }

        public static DialogueSession Session(Conversation conversation, Func<string, bool> isQuestDone)
        {
            return new DialogueSession(Speaker, conversation, isQuestDone);
        }

        public static Func<string, bool> Done(params string[] questIds)
        {
            var set = new HashSet<string>(questIds);
            return set.Contains;
        }
    }
}
