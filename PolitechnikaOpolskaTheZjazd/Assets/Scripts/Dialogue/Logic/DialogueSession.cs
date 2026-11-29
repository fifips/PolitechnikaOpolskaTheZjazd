using System;
using System.Collections.Generic;

namespace TheZjazd.Dialogue
{
    public enum DialogueStep
    {
        /// <summary>An NPC line is shown; E moves on.</summary>
        Line,
        /// <summary>The question is shown with numbered answers; only a number key moves on.</summary>
        Choice,
        /// <summary>The conversation is over and the box should close.</summary>
        Finished,
    }

    /// <summary>Which hint is shown under the NPC's text.</summary>
    public enum DialogueHint
    {
        None,
        Continue,
        Close,
    }

    /// <summary>
    /// Steps through one conversation: lines -> question with answers -> reply lines of the picked answer -> finished.
    /// Pure C# without Unity, so it is tested in EditMode. Reading keys and showing text is done by DialogueRunner.
    /// </summary>
    public class DialogueSession
    {
        static readonly IReadOnlyList<DialogueAnswer> NoAnswers = Array.Empty<DialogueAnswer>();

        readonly List<DialogueAnswer> _visibleAnswers;
        IReadOnlyList<string> _pages;
        int _pageIndex;
        bool _answered;

        public DialogueSession(string speaker, Conversation conversation, Func<string, bool> isQuestDone)
        {
            Speaker = speaker;
            _visibleAnswers = DialogueCondition.VisibleAnswers(conversation, isQuestDone);
            _pages = conversation.Lines;
            _pageIndex = 0;
            Step = IsLastPage && HasQuestion ? DialogueStep.Choice : DialogueStep.Line;
        }

        public string Speaker { get; }
        public DialogueStep Step { get; private set; }
        /// <summary>The answer picked by the player, or null if none was picked (yet).</summary>
        public string ChosenAnswerId { get; private set; }

        public string CurrentText => _pages[_pageIndex];

        /// <summary>The numbered answers to show. Empty except during <see cref="DialogueStep.Choice"/>.</summary>
        public IReadOnlyList<DialogueAnswer> Answers => Step == DialogueStep.Choice ? _visibleAnswers : NoAnswers;

        public DialogueHint Hint
        {
            get
            {
                if (Step != DialogueStep.Line) return DialogueHint.None;
                return IsLastPage ? DialogueHint.Close : DialogueHint.Continue;
            }
        }

        bool IsLastPage => _pageIndex == _pages.Count - 1;
        // The question is shown only before an answer is picked, and only if at least one answer is visible.
        bool HasQuestion => !_answered && _visibleAnswers.Count > 0;

        /// <summary>E pressed: next line, or finish after the last one. Does nothing during a choice.</summary>
        public void Advance()
        {
            if (Step != DialogueStep.Line) return;

            if (IsLastPage)
            {
                Step = DialogueStep.Finished;
                return;
            }

            _pageIndex++;
            if (IsLastPage && HasQuestion) Step = DialogueStep.Choice;
        }

        /// <summary>Number key pressed (1-based). Returns false if no choice is shown or the number has no answer.</summary>
        public bool Choose(int number)
        {
            if (Step != DialogueStep.Choice) return false;
            if (number < 1 || number > _visibleAnswers.Count) return false;

            var answer = _visibleAnswers[number - 1];
            ChosenAnswerId = answer.Id;
            _answered = true;
            Step = DialogueStep.Line;

            // Without reply lines the question stays on screen and the next E closes the box.
            if (answer.ReplyLines.Count > 0)
            {
                _pages = answer.ReplyLines;
                _pageIndex = 0;
            }
            return true;
        }
    }
}
