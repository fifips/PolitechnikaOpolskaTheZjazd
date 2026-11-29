using NUnit.Framework;

namespace TheZjazd.Dialogue.Tests
{
    public class JsonNpcDialogueLoaderTests
    {
        readonly JsonNpcDialogueLoader _loader = new JsonNpcDialogueLoader();

        const string ValidJson = @"{
            ""speaker"": ""Prowadzący"",
            ""conversations"": [
                {
                    ""condition"": ""!exam_supervision"",
                    ""lines"": [""Dzień dobry."", ""Popilnujesz mojego egzaminu?""],
                    ""answers"": [
                        { ""id"": ""accept"", ""text"": ""Jasne."", ""replyLines"": [""Świetnie, zaczynamy!""] },
                        { ""id"": ""decline"", ""text"": ""Nie, przepraszam."" }
                    ]
                },
                { ""condition"": ""exam_supervision"", ""lines"": [""Dziękuję!""] }
            ]
        }";

        [Test]
        public void LoadsAllFieldsIncludingPolishLetters()
        {
            var npc = _loader.Load("lecturer.json", ValidJson);
            Assert.AreEqual("Prowadzący", npc.Speaker);
            Assert.AreEqual(2, npc.Conversations.Count);

            var offer = npc.Conversations[0];
            Assert.AreEqual("!exam_supervision", offer.Condition);
            Assert.AreEqual(2, offer.Lines.Count);
            Assert.AreEqual(2, offer.Answers.Count);
            Assert.AreEqual("Świetnie, zaczynamy!", offer.Answers[0].ReplyLines[0]);
            Assert.AreEqual(0, offer.Answers[1].ReplyLines.Count);

            var done = npc.Conversations[1];
            Assert.AreEqual("exam_supervision", done.Condition);
            Assert.AreEqual(0, done.Answers.Count);
        }

        [Test]
        public void ConversationWithoutConditionLoads()
        {
            var npc = _loader.Load("s.json", @"{ ""speaker"": ""Student"", ""conversations"": [{ ""lines"": [""Cześć!""] }] }");
            Assert.IsTrue(string.IsNullOrEmpty(npc.Conversations[0].Condition));
        }

        const string Head = @"{ ""speaker"": ""S"", ""conversations"": [";

        [TestCase("", "empty")]
        [TestCase("{ not json", "JSON")]
        [TestCase(@"{ ""conversations"": [{ ""lines"": [""a""] }] }", "speaker")]
        [TestCase(@"{ ""speaker"": ""S"" }", "conversations")]
        [TestCase(@"{ ""speaker"": ""S"", ""conversations"": [] }", "conversations")]
        [TestCase(Head + @"{ ""lines"": [""a""] }, { ""answers"": [] }] }", "conversation 2")]
        [TestCase(Head + @"{ ""lines"": [""a"", "" ""] }] }", "lines")]
        [TestCase(Head + @"{ ""condition"": ""!"", ""lines"": [""a""] }] }", "condition")]
        [TestCase(Head + @"{ ""lines"": [""a""], ""answers"": [{ ""text"": ""t"" }] }] }", "answer 1")]
        [TestCase(Head + @"{ ""lines"": [""a""], ""answers"": [{ ""id"": ""a"" }] }] }", "text")]
        [TestCase(Head + @"{ ""lines"": [""a""], ""answers"": [{ ""id"": ""a"", ""text"": ""t"", ""replyLines"": [""""] }] }] }", "reply")]
        [TestCase(Head + @"{ ""lines"": [""a""], ""answers"": [{ ""id"": ""a"", ""text"": ""t"", ""condition"": ""!"" }] }] }", "condition")]
        public void InvalidFileReportsFileNameAndProblem(string json, string expectedWord)
        {
            var error = Assert.Throws<ConversationLoadException>(() => _loader.Load("broken.json", json));
            StringAssert.Contains("broken.json", error.Message);
            StringAssert.Contains(expectedWord, error.Message);
        }

        [Test]
        public void DuplicateAnswerIdInSameConversationIsRejected()
        {
            var json = Head + @"{ ""lines"": [""a""], ""answers"": [{ ""id"": ""x"", ""text"": ""t"" }, { ""id"": ""x"", ""text"": ""u"" }] }] }";
            var error = Assert.Throws<ConversationLoadException>(() => _loader.Load("dup.json", json));
            StringAssert.Contains("duplicate", error.Message);
        }

        [Test]
        public void DuplicateAnswerIdAcrossConversationsIsRejected()
        {
            // The callback only gets the answer id, so it must be unique in the whole NPC file.
            var json = Head + @"{ ""lines"": [""a""], ""answers"": [{ ""id"": ""x"", ""text"": ""t"" }] },
                               { ""lines"": [""b""], ""answers"": [{ ""id"": ""x"", ""text"": ""u"" }] }] }";
            var error = Assert.Throws<ConversationLoadException>(() => _loader.Load("dup.json", json));
            StringAssert.Contains("duplicate", error.Message);
            StringAssert.Contains("conversation 2", error.Message);
        }

        [Test]
        public void MoreThanNineAnswersIsRejected()
        {
            var answers = new System.Text.StringBuilder();
            for (int i = 0; i < 10; i++)
            {
                if (i > 0) answers.Append(',');
                answers.Append($@"{{ ""id"": ""a{i}"", ""text"": ""t{i}"" }}");
            }
            var json = Head + $@"{{ ""lines"": [""a""], ""answers"": [{answers}] }}] }}";
            var error = Assert.Throws<ConversationLoadException>(() => _loader.Load("many.json", json));
            StringAssert.Contains("9", error.Message);
        }
    }
}
