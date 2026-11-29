using NUnit.Framework;
using static TheZjazd.Dialogue.Tests.DialogueTestData;

namespace TheZjazd.Dialogue.Tests
{
    public class DialogueSessionTests
    {
        static readonly Conversation Offer = Conversation(
            new[] { "Dzień dobry.", "Popilnujesz egzaminu?" },
            new[]
            {
                Answer("accept", "Jasne.", new[] { "Świetnie!", "Zaczynamy." }),
                Answer("decline", "Nie, przepraszam."),
            });

        [Test]
        public void StartsOnFirstLineWithContinueHint()
        {
            var session = Session(Offer, Done());
            Assert.AreEqual(DialogueStep.Line, session.Step);
            Assert.AreEqual("Dzień dobry.", session.CurrentText);
            Assert.AreEqual(Speaker, session.Speaker);
            Assert.AreEqual(DialogueHint.Continue, session.Hint);
            Assert.IsEmpty(session.Answers);
        }

        [Test]
        public void LastLineWithAnswersBecomesChoice()
        {
            var session = Session(Offer, Done());
            session.Advance();
            Assert.AreEqual(DialogueStep.Choice, session.Step);
            Assert.AreEqual("Popilnujesz egzaminu?", session.CurrentText);
            Assert.AreEqual(DialogueHint.None, session.Hint);
            Assert.AreEqual(2, session.Answers.Count);
            Assert.AreEqual("accept", session.Answers[0].Id);
        }

        [Test]
        public void AdvanceIsIgnoredDuringChoice()
        {
            var session = Session(Offer, Done());
            session.Advance();
            session.Advance();
            Assert.AreEqual(DialogueStep.Choice, session.Step);
            Assert.AreEqual("Popilnujesz egzaminu?", session.CurrentText);
        }

        [Test]
        public void ChoosingAnswerShowsItsReplyLinesThenFinishes()
        {
            var session = Session(Offer, Done());
            session.Advance();
            Assert.IsTrue(session.Choose(1));
            Assert.AreEqual("accept", session.ChosenAnswerId);
            Assert.AreEqual(DialogueStep.Line, session.Step);
            Assert.AreEqual("Świetnie!", session.CurrentText);
            Assert.AreEqual(DialogueHint.Continue, session.Hint);
            Assert.IsEmpty(session.Answers);

            session.Advance();
            Assert.AreEqual("Zaczynamy.", session.CurrentText);
            Assert.AreEqual(DialogueHint.Close, session.Hint);

            session.Advance();
            Assert.AreEqual(DialogueStep.Finished, session.Step);
            Assert.AreEqual("accept", session.ChosenAnswerId);
        }

        [Test]
        public void AnswerWithoutReplyKeepsQuestionAndWaitsForClose()
        {
            var session = Session(Offer, Done());
            session.Advance();
            Assert.IsTrue(session.Choose(2));
            Assert.AreEqual(DialogueStep.Line, session.Step);
            Assert.AreEqual("Popilnujesz egzaminu?", session.CurrentText);
            Assert.AreEqual(DialogueHint.Close, session.Hint);
            Assert.IsEmpty(session.Answers);

            session.Advance();
            Assert.AreEqual(DialogueStep.Finished, session.Step);
            Assert.AreEqual("decline", session.ChosenAnswerId);
        }

        [TestCase(0)]
        [TestCase(3)]
        [TestCase(-1)]
        public void InvalidNumberIsRejected(int number)
        {
            var session = Session(Offer, Done());
            session.Advance();
            Assert.IsFalse(session.Choose(number));
            Assert.AreEqual(DialogueStep.Choice, session.Step);
            Assert.IsNull(session.ChosenAnswerId);
        }

        [Test]
        public void ChooseIsRejectedOutsideChoice()
        {
            var session = Session(Offer, Done());
            Assert.IsFalse(session.Choose(1));
            Assert.AreEqual("Dzień dobry.", session.CurrentText);
        }

        [Test]
        public void LinesOnlyConversationEndsWithCloseHintAndNoAnswer()
        {
            var session = Session(Conversation(new[] { "Cześć!", "Miłego dnia." }), Done());
            Assert.AreEqual(DialogueHint.Continue, session.Hint);
            session.Advance();
            Assert.AreEqual(DialogueHint.Close, session.Hint);
            session.Advance();
            Assert.AreEqual(DialogueStep.Finished, session.Step);
            Assert.IsNull(session.ChosenAnswerId);
        }

        [Test]
        public void SingleLineConversationStartsWithCloseHint()
        {
            var session = Session(Conversation(new[] { "Hej." }), Done());
            Assert.AreEqual(DialogueHint.Close, session.Hint);
        }

        [Test]
        public void HiddenAnswersAreSkippedAndNumberingHasNoGaps()
        {
            var conversation = Conversation(new[] { "Pytanie?" }, new[]
            {
                Answer("a", "A", condition: "exam_supervision"),
                Answer("b", "B"),
            });
            var session = Session(conversation, Done());
            Assert.AreEqual(1, session.Answers.Count);
            Assert.IsTrue(session.Choose(1));
            Assert.AreEqual("b", session.ChosenAnswerId);
        }

        [Test]
        public void AllAnswersHiddenMakesItLinesOnly()
        {
            var conversation = Conversation(new[] { "Pytanie?" }, new[]
            {
                Answer("a", "A", condition: "!exam_supervision"),
            });
            var session = Session(conversation, Done("exam_supervision"));
            Assert.AreEqual(DialogueStep.Line, session.Step);
            Assert.AreEqual(DialogueHint.Close, session.Hint);
            session.Advance();
            Assert.AreEqual(DialogueStep.Finished, session.Step);
        }

        [Test]
        public void AdvanceAfterFinishedStaysFinished()
        {
            var session = Session(Conversation(new[] { "Hej." }), Done());
            session.Advance();
            session.Advance();
            Assert.AreEqual(DialogueStep.Finished, session.Step);
        }
    }
}
