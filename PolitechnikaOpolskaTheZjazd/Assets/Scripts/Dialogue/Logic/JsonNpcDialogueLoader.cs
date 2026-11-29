using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheZjazd.Dialogue
{
    /// <summary>Reads one NPC's dialogue file. Lets the team swap the file format later.</summary>
    public interface INpcDialogueLoader
    {
        /// <param name="sourceName">File name, used only in error messages.</param>
        /// <exception cref="ConversationLoadException">The text is not a valid NPC dialogue.</exception>
        NpcDialogue Load(string sourceName, string text);
    }

    public class ConversationLoadException : Exception
    {
        public ConversationLoadException(string message) : base(message) { }
    }

    /// <summary>
    /// TEMPORARY format until the team picks one: one JSON file per NPC.
    /// Note: JsonUtility ignores unknown keys, so a misspelled key (e.g. "conditon") is not reported.
    /// </summary>
    public class JsonNpcDialogueLoader : INpcDialogueLoader
    {
        public const int MaxAnswers = 9;

        public NpcDialogue Load(string sourceName, string text)
        {
            if (string.IsNullOrWhiteSpace(text)) throw Error(sourceName, "the file is empty");

            NpcDialogue dialogue;
            try
            {
                dialogue = JsonUtility.FromJson<NpcDialogue>(text);
            }
            catch (ArgumentException exception)
            {
                throw Error(sourceName, "invalid JSON (" + exception.Message + ")");
            }

            Validate(sourceName, dialogue);
            return dialogue;
        }

        static void Validate(string sourceName, NpcDialogue dialogue)
        {
            if (dialogue == null) throw Error(sourceName, "invalid JSON");
            if (string.IsNullOrWhiteSpace(dialogue.Speaker)) throw Error(sourceName, "missing \"speaker\"");
            if (dialogue.Conversations.Count == 0) throw Error(sourceName, "\"conversations\" must have at least one conversation");

            // The NPC's callback only gets the answer id, so ids must be unique in the whole file.
            var answerIds = new HashSet<string>();
            for (int c = 0; c < dialogue.Conversations.Count; c++)
            {
                ValidateConversation(sourceName, "conversation " + (c + 1), dialogue.Conversations[c], answerIds);
            }
        }

        static void ValidateConversation(string sourceName, string where, Conversation conversation, HashSet<string> answerIds)
        {
            if (!DialogueCondition.IsValid(conversation.Condition))
                throw Error(sourceName, where + ": \"condition\" needs a quest ID after \"!\"");
            if (conversation.Lines.Count == 0) throw Error(sourceName, where + ": \"lines\" must have at least one line");
            if (HasEmptyEntry(conversation.Lines)) throw Error(sourceName, where + ": \"lines\" contains an empty line");
            if (conversation.Answers.Count > MaxAnswers)
                throw Error(sourceName, where + ": at most " + MaxAnswers + " answers are allowed (one per number key)");

            for (int a = 0; a < conversation.Answers.Count; a++)
            {
                var answer = conversation.Answers[a];
                string answerWhere = where + ", answer " + (a + 1);
                if (string.IsNullOrWhiteSpace(answer.Id)) throw Error(sourceName, answerWhere + " is missing \"id\"");
                if (string.IsNullOrWhiteSpace(answer.Text)) throw Error(sourceName, answerWhere + " is missing \"text\"");
                if (!answerIds.Add(answer.Id))
                    throw Error(sourceName, answerWhere + ": duplicate answer id \"" + answer.Id + "\" (ids must be unique in the file)");
                if (HasEmptyEntry(answer.ReplyLines)) throw Error(sourceName, answerWhere + " has an empty reply line");
                if (!DialogueCondition.IsValid(answer.Condition))
                    throw Error(sourceName, answerWhere + ": \"condition\" needs a quest ID after \"!\"");
            }
        }

        static bool HasEmptyEntry(IReadOnlyList<string> entries)
        {
            foreach (var entry in entries)
            {
                if (string.IsNullOrWhiteSpace(entry)) return true;
            }
            return false;
        }

        static ConversationLoadException Error(string sourceName, string problem)
        {
            return new ConversationLoadException("Dialogue file \"" + sourceName + "\": " + problem + ".");
        }
    }
}
