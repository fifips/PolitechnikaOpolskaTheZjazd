using NUnit.Framework;
using static TheZjazd.Dialogue.Tests.DialogueTestData;

namespace TheZjazd.Dialogue.Tests
{
    public class DialogueConditionTests
    {
        const string Quest = "exam_supervision";

        [Test]
        public void NoConditionIsAlwaysMet()
        {
            Assert.IsTrue(DialogueCondition.IsMet(null, Done()));
            Assert.IsTrue(DialogueCondition.IsMet("", Done()));
            Assert.IsTrue(DialogueCondition.IsMet("  ", Done(Quest)));
        }

        [Test]
        public void QuestIdRequiresQuestDone()
        {
            Assert.IsFalse(DialogueCondition.IsMet(Quest, Done()));
            Assert.IsTrue(DialogueCondition.IsMet(Quest, Done(Quest)));
        }

        [Test]
        public void ExclamationMarkRequiresQuestNotDone()
        {
            Assert.IsTrue(DialogueCondition.IsMet("!" + Quest, Done()));
            Assert.IsFalse(DialogueCondition.IsMet("!" + Quest, Done(Quest)));
        }

        [Test]
        public void LoneExclamationMarkIsInvalid()
        {
            Assert.IsFalse(DialogueCondition.IsValid("!"));
            Assert.IsFalse(DialogueCondition.IsValid(" ! "));
            Assert.IsTrue(DialogueCondition.IsValid("!" + Quest));
            Assert.IsTrue(DialogueCondition.IsValid(Quest));
            Assert.IsTrue(DialogueCondition.IsValid(null));
        }

        [Test]
        public void SelectsFirstConversationWhoseConditionPasses()
        {
            var offer = Conversation(new[] { "Pomożesz?" }, condition: "!" + Quest);
            var done = Conversation(new[] { "Dzięki za pomoc." }, condition: Quest);
            var list = new[] { offer, done };

            Assert.AreSame(offer, DialogueCondition.SelectConversation(list, Done()));
            Assert.AreSame(done, DialogueCondition.SelectConversation(list, Done(Quest)));
        }

        [Test]
        public void SelectsNothingWhenNoConditionPasses()
        {
            var done = Conversation(new[] { "Dzięki." }, condition: Quest);
            Assert.IsNull(DialogueCondition.SelectConversation(new[] { done }, Done()));
            Assert.IsNull(DialogueCondition.SelectConversation(new Conversation[0], Done()));
        }
    }
}
